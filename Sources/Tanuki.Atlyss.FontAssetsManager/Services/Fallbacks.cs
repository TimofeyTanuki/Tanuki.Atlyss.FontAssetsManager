using BepInEx.Logging;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.IO;
using System.Text.RegularExpressions;
using Tanuki.Atlyss.FontAssetsManager.Extensions;
using Tanuki.Atlyss.FontAssetsManager.Managers;
using Tanuki.Atlyss.FontAssetsManager.Types;
using TMPro;

namespace Tanuki.Atlyss.FontAssetsManager.Services;

public sealed class Fallbacks
{
    public const string CONFIGURATIONS_SEARCH_PATTERN = "*.fallbacks.json";

    private readonly Main plugin;
    private readonly ManualLogSource manualLogSource;
    private readonly AssetBundles assetBundlesManager;
    private readonly List<Fallback> assets;

    internal Fallbacks(ManualLogSource manualLogSource, AssetBundles assetBundlesManager)
    {
        plugin = Main.Instance;

        this.manualLogSource = manualLogSource;
        this.assetBundlesManager = assetBundlesManager;

        assets = [];
        plugin.OnLoaded += OnPluginLoaded;
        plugin.OnUnload += OnPluginUnload;

        assetBundlesManager.OnAssetsRefreshFinished += OnAssetsRefreshFinished;
    }

    private void OnPluginLoaded()
    {
        Patches.TMPro.TextMeshPro.OnEnable.OnPostfix += ProcessObject;
        Patches.TMPro.TextMeshProUGUI.OnEnable.OnPostfix += ProcessObject;
    }

    private void OnPluginUnload()
    {
        Patches.TMPro.TextMeshPro.OnEnable.OnPostfix -= ProcessObject;
        Patches.TMPro.TextMeshProUGUI.OnEnable.OnPostfix -= ProcessObject;

        assets.Clear();
    }

    private void OnAssetsRefreshFinished()
    {
        assets.Clear();

        foreach (string file in Directory.GetFiles(plugin.ConfigurationDirectory, CONFIGURATIONS_SEARCH_PATTERN))
        {
            if (!TryCollectAssetsWithConfiguration(file, out ushort count))
                continue;

            if (count == 0 && Configuration.Instance.General.RemoveUselessRuleFiles.Value)
            {
                try
                {
                    File.Delete(file);
                }
                catch { }
            }
        }
    }

    private bool TryCollectAssetsWithConfiguration(string filePath, out ushort count)
    {
        count = 0;

        List<Types.Configuration.Fallback> configuration;

        try
        {
            configuration = JsonConvert.DeserializeObject<List<Types.Configuration.Fallback>>(File.ReadAllText(filePath)) ?? [];
        }
        catch (Exception exception)
        {
            manualLogSource.LogError(Main.Translate("Fallback.InvalidConfiguration", filePath, exception.Message, exception.StackTrace));
            return false;
        }

        HashSet<TMP_FontAsset> fallbacks = [];

        foreach (Types.Configuration.Fallback fallback in configuration)
        {
            Rule rule;
            try
            {
                rule = new(new Regex(fallback.Rule.Object), new Regex(fallback.Rule.Font));
            }
            catch
            {
                manualLogSource.LogWarning(Main.Translate("Fallback.InvalidRegex", filePath));
                continue;
            }

            fallbacks.Clear();
            foreach (Types.Configuration.Asset Asset in fallback.Assets)
            {
                TMP_FontAsset? tmpFontAsset = assetBundlesManager.GetAssetObject<TMP_FontAsset>(Asset.Bundle, Asset.Object);
                if (tmpFontAsset is null)
                {
                    manualLogSource.LogWarning(Main.Translate("Fallback.AssetNotFound", Asset.Object, Asset.Bundle, filePath));
                    continue;
                }

                count++;
                fallbacks.Add(tmpFontAsset);
            }

            if (fallbacks.Count == 0)
                continue;

            Fallback? currentFallback = null;
            foreach (Fallback OtherFallback in assets)
            {
                if (!rule.Equals(OtherFallback.Rule))
                    continue;

                currentFallback = OtherFallback;
                break;
            }

            if (currentFallback is null)
            {
                currentFallback = new(rule, fallback.Fixed);
                assets.Add(currentFallback);
            }
            else
            {
                if (currentFallback.Fixed || fallback.Fixed)
                {
                    foreach (TMP_FontAsset tmpFontAsset in currentFallback.Assets)
                        assetBundlesManager.Unuse(tmpFontAsset, true);

                    currentFallback.Assets.Clear();
                }

                currentFallback.Fixed = fallback.Fixed;
            }

            foreach (TMP_FontAsset tmpFontAsset in fallbacks)
            {
                currentFallback.Assets.Add(tmpFontAsset);
                assetBundlesManager.Use(tmpFontAsset);
            }
        }

        return true;
    }

    private void ProcessObject(TMP_Text tmpText)
    {
        foreach (Fallback fallback in assets)
        {
            if (!fallback.Rule.IsMatch(tmpText.name, tmpText.font.name))
                continue;

            tmpText.font.fallbackFontAssetTable ??= [];

            foreach (TMP_FontAsset tmpFontAsset in fallback.Assets)
            {
                if (tmpText.font == tmpFontAsset)
                    continue;

                if (tmpText.font.fallbackFontAssetTable.Contains(tmpFontAsset))
                    continue;

                tmpText.font.fallbackFontAssetTable.Add(tmpFontAsset);
            }

            break;
        }
    }
}