using System;
using System.IO;
using Aurora;
namespace Aurora {
    public sealed class Tweak { public string Id; }
    public static class L { public static string T(string pt,string en){return pt;} }
}
class TweakSafetyChecks {
    static int count;
    static void Check(bool pass,string description){if(!pass)throw new Exception(description);count++;}
    static int Main(string[] args){try{
        string[] retired={"dism-0-2-0","dism-2-4-0","dism-10-7-0","dism-20-7-0","rdp-unsigned-warning","ctt-WPFTweaksDisableWarningForUnsignedRdp"};
        foreach(string id in retired){bool rejected=false;try{TweakSafety.RequireAllowed(new Tweak{Id=id});}catch(InvalidOperationException){rejected=true;}Check(rejected,"Retired setting must be rejected: "+id);}
        TweakSafety.RequireAllowed(new Tweak{Id="file-extensions"});Check(true,"Normal file extension preference remains available");
        Check(TweakSafety.IsRetired("DISM-10-7-0"),"Old profile matching is case insensitive");
        Check(TweakSafety.ProfileNotice(new[]{"file-extensions","dism-20-7-0"}).Length>0,"Mixed profile warns about retired error logging setting");
        Check(TweakSafety.ProfileNotice(new[]{"file-extensions"}).Length==0,"Normal profile has no false retirement warning");
        Check(TweakSafety.ProfileNotice(null).Length==0,"Missing optional profile list is harmless");
        bool invalid=false;try{TweakSafety.RequireAllowed(null);}catch(ArgumentNullException){invalid=true;}Check(invalid,"Missing tweak cannot be applied");
        File.WriteAllText(args[0],"PASS: "+count+" isolated security-policy checks. Full application and UI validation remain pending.\n"+DateTime.UtcNow.ToString("o"));return 0;
    }catch(Exception e){File.WriteAllText(args[0],"FAIL: "+e);return 1;}}
}

