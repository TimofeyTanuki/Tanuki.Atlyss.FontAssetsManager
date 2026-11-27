using HarmonyLib;
using System;
using System.Diagnostics.CodeAnalysis;

namespace Tanuki.Atlyss.FontAssetsManager.Patches.TMPro.TextMeshPro;

[HarmonyPatch(typeof(global::TMPro.TextMeshPro), "OnEnable", MethodType.Normal)]
public sealed class OnEnable
{
    private static Action<global::TMPro.TextMeshPro>? onPosfix;

    public static event Action<global::TMPro.TextMeshPro> OnPostfix
    {
        add
        {
            if (Game.Utilities.Patches.EnsurePatched<OnEnable>())
                onPosfix += value;
        }
        remove => onPosfix -= value;
    }

    [HarmonyPostfix, SuppressMessage("CodeQuality", "IDE0051")]
    private static void Postfix(global::TMPro.TextMeshPro __instance)
    {
        if (onPosfix is null)
            return;

        onPosfix.Invoke(__instance);
    }
}