using System;
using System.IO;
using System.Linq;
using System.Threading;
using System.Web.Script.Serialization;
namespace Aurora {
internal static class FileManagerChecks {
    public static void Run(Action<bool,string> check,string folder) {
        string root=Path.Combine(folder,"file-manager");
        Directory.CreateDirectory(root);
        string dest=Path.Combine(root,"Destino");
        Directory.CreateDirectory(dest);
        string source=Path.Combine(root,"sample.txt");
        File.WriteAllText(source,"123");
        FileManager.Apply(source,FileCommand.Rename,null,"dados.txt");
        source=Path.Combine(root,"dados.txt");
        FileManager.Apply(source,FileCommand.Copy,dest,null);
        string target=Path.Combine(dest,"dados.txt");
        File.WriteAllText(source,"456");
        bool collision=false;
        try{FileManager.Apply(source,FileCommand.Copy,dest,null);}catch(IOException){collision=true;}
        check(collision && File.ReadAllText(target)=="123","local copy keeps existing files on conflicts");
        FileManager.Apply(source,FileCommand.Move,dest,"movido.txt");
        check(!File.Exists(source) && File.ReadAllText(Path.Combine(dest,"movido.txt"))=="456","move and rename work in a fixture folder");
        bool escape=false;
        try{FileManager.Apply(target,FileCommand.Rename,null,@"..\out.txt");}catch(IOException){escape=true;}
        check(escape && File.Exists(target),"reject paths disguised as a new filename");
        var listing=CloudStorageReport.ParseListing(new StringReader("Vazia/,-1,F01,inode/directory\nA/,-1,D1,inode/directory\nA/,-1,D2,inode/directory\nA/test.txt,3,x,text/plain\n"),CancellationToken.None);
        check(listing.FolderId("A")==null && listing.FolderId("Vazia")=="F01" && listing.LargestFolders("","").Count()==2 && listing.Count==1,"empty folders and ambiguous cloud paths");
        check(!CloudConnection.TrustedWebLink("https://drive.google.com.example.org/",true) &&
            !CloudConnection.TrustedWebLink("file:///x",false) && !CloudConnection.TrustedWebLink("https://a.sharepoint.com@example.org",false),"web links reject spoofed domains and local files");
        foreach(bool google in new[]{true,false}) {
            var file=new CloudTarget {Id=google?"sourceid":"d#sourceid",Path="dados.txt"};
            string route=null,method=null,body=null,match=null;
            Func<string,string,object,string,string> send=(verb,path,payload,etag)=>{
                if(verb=="GET") {
                    if(path.Contains("sourceid")) return google?
                        "{\"id\":\"sourceid\",\"name\":\"dados.txt\",\"parents\":[\"inicio\"],\"webViewLink\":\"https://drive.google.com/open?id=sourceid\"}":
                        "{\"id\":\"sourceid\",\"name\":\"dados.txt\",\"eTag\":\"tag1\",\"webUrl\":\"https://onedrive.live.com/?id=sourceid\"}";
                    return google?"{\"id\":\"fim\",\"mimeType\":\"application/vnd.google-apps.folder\"}":"{\"id\":\"fim\",\"folder\":{}}";
                }
                route=path;method=verb;body=new JavaScriptSerializer().Serialize(payload);match=etag;return "";
            };
            string p=google?"Google Drive":"OneDrive";
            check(CloudConnection.ManageRemote(google,"d",file,FileCommand.Browse,null,null,send).Contains("sourceid") && method==null,p+" web view uses provider URL without mutation");
            CloudConnection.ManageRemote(google,"d",file,FileCommand.Copy,"fim",null,send);
            check(method=="POST" && route.EndsWith("/copy") && body.Contains("fim"),p+" copy uses selected folder");
            CloudConnection.ManageRemote(google,"d",file,FileCommand.Move,"fim",null,send);
            check(method=="PATCH" && (google?route.Contains("addParents=fim&removeParents=inicio"):body.Contains("parentReference") && match=="tag1"),p+" move preserves source ID");
            CloudConnection.ManageRemote(google,"d",file,FileCommand.Rename,null,"novo.txt",send);
            check(method=="PATCH" && body.Contains("novo.txt"),p+" rename");
            CloudConnection.ManageRemote(google,"d",file,FileCommand.Trash,null,null,send);
            check(google?method=="PATCH" && body.Contains("\"trashed\":true"):method=="DELETE" && match=="tag1" && route=="/drives/d/items/sourceid",p+" recycle only");
        }
    }
}
}
