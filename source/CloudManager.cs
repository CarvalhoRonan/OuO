using System;
using System.IO;
using System.Net;
using System.Linq;
using System.Collections.Generic;
using System.Threading;
using System.Text.RegularExpressions;
using System.Web.Script.Serialization;

namespace Aurora {
internal enum FileCommand { Browse, Rename, Move, Copy, Trash }
internal sealed class CloudTarget {
    public string Id, Path;
    public bool Folder;
}

internal static partial class CloudConnection {
    static string EditScope(CloudProvider service) {
        return service == CloudProvider.GoogleDrive ? "drive" : "Files.ReadWrite offline_access";
    }
    internal static string EditSeed(CloudProvider service, string seed) {
        string original = service == CloudProvider.GoogleDrive ? GoogleScope : MicrosoftScopes;
        return seed.Replace(" = " + original + "\n", " = " + EditScope(service) + "\n");
    }
    static bool EditEnabled(string config, CloudProvider service) {
        string key = service == CloudProvider.GoogleDrive ? "scope" : "access_scopes";
        if (!HasToken(config,service)) return false;
        bool selected=false;
        foreach (string raw in File.ReadLines(config)) {
            string line=raw.Trim();
            if(line.StartsWith("[")) selected=line=="["+Remote(service)+"]";
            int separator=line.IndexOf('=');
            if(selected && separator>0 && line.Substring(0,separator).Trim()==key)
                return line.Substring(separator+1).Trim()==EditScope(service);
        }
        return false;
    }
    internal static string ItemRoute(bool google, string drive, string id) {
        if (google) {
            if (!Regex.IsMatch(id ?? "", @"\A[A-Za-z0-9_-]{1,256}\z")) throw new InvalidDataException("ID Google Drive inválido.");
            return "/files/"+id;
        }
        if (id=="root") {
            if (!Regex.IsMatch(drive ?? "",@"\A[A-Za-z0-9_!-]{1,256}\z")) throw new InvalidDataException();
            return "/drives/"+Uri.EscapeDataString(drive)+"/root";
        }
        if (id == null || (id.Contains("#") && !id.StartsWith(drive+"#",StringComparison.OrdinalIgnoreCase)))
            throw new IOException(L.T("Item de outra unidade. Abra pelo serviço de origem.","Item from a different drive."));
        string route = OneDriveHistoryReport.VersionPath(drive,id);
        return route.Substring(0,route.Length-"/versions".Length);
    }
    internal static bool TrustedWebLink(string link, bool google) {
        Uri u;
        if (!Uri.TryCreate(link,UriKind.Absolute,out u) || u.Scheme!="https" || u.Port!=443 || u.UserInfo.Length!=0) return false;
        string h = u.IdnHost.ToLowerInvariant();
        return google ? h=="drive.google.com" || h=="docs.google.com" || h=="sheets.google.com" || h=="slides.google.com" :
            h=="onedrive.live.com" || h=="1drv.ms" || h.EndsWith(".sharepoint.com",StringComparison.Ordinal) || h=="onedrive.cloud.microsoft";
    }
    static string CallCloud(bool google,string access,string method,string route,object body,string etag,CancellationToken cancellation) {
        cancellation.ThrowIfCancellationRequested();
        string host = google ? "https://www.googleapis.com/drive/v3" : "https://graph.microsoft.com/v1.0";
        var req = (HttpWebRequest)WebRequest.Create(host+route);
        req.Method=method;
        req.AllowAutoRedirect=false;
        req.Timeout=req.ReadWriteTimeout=45000;
        req.Headers[HttpRequestHeader.Authorization]="Bearer "+access;
        if (!String.IsNullOrEmpty(etag)) req.Headers[HttpRequestHeader.IfMatch]=etag;
        using (cancellation.Register(req.Abort)) try {
            if(body!=null) {
                byte[] bytes=Utf8.GetBytes(new JavaScriptSerializer().Serialize(body));
                req.ContentType="application/json; charset=utf-8";
                req.ContentLength=bytes.Length;
                using(var stream=req.GetRequestStream()) stream.Write(bytes,0,bytes.Length);
            }
            using(var response=(HttpWebResponse)req.GetResponse()) {
                if ((int)response.StatusCode>=300) throw new IOException("Resposta inesperada do serviço.");
                if (method!="GET") return "";
                using(var reader=new StreamReader(response.GetResponseStream(),Utf8)) return ReadQuotaText(reader);
            }
        } catch(WebException ex) {
            using(var response=ex.Response as HttpWebResponse) {
                int code=response==null?0:(int)response.StatusCode;
                if(code==401 || code==403) throw new IOException(L.T("Acesso recusado. Verifique a conta, a permissão de edição e o proprietário do item.","Access denied. Check the account, edit permissions and ownership."));
                if(code==409 || code==412 || code==404) throw new IOException(L.T("Nome em uso ou item alterado. Atualize a análise antes de tentar novamente.","Name in use or item changed. Refresh the scan."));
                throw new IOException(L.T("Não foi possível confirmar a operação. Atualize a análise antes de repetir. HTTP ","Could not confirm. Refresh before retrying. HTTP ")+code);
            }
        }
    }

