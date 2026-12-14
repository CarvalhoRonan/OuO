using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Win32;

namespace Aurora {
public sealed class BrowserSettingsChoice {
    public string SignIn="keep",Startup="keep",Background="keep",Boost="keep";
    public string[] Pages=new string[0];
}
public static class BrowserSettings {
    public static bool SupportsSignIn(BrowserInfo b){return b!=null&&b.PolicyPath!=null&&(b.Family=="chrome"||b.Family=="edge"||b.Family=="firefox");}
    public static bool SupportsBackground(BrowserInfo b){return b!=null&&b.PolicyPath!=null&&(b.Family=="chrome"||b.Family=="edge"||b.Family=="brave"||b.Family=="chromium");}
    public static bool SupportsBoost(BrowserInfo b){return b!=null&&b.PolicyPath!=null&&b.Family=="edge";}
    public static bool SupportsStartup(BrowserInfo b){return b!=null&&b.PolicyPath!=null&&(b.Family=="chrome"||b.Family=="edge"||b.Family=="firefox"||b.Family=="brave"||b.Family=="chromium");}
    public static string[] ParsePages(string text){var pages=(text??"").Split(new[]{'\r','\n'},StringSplitOptions.RemoveEmptyEntries).Select(x=>x.Trim()).Where(x=>x.Length>0).Distinct(StringComparer.OrdinalIgnoreCase).ToArray();if(pages.Length>20)throw new ArgumentException(L.T("Use até 20 páginas.","Use up to 20 pages."));foreach(string page in pages){Uri uri;if(!Uri.TryCreate(page,UriKind.Absolute,out uri)||(uri.Scheme!=Uri.UriSchemeHttp&&uri.Scheme!=Uri.UriSchemeHttps)||String.IsNullOrWhiteSpace(uri.Host)||uri.UserInfo.Length>0)throw new ArgumentException(L.T("Endereço inválido: ","Invalid address: ")+page);}return pages;}
    static void Put(Journal journal,IRegistryStore store,string title,string path,string name,object value,RegistryValueKind kind){var old=store.Read("HKCU",path,name);if(!old.Exists||old.Kind!=kind||!Object.Equals(old.Value,value))journal.RegistryChange(title,"HKCU",path,name,value,kind);}
    static void Clear(Journal journal,IRegistryStore store,string title,string path,string name){if(store.Read("HKCU",path,name).Exists)journal.RegistryDelete(title,"HKCU",path,name);}
    static void SetChoice(Journal journal,IRegistryStore store,string title,string path,string name,string choice,object on,object off,RegistryValueKind kind){if(choice=="keep")return;if(choice=="default")Clear(journal,store,title,path,name);else if(choice=="on")Put(journal,store,title,path,name,on,kind);else if(choice=="off")Put(journal,store,title,path,name,off,kind);else throw new ArgumentException("Invalid choice: "+choice);}
    public static string Apply(BrowserInfo browser,BrowserSettingsChoice choice,IRegistryStore store,Journal journal){
        if(browser==null||!browser.Installed||String.IsNullOrWhiteSpace(browser.PolicyPath))throw new InvalidOperationException(L.T("Navegador indisponível para configuração automática.","Browser is unavailable for automatic configuration."));
        if(choice==null||store==null||journal==null)throw new ArgumentNullException("choice/store/journal");
        if(choice.SignIn!="keep"&&!SupportsSignIn(browser)||choice.Background!="keep"&&!SupportsBackground(browser)||choice.Boost!="keep"&&!SupportsBoost(browser)||choice.Startup!="keep"&&!SupportsStartup(browser))throw new NotSupportedException(L.T("Uma opção não é compatível com este navegador.","An option is not supported by this browser."));
        string path=browser.PolicyPath,title="BrowserSettings:"+browser.Id;string[] pages=choice.Startup=="pages"?choice.Pages??new string[0]:new string[0];if(choice.Startup=="pages"){pages=ParsePages(String.Join("\n",pages));if(pages.Length==0)throw new ArgumentException(L.T("Adicione pelo menos uma página.","Add at least one page."));}
        if(choice.SignIn!="keep"){
            if(browser.Family=="firefox")SetChoice(journal,store,title,path,"DisableFirefoxAccounts",choice.SignIn,0,1,RegistryValueKind.DWord);
            else {SetChoice(journal,store,title,path,"BrowserSignin",choice.SignIn,1,0,RegistryValueKind.DWord);SetChoice(journal,store,title,path,"SyncDisabled",choice.SignIn,0,1,RegistryValueKind.DWord);}
        }
        if(choice.Background!="keep")SetChoice(journal,store,title,path,"BackgroundModeEnabled",choice.Background,1,0,RegistryValueKind.DWord);
        if(choice.Boost!="keep")SetChoice(journal,store,title,path,"StartupBoostEnabled",choice.Boost,1,0,RegistryValueKind.DWord);
        if(choice.Startup!="keep"){
            if(browser.Family=="firefox"){
                string home=path+@"\Homepage";
                string mode=choice.Startup=="pages"?"homepage":choice.Startup=="session"?"previous-session":choice.Startup=="newtab"?"none":null;
                if(choice.Startup=="default"){Clear(journal,store,title,home,"StartPage");Clear(journal,store,title,home,"URL");}else if(mode!=null){Put(journal,store,title,home,"StartPage",mode,RegistryValueKind.String);if(choice.Startup=="pages")Put(journal,store,title,home,"URL",pages[0],RegistryValueKind.String);}
                else throw new ArgumentException("Invalid startup mode");
                string extra=home+@"\Additional";for(int i=1;i<=20;i++){string name=i.ToString();if(choice.Startup=="pages"&&i<pages.Length)Put(journal,store,title,extra,name,pages[i],RegistryValueKind.String);else Clear(journal,store,title,extra,name);}
            }else{
                int mode=choice.Startup=="pages"?4:choice.Startup=="session"?1:choice.Startup=="newtab"?5:choice.Startup=="default"?-1:0;if(mode==0)throw new ArgumentException("Invalid startup mode");
                if(mode<0)Clear(journal,store,title,path,"RestoreOnStartup");else Put(journal,store,title,path,"RestoreOnStartup",mode,RegistryValueKind.DWord);
                string list=path+@"\RestoreOnStartupURLs";for(int i=1;i<=20;i++){string name=i.ToString();if(mode==4&&i<=pages.Length)Put(journal,store,title,list,name,pages[i-1],RegistryValueKind.String);else Clear(journal,store,title,list,name);}
            }
        }
        return L.T("Políticas gravadas para ","Policies saved for ")+browser.Name+L.T(". Reinicie o navegador e confira a página de políticas.",". Restart the browser and check its policy page.");
    }
}
}

