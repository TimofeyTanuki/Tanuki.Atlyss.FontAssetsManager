using HarmonyLib;
using System;
using System.Diagnostics.CodeAnalysis;

namespace Tanuki.Atlyss.FontAssetsManager.Patches.TMPro.TextMeshProUGUI;

[HarmonyPatch(typeof(global::TMPro.TextMeshProUGUI), "OnEnable", MethodType.Normal)]
public sealed class OnEnable
{
    private static Action<global::TMPro.TextMeshProUGUI>? onPosfix;

    public static event Action<global::TMPro.TextMeshProUGUI> OnPostfix
    {
        add
        {
            if (Game.Utilities.Patches.EnsurePatched<OnEnable>())
                onPosfix += value;
        }
        remove => onPosfix -= value;
    }

    [HarmonyPostfix, SuppressMessage("CodeQuality", "IDE0051")]
    private static void Postfix(global::TMPro.TextMeshProUGUI __instance)
    {
        if (onPosfix is null)
            return;

        onPosfix.Invoke(__instance);
    }
}