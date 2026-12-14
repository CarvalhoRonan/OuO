using System;
using System.Collections.Generic;
using System.Linq;
namespace Aurora {
public static class TweakSafety {
    // Retired because they reduce security prompts or diagnostic visibility.
    // Keep their IDs so old profiles cannot reintroduce these actions.
    static readonly HashSet<string> retired=new HashSet<string>(new[]{
        "dism-0-2-0", "dism-2-4-0", "dism-10-7-0", "dism-20-7-0",
        "rdp-unsigned-warning", "ctt-WPFTweaksDisableWarningForUnsignedRdp"
    },StringComparer.OrdinalIgnoreCase);
    public static bool IsRetired(string id){return !String.IsNullOrEmpty(id)&&retired.Contains(id);}
    public static string ProfileNotice(IEnumerable<string> ids){return ids!=null&&ids.Any(IsRetired)?L.T("Ajustes antigos que reduziam avisos de segurança ou registros de erro foram retirados e não serão carregados. Para desfazer uma aplicação antiga, revise Histórico e restauração.","Legacy settings that reduced security prompts or error logging were retired and will not be loaded. To undo an earlier change, review History and restore."):"";}
    public static void RequireAllowed(Tweak tweak){if(tweak==null)throw new ArgumentNullException("tweak");if(IsRetired(tweak.Id))throw new InvalidOperationException(L.T("Este ajuste foi retirado por reduzir avisos de segurança ou registros de erro. Nenhuma alteração foi aplicada.","This setting was retired because it reduces security prompts or error logging. No changes were applied."));}
}
}

