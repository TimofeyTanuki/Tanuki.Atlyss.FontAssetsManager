using HarmonyLib;
using System;
using System.Diagnostics.CodeAnalysis;

namespace Tanuki.Atlyss.FontAssetsManager.Patches.UnityEngine.UI.Text;

[HarmonyPatch(typeof(global::UnityEngine.UI.Text), "OnEnable", MethodType.Normal)]
public sealed class OnEnable
{
    private static Action<global::UnityEngine.UI.Text>? onPosfix;

    public static event Action<global::UnityEngine.UI.Text> OnPostfix
    {
        add
        {
            if (Game.Utilities.Patches.EnsurePatched<OnEnable>())
                onPosfix += value;
        }
        remove => onPosfix -= value;
    }

    [HarmonyPostfix, SuppressMessage("CodeQuality", "IDE0051")]
    private static void Postfix(global::UnityEngine.UI.Text __instance)
    {
        if (onPosfix is null)
            return;

        onPosfix.Invoke(__instance);
    }
}