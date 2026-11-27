using HarmonyLib;
using System.Diagnostics.CodeAnalysis;

namespace Tanuki.Atlyss.FontAssetsManager.Patches.ChatBehaviour;

[HarmonyPatch(typeof(global::ChatBehaviour), "UserCode_Rpc_RecieveChatMessage__String__Boolean__ChatChannel", MethodType.Normal)]
public sealed class OnEnable
{
    public delegate void PrefixHandler(ref string message);

    private static PrefixHandler? onPrefix;

    public static event PrefixHandler OnPrefix
    {
        add
        {
            if (Game.Utilities.Patches.EnsurePatched<OnEnable>())
                onPrefix += value;
        }
        remove => onPrefix -= value;
    }

    [HarmonyPrefix, SuppressMessage("CodeQuality", "IDE0051")]
    private static void Prefix(ref string _message)
    {
        if (onPrefix is null)
            return;

        onPrefix.Invoke(ref _message);
    }
}