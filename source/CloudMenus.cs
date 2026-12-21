using System;
using System.IO;
using System.Threading;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace Aurora {
public partial class MainWindow {
    void CloudMenus(ListBox folders,ListBox files,Func<CloudStorageReport> report,Func<CloudProvider> service,Func<string> location,
        Func<bool> running,Action authorize,Action<string,Func<CancellationToken,string>,Action<string>> run,Action<string> stage,
        Action reload,TextBlock hint) {
        WeakReference owner=null;
        CloudTarget clipboard=null;
        bool cut=false;
        string defaultHint=hint.Text;
        Action clear=()=>{clipboard=null;owner=null;hint.Text=defaultHint;};
        foreach(var list in new[]{folders,files}) {
            var menu=new ContextMenu{Background=Surface,Foreground=Ink,BorderBrush=Accent};
            list.ContextMenu=menu;
            list.PreviewMouseRightButtonDown+=(s,e)=>{
                var row=ItemsControl.ContainerFromElement(list,e.OriginalSource as DependencyObject) as ListBoxItem;
                list.SelectedItem=row!=null && row.IsEnabled?row:null;
            };
            CloudTarget target=null;
            Func<string,Action,MenuItem> add=(label,action)=>{
                var item=new MenuItem{Header=label,Background=Surface,Foreground=Ink};
                item.Click+=(s,e)=>{if(!preview && !running() && report()!=null) action();};
                menu.Items.Add(item);return item;
            };
            Action<FileCommand> execute=command=>{
                var snapshot=report();
                bool paste=command==FileCommand.Copy || command==FileCommand.Move;
                CloudTarget item=paste?clipboard:target;
                if(snapshot==null || item==null || (paste && (owner==null || owner.Target!=snapshot)))return;
                string root=snapshot.LocalRoot;
                CloudProvider provider=service();
                string dest=target!=null && target.Folder ? target.Path : location();
                string destId=snapshot.FolderId(dest);
                if(root==null && command!=FileCommand.Browse && !snapshot.CanEdit) {authorize();return;}
                string name=null;
                if(command==FileCommand.Rename || (command==FileCommand.Copy && CloudStorageReport.Parent(item.Path)==dest)) {
                    name=AskItemName(command==FileCommand.Rename?T("Renomear","Rename"):T("Nome da cópia","Copy name"),Path.GetFileName(item.Path));
                    if(name==null)return;
                }
                if(command==FileCommand.Trash && !Confirm(T("Enviar à Lixeira?","Move to trash?")+"\n"+item.Path+
                    (item.Folder?T("\nInclui todo o conteúdo da pasta, mesmo itens fora do filtro.","\nIncludes all contents, even items not shown."):"")+
                    T("\nA alteração pode ser sincronizada em todos os dispositivos.","\nThis may sync to all devices.")))return;
                if(paste) {
                    if(item.Folder && (dest==item.Path || dest.StartsWith(item.Path+"/",StringComparison.Ordinal))) {
                        ShowNotice(T("Escolha um destino fora da pasta de origem.","Choose a destination outside the source folder."));return;
                    }
                    if(!Confirm((command==FileCommand.Move?T("Mover","Move"):T("Copiar","Copy"))+"?\n"+item.Path+"\n→ /"+dest))return;
                }
                bool done=false;
                string url=null;
                run(T("Gerenciar arquivos","Manage files"),token=>{
                    if(root!=null) {
                        token.ThrowIfCancellationRequested();
                        FileManager.Apply(FileManager.InRoot(root,item.Path),command,FileManager.InRoot(root,dest),name);
                    } else url=CloudConnection.Manage(provider,item,command,destId,name,token,stage);
                    done=true;
                    if(command==FileCommand.Copy && root==null && provider==CloudProvider.OneDrive)
                        return T("OK • Cópia solicitada. O OneDrive pode levar alguns minutos para concluir.","OK • Copy requested. OneDrive may need a few minutes.");
                    return T("OK • Operação concluída.","OK • Operation complete.");
                },result=>{
                    if(!done) {ShowNotice(result);return;}
                    if(command==FileCommand.Browse){Open(url);return;}
                    clear();
                    ShowToast(result,true);
                    if(report()==snapshot)reload();
                });
            };
            var open=add(T("Abrir no navegador","Open in browser"),()=>execute(FileCommand.Browse));
            var explorer=add(T("Mostrar no Explorador","Show in Explorer"),()=>{
                if(target!=null) System.Diagnostics.Process.Start("explorer.exe","/select,"+Args.Q(FileManager.InRoot(report().LocalRoot,target.Path)));
            });
            var edit=add(T("Autorizar edição…","Allow editing…"),authorize);
            menu.Items.Add(new Separator());
            var rename=add(T("Renomear","Rename"),()=>execute(FileCommand.Rename));
            Action<bool> remember=move=>{
                if(target==null)return;
                owner=new WeakReference(report()); clipboard=target; cut=move;
                hint.Text=(move?T("Recortado","Cut"):T("Copiado","Copied"))+" • "+target.Path+T(" — escolha a pasta e clique em Colar."," — choose a folder and paste.");
            };
            var moveItem=add(T("Recortar","Cut"),()=>remember(true));
            var copy=add(T("Copiar","Copy"),()=>remember(false));
            var pasteItem=add(T("Colar","Paste"),()=>execute(cut?FileCommand.Move:FileCommand.Copy));
            var trash=add(T("Excluir (Lixeira)","Delete (trash)"),()=>execute(FileCommand.Trash));
            menu.Opened+=(s,e)=>{
                var snapshot=report();
                if(snapshot==null||running()) {menu.IsOpen=false;return;}
                if(owner==null || owner.Target!=snapshot)clear();
                var row=list.SelectedItem as ListBoxItem;
                var file=row==null?null:row.Tag as CloudStorageFile;
                var folder=row==null?null:row.Tag as CloudStorageFolder;
                target=file!=null?new CloudTarget{Id=file.Id,Path=file.Path}:
                    folder==null?null:new CloudTarget{Id=snapshot.FolderId(folder.Path),Path=folder.Path,Folder=true};
                bool local=snapshot.LocalRoot!=null;
                bool valid=target!=null && (local || !String.IsNullOrEmpty(target.Id));
                bool writable=local||snapshot.CanEdit;
                edit.Visibility=CloudVisible(!writable);
                open.Visibility=CloudVisible(!local);
                explorer.Visibility=CloudVisible(local);
                explorer.IsEnabled=open.IsEnabled=valid;
                rename.IsEnabled=trash.IsEnabled=moveItem.IsEnabled=valid && writable;
                copy.IsEnabled=valid && writable && (local || folder==null || service()!=CloudProvider.GoogleDrive);
                string dest=folder==null?location():folder.Path;
                pasteItem.IsEnabled=writable && clipboard!=null && (local || !String.IsNullOrEmpty(snapshot.FolderId(dest)));
                pasteItem.ToolTip="/"+dest;
            };
        }
    }
}
}