    internal static string ManageRemote(bool google,string drive,CloudTarget source,FileCommand action,string destination,string name,
            Func<string,string,object,string,string> send) {
        if (String.IsNullOrEmpty(source.Id) || source.Id=="root") throw new InvalidDataException("Seleção ambígua ou sem identificador.");
        string path=ItemRoute(google,drive,source.Id);
        string fields=google?"?fields=id,name,parents,webViewLink,trashed,mimeType":"?$select=id,name,webUrl,eTag,folder,parentReference";
        var info=Json(send("GET",path+fields,null,null));
        if(info==null || String.IsNullOrEmpty(StringValue(info,"id")) || (info.ContainsKey("trashed") && Object.Equals(info["trashed"],true))) throw new IOException("Item indisponível.");
        if(action==FileCommand.Browse) {
            string link=StringValue(info,google?"webViewLink":"webUrl");
            if(!TrustedWebLink(link,google)) throw new IOException(L.T("O serviço não forneceu um link confiável para este item.","No trusted browser link available."));
            return link;
        }
        bool folder=google?StringValue(info,"mimeType")=="application/vnd.google-apps.folder":info.ContainsKey("folder");
        if(folder!=source.Folder) throw new IOException("Tipo de item alterado. Atualize a análise.");
        string etag=google?null:StringValue(info,"eTag");
        if(action==FileCommand.Trash) {
            if(google) send("PATCH",path,new { trashed=true },null);
            else send("DELETE",path,null,etag);
            return "";
        }
        if(action==FileCommand.Rename) {
            FileManager.ValidateName(name);
            send("PATCH",path,new { name=name },etag);
            return "";
        }
        if(action!=FileCommand.Move && action!=FileCommand.Copy) throw new InvalidDataException();
        if(source.Id==destination || (folder && google && action==FileCommand.Copy)) throw new IOException("Destino ou operação incompatível.");
        string destRoute=ItemRoute(google,drive,destination);
        var dest=Json(send("GET",destRoute+(google?"?fields=id,mimeType,trashed":"?$select=id,folder"),null,null));
        string destId=StringValue(dest,"id");
        if(String.IsNullOrEmpty(destId) || (google ? StringValue(dest,"mimeType")!="application/vnd.google-apps.folder" ||
                (dest.ContainsKey("trashed") && Object.Equals(dest["trashed"],true)) : !dest.ContainsKey("folder")))
            throw new IOException("Pasta de destino indisponível.");
        string original=StringValue(info,"name");
        if(action==FileCommand.Copy) {
            string copyName=String.IsNullOrEmpty(name)?original:name;
            FileManager.ValidateName(copyName);
            if(google) send("POST",path+"/copy",new { name=copyName,parents=new[]{destId} },null);
            else send("POST",path+"/copy",new { name=copyName,parentReference=new { driveId=drive,id=destId } },null);
        } else if(google) {
            var parents=info.ContainsKey("parents")?info["parents"] as object[]:null;
            if(parents==null || parents.Length!=1 || !(parents[0] is string)) throw new IOException("Pasta de origem indefinida.");
            if((string)parents[0]==destId) throw new IOException("O item já está nesta pasta.");
            send("PATCH",path+"?addParents="+Uri.EscapeDataString(destId)+"&removeParents="+Uri.EscapeDataString((string)parents[0]),new Dictionary<string,string>(),null);
        } else send("PATCH",path,new { parentReference=new { id=destId } },etag);
        return "";
    }

    public static string Manage(CloudProvider service,CloudTarget source,FileCommand action,string destination,string name,
            CancellationToken token,Action<string> progress) {
        return WithAccount(service,token,(engine,config)=>{
            if(action!=FileCommand.Browse && !EditEnabled(config,service))
                throw new IOException(L.T("Conecte com permissão de edição.","Connect with edit access."));
            AccountQuota(engine,config,service,token,progress);
            bool google=service==CloudProvider.GoogleDrive;
            var session=google?null:OneDriveSession(config);
            string access=google?GoogleAccessToken(config):StringValue(Json(session["token"]),"access_token");
            if(String.IsNullOrWhiteSpace(access)||access.Any(Char.IsControl)) throw new IOException("Sessão inválida.");
            return ManageRemote(google,google?null:session["drive_id"],source,action,destination,name,
                (verb,route,payload,tag)=>CallCloud(google,access,verb,route,payload,tag,token));
        });
    }
}
}
