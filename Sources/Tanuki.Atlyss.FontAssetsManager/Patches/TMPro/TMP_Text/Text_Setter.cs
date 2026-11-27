using HarmonyLib;
using System.Diagnostics.CodeAnalysis;

namespace Tanuki.Atlyss.FontAssetsManager.Patches.TMPro.TMP_Text;

[HarmonyPatch(typeof(global::TMPro.TMP_Text), nameof(global::TMPro.TMP_Text.text), MethodType.Setter)]
public sealed class Text_Setter
{
    public delegate void PrefixHandler(global::TMPro.TMP_Text instance, ref string value);

    private static PrefixHandler? onPrefix;

    public static event PrefixHandler OnPrefix
    {
        add
        {
            if (Game.Utilities.Patches.EnsurePatched<Text_Setter>())
                onPrefix += value;
        }
        remove => onPrefix -= value;
    }

    [HarmonyPrefix, SuppressMessage("CodeQuality", "IDE0051")]
    private static void Prefix(global::TMPro.TMP_Text __instance, ref string value)
    {
        if (onPrefix is null)
            return;

        if (__instance.text == value)
            return;

        onPrefix.Invoke(__instance, ref value);
    }
}