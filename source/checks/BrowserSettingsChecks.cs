using System;
using System.Collections.Generic;
using System.IO;
using Microsoft.Win32;
using Aurora;
namespace Aurora {
    public sealed class BrowserInfo { public string Id,Name,Family,PolicyPath;public bool Installed; }
    public sealed class RegistrySnapshot { public bool Exists;public object Value;public RegistryValueKind Kind; }
    public interface IRegistryStore { RegistrySnapshot Read(string hive,string path,string name);void Set(string hive,string path,string name,object value,RegistryValueKind kind);void Delete(string hive,string path,string name); }
    public sealed class MemoryRegistryStore:IRegistryStore {
        readonly Dictionary<string,RegistrySnapshot> values=new Dictionary<string,RegistrySnapshot>(StringComparer.OrdinalIgnoreCase);
        static string Key(string hive,string path,string name){return hive+"|"+path+"|"+name;}
        public RegistrySnapshot Read(string hive,string path,string name){RegistrySnapshot value;return values.TryGetValue(Key(hive,path,name),out value)?value:new RegistrySnapshot();}
        public void Set(string hive,string path,string name,object value,RegistryValueKind kind){values[Key(hive,path,name)]=new RegistrySnapshot{Exists=true,Value=value,Kind=kind};}
        public void Delete(string hive,string path,string name){values.Remove(Key(hive,path,name));}
    }
    public sealed class Journal {
        readonly IRegistryStore store;readonly Stack<Action> undo=new Stack<Action>();
        public Journal(IRegistryStore registry){store=registry;}
        public int Count {get{return undo.Count;}}
        public void RegistryChange(string title,string hive,string path,string name,object value,RegistryValueKind kind){var prior=store.Read(hive,path,name);undo.Push(()=>{if(prior.Exists)store.Set(hive,path,name,prior.Value,prior.Kind);else store.Delete(hive,path,name);});store.Set(hive,path,name,value,kind);}
        public void RegistryDelete(string title,string hive,string path,string name){var prior=store.Read(hive,path,name);if(!prior.Exists)return;undo.Push(()=>store.Set(hive,path,name,prior.Value,prior.Kind));store.Delete(hive,path,name);}
        public void Restore(){while(undo.Count>0)undo.Pop()();}
    }
    public static class L { public static string T(string pt,string en){return pt;} }
}
class BrowserSettingsChecks {
    static int passed;
    static void Check(bool condition,string title){if(!condition)throw new Exception(title);passed++;}
    static bool Throws(Action action){try{action();return false;}catch{return true;}}
    static int Main(string[] args){try{
        var store=new MemoryRegistryStore();var journal=new Journal(store);
        var chrome=new BrowserInfo{Id="chrome",Name="Chrome",Family="chrome",Installed=true,PolicyPath=@"Software\Policies\Google\Chrome"};
        store.Set("HKCU",chrome.PolicyPath,"BackgroundModeEnabled",1,RegistryValueKind.DWord);
        BrowserSettings.Apply(chrome,new BrowserSettingsChoice{SignIn="off",Startup="pages",Pages=new[]{"https://example.org/","https://example.net/"},Background="off"},store,journal);
        Check((int)store.Read("HKCU",chrome.PolicyPath,"BrowserSignin").Value==0&&(int)store.Read("HKCU",chrome.PolicyPath,"SyncDisabled").Value==1,"Chrome login and sync");
        Check((int)store.Read("HKCU",chrome.PolicyPath,"RestoreOnStartup").Value==4&&(string)store.Read("HKCU",chrome.PolicyPath+@"\RestoreOnStartupURLs","2").Value=="https://example.net/","Chrome startup URL order");
        Check((int)store.Read("HKCU",chrome.PolicyPath,"BackgroundModeEnabled").Value==0,"Chrome background disabled");
        journal.Restore();Check(!store.Read("HKCU",chrome.PolicyPath,"BrowserSignin").Exists&&!store.Read("HKCU",chrome.PolicyPath,"SyncDisabled").Exists&&!store.Read("HKCU",chrome.PolicyPath+@"\RestoreOnStartupURLs","1").Exists&&(int)store.Read("HKCU",chrome.PolicyPath,"BackgroundModeEnabled").Value==1,"Restore prior settings");
        var firefox=new BrowserInfo{Id="firefox",Name="Firefox",Family="firefox",Installed=true,PolicyPath=@"Software\Policies\Mozilla\Firefox"};
        BrowserSettings.Apply(firefox,new BrowserSettingsChoice{SignIn="off",Startup="pages",Pages=new[]{"https://example.org/","https://example.net/"}},store,journal);
        Check((int)store.Read("HKCU",firefox.PolicyPath,"DisableFirefoxAccounts").Value==1&&(string)store.Read("HKCU",firefox.PolicyPath+@"\Homepage\Additional","1").Value=="https://example.net/","Firefox login and additional homepage");
        Check(Throws(()=>BrowserSettings.Apply(firefox,new BrowserSettingsChoice{Background="off"},store,journal)),"Unsupported browser feature rejected");
        Check(Throws(()=>BrowserSettings.ParsePages("javascript:alert(1)"))&&Throws(()=>BrowserSettings.ParsePages("https://user:pass@example.org/")),"Unsafe URLs rejected");
        var edge=new BrowserInfo{Id="edge",Name="Edge",Family="edge",Installed=true,PolicyPath=@"Software\Policies\Microsoft\Edge"};
        BrowserSettings.Apply(edge,new BrowserSettingsChoice{Boost="on",Startup="session"},store,journal);
        Check((int)store.Read("HKCU",edge.PolicyPath,"StartupBoostEnabled").Value==1&&(int)store.Read("HKCU",edge.PolicyPath,"RestoreOnStartup").Value==1,"Edge boost and previous session");
        var brave=new BrowserInfo{Id="brave",Name="Brave",Family="brave",Installed=true,PolicyPath=@"Software\Policies\BraveSoftware\Brave"};
        BrowserSettings.Apply(brave,new BrowserSettingsChoice{Background="off",Startup="newtab"},store,journal);
        Check((int)store.Read("HKCU",brave.PolicyPath,"BackgroundModeEnabled").Value==0&&(int)store.Read("HKCU",brave.PolicyPath,"RestoreOnStartup").Value==5,"Brave background and new tab");
        journal.Restore();Check(!store.Read("HKCU",edge.PolicyPath,"StartupBoostEnabled").Exists&&!store.Read("HKCU",firefox.PolicyPath,"DisableFirefoxAccounts").Exists,"Firefox and Edge restoration");
        File.WriteAllText(args[0],"PASS: "+passed+" isolated browser policy checks. No Windows registry values changed.\n");return 0;
    }catch(Exception ex){File.WriteAllText(args[0],"FAIL: "+ex);return 1;}}
}

