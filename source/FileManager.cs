using System;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace Aurora {
internal static class FileManager {
    internal static void ValidateName(string name) {
        if(String.IsNullOrWhiteSpace(name) || name.Length>255 || name=="." || name==".." ||
            name.IndexOfAny(Path.GetInvalidFileNameChars())>=0 || name.EndsWith(".") || name.EndsWith(" ") ||
            Regex.IsMatch(name,@"^(CON|PRN|AUX|NUL|COM[1-9]|LPT[1-9]) *(\.|$)",RegexOptions.IgnoreCase))
            throw new IOException(L.T("Nome inválido. Informe apenas o nome, sem o caminho.","Enter a valid name, without a path."));
    }
    internal static string InRoot(string root,string relative) {
        string full=Path.GetFullPath(Path.Combine(root,relative.Replace('/','\\')));
        if(!DiskNavigationHistory.Within(full,root)) throw new IOException("Fora da pasta analisada.");
        return full;
    }
    static void CheckPath(string path) {
        if (!DiskScanner.CanRecycle(path)) throw new IOException(L.T("Caminho protegido ou indisponível. Para itens somente online, use Conta na nuvem.","Protected or unavailable path. For online-only items, use Cloud account."));
        var entry=CloudFiles.Read(path);
        if(entry.Reparse && !entry.Cloud) throw new IOException("Link ou junção não permitido.");
    }
    static void CopyFolder(string source,string destination) {
        CheckPath(source);
        if(Directory.Exists(destination)||File.Exists(destination))throw new IOException("Destino já existe.");
        Directory.CreateDirectory(destination);
        foreach(string entry in Directory.EnumerateFileSystemEntries(source)) {
            CheckPath(entry);
            string path=Path.Combine(destination,Path.GetFileName(entry));
            if(Directory.Exists(entry)) CopyFolder(entry,path);
            else File.Copy(entry,path,false);
        }
    }
    internal static void Apply(string source,FileCommand command,string destination,string name) {
        source=Path.GetFullPath(source);
        CheckPath(source);
        if(command==FileCommand.Trash) {DiskScanner.Recycle(source);return;}
        if(command==FileCommand.Rename) destination=Path.GetDirectoryName(source);
        else if(command!=FileCommand.Copy && command!=FileCommand.Move) throw new InvalidDataException();
        if(!Directory.Exists(destination)) throw new DirectoryNotFoundException();
        destination=DiskNavigationHistory.Normalize(destination);
        if(!destination.Equals(Path.GetPathRoot(destination),StringComparison.OrdinalIgnoreCase) &&
            !destination.Equals(Path.GetDirectoryName(source),StringComparison.OrdinalIgnoreCase)) CheckPath(destination);
        if(name==null) name=Path.GetFileName(source);
        ValidateName(name);
        string target=Path.Combine(destination,name);
        if(File.Exists(target)||Directory.Exists(target))throw new IOException(L.T("Já existe um item com esse nome. Escolha outro nome.","An item with that name already exists."));
        bool folder=Directory.Exists(source);
        if(folder && DiskNavigationHistory.Within(target,source)) throw new IOException("Escolha uma pasta fora da origem.");
        if(command==FileCommand.Copy) {
            if(folder) CopyFolder(source,target);
            else File.Copy(source,target,false);
        } else if(folder) Directory.Move(source,target);
        else File.Move(source,target);
        DiskIndex.Invalidate();
    }
}
public partial class MainWindow {
    string AskItemName(string title,string initial) {
        var panel=new StackPanel {Margin=new Thickness(16)};
        var dialog=new Window {Owner=this,Title=title,Background=Surface,Content=panel,
            WindowStartupLocation=WindowStartupLocation.CenterOwner,Width=440,SizeToContent=SizeToContent.Height,
            ShowInTaskbar=false,ResizeMode=ResizeMode.NoResize};
        var input=Field(panel,T("Nome","Name"),initial);
        var warning=Text("",12,Muted);
        panel.Children.Add(warning);
        var ok=Button(T("Confirmar","Confirm"),()=>{
            try { FileManager.ValidateName(input.Text);dialog.DialogResult=true; }
            catch(IOException ex){warning.Text=ex.Message;}
        });
        ok.IsDefault=true;
        var cancel=Button(T("Cancelar","Cancel"),()=>dialog.DialogResult=false);
        Row(panel,ok,cancel);
        dialog.Loaded+=(s,e)=>{input.Focus();input.SelectAll();};
        return dialog.ShowDialog()==true?input.Text:null;
    }

    void DiskEditMenu(ContextMenu menu,Func<string> selected,Func<string> current,Func<bool> busyNow,Action<string> changed) {
        string source=null;
        bool move=false, editing=false;
        Action<FileCommand,string,string,string> apply=(command,path,dest,name)=>{
            if(preview || editing || busyNow() || path==null) return;
            if(command==FileCommand.Move && !Confirm(T("Mover este item?","Move this item?")+"\n"+path+"\n→ "+dest))return;
            editing=true;
            bool success=false;
            Work(T("Gerenciar arquivos locais","Manage local files"),()=>{
                FileManager.Apply(path,command,dest,name);
                success=true;
                return T("OK • Arquivos atualizados.","OK • Files updated.");
            },result=>{
                editing=false;
                if(success) {source=null;changed(path);}
                else ShowNotice(result);
            });
        };
        Func<string,Action,MenuItem> add=(label,click)=>{
            var item=new MenuItem{Header=label,Foreground=Ink,Background=Surface};
            item.Click+=(s,e)=>click(); menu.Items.Add(item);return item;
        };
        var rename=add(T("Renomear","Rename"),()=>{
            string path=selected(); if(path==null)return;
            string name=AskItemName(T("Renomear","Rename"),Path.GetFileName(path));
            if(name!=null)apply(FileCommand.Rename,path,null,name);
        });
        Action<bool> save=cut=>{source=selected();move=cut;ShowToast(cut?T("Escolha a pasta e clique em Colar.","Choose a folder and paste."):T("Copiado para colar no OuO.","Copied for pasting in OuO."),true);};
        var cutItem=add(T("Recortar","Cut"),()=>save(true));
        var copyItem=add(T("Copiar","Copy"),()=>save(false));
        var paste=add(T("Colar","Paste"),()=>{
            string dir=Directory.Exists(selected())?selected():current();
            if(source==null||dir==null)return;
            string name=Path.GetFileName(source);
            if(!move && (File.Exists(Path.Combine(dir,name))||Directory.Exists(Path.Combine(dir,name)))) {
                name=AskItemName(T("Nome da cópia","Copy name"),name);
                if(name==null)return;
            }
            apply(move?FileCommand.Move:FileCommand.Copy,source,dir,name);
        });
        menu.Opened+=(s,e)=>{
            bool ready=!editing && !busyNow();
            rename.IsEnabled=cutItem.IsEnabled=copyItem.IsEnabled=ready && selected()!=null;
            paste.IsEnabled=ready && source!=null && current()!=null;
            paste.ToolTip=Directory.Exists(selected())?selected():current();
        };
        menu.Items.Add(new Separator());
    }
}
}
