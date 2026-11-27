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
using UnityEngine;

namespace Tanuki.Atlyss.FontAssetsManager.Services;

public sealed class Replacements
{
    public const string CONFIGURATIONS_SEARCH_PATTERN = "*.replacements.json";

    private readonly Main plugin;
    private readonly ManualLogSource manualLogSource;
    private readonly AssetBundles assetBundlesManager;
    private readonly List<Replacement<Font>> fontAssets;
    private readonly List<Replacement<TMP_FontAsset>> tmpAssets;

    internal Replacements(ManualLogSource manualLogSource, AssetBundles assetBundlesManager)
    {
        plugin = Main.Instance;
        this.manualLogSource = manualLogSource;
        this.assetBundlesManager = assetBundlesManager;

        fontAssets = [];
        tmpAssets = [];

        plugin.OnLoaded += OnPluginLoaded;
        plugin.OnUnload += OnPluginUnload;

        assetBundlesManager.OnAssetsRefreshFinished += OnAssetsRefreshFinished;
    }

    private void OnPluginLoaded()
    {
        Patches.UnityEngine.UI.Text.OnEnable.OnPostfix += ProcessObject;
        Patches.TMPro.TextMeshPro.OnEnable.OnPostfix += ProcessObject;
        Patches.TMPro.TextMeshProUGUI.OnEnable.OnPostfix += ProcessObject;
    }

    private void OnPluginUnload()
    {
        Patches.UnityEngine.UI.Text.OnEnable.OnPostfix -= ProcessObject;
        Patches.TMPro.TextMeshPro.OnEnable.OnPostfix -= ProcessObject;
        Patches.TMPro.TextMeshProUGUI.OnEnable.OnPostfix -= ProcessObject;
        Reset();
    }

    private void OnAssetsRefreshFinished()
    {
        foreach (string file in System.IO.Directory.GetFiles(plugin.ConfigurationDirectory, CONFIGURATIONS_SEARCH_PATTERN))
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

        List<Types.Configuration.Replacement> configuration;

        try
        {
            configuration = JsonConvert.DeserializeObject<List<Types.Configuration.Replacement>>(File.ReadAllText(filePath)) ?? [];
        }
        catch (Exception exception)
        {
            manualLogSource.LogError(Main.Translate("Replacement.InvalidConfiguration", filePath, exception.Message, exception.StackTrace));
            return false;
        }

        foreach (Types.Configuration.Replacement replacement in configuration)
        {
            TMP_FontAsset? tmpFontAsset = assetBundlesManager.GetAssetObject<TMP_FontAsset>(replacement.Asset.Bundle, replacement.Asset.Object);
            Font? font = assetBundlesManager.GetAssetObject<Font>(replacement.Asset.Bundle, replacement.Asset.Object);

            if (font is null && tmpFontAsset is null)
            {
                manualLogSource.LogWarning(Main.Translate("Replacement.AssetNotFound", replacement.Asset.Object, replacement.Asset.Bundle, filePath));
                continue;
            }

            Rule rule;

            try
            {
                rule = new(new Regex(replacement.Rule.Object), new Regex(replacement.Rule.Font));
            }
            catch
            {
                manualLogSource.LogWarning(Main.Translate("Replacement.InvalidRegex", filePath));
                continue;
            }

            bool shouldAdd;

            if (tmpFontAsset is not null)
            {
                shouldAdd = true;
                count++;

                foreach (Replacement<TMP_FontAsset> OtherReplacement in tmpAssets)
                {
                    if (OtherReplacement.Rule.Equals(rule))
                        continue;

                    shouldAdd = false;
                    assetBundlesManager.Unuse(OtherReplacement.Asset, true);
                    OtherReplacement.Asset = tmpFontAsset;
                    break;
                }

                if (shouldAdd)
                    tmpAssets.Add(new(rule, tmpFontAsset));

                assetBundlesManager.Use(tmpFontAsset);
            }

            if (font is not null)
            {
                shouldAdd = true;
                count++;

                foreach (Replacement<Font> OtherReplacement in fontAssets)
                {
                    if (!OtherReplacement.Equals(rule))
                        continue;

                    shouldAdd = false;
                    assetBundlesManager.Unuse(OtherReplacement.Asset, true);
                    OtherReplacement.Asset = font;
                    break;
                }

                if (shouldAdd)
                    fontAssets.Add(new(rule, font));

                assetBundlesManager.Use(font);
            }
        }

        return true;
    }

    private void ProcessObject(TMP_Text tmpText)
    {
        foreach (Replacement<TMP_FontAsset> Replacement in tmpAssets)
        {
            if (tmpText.font == Replacement.Asset)
                break;

            if (!Replacement.Rule.IsMatch(tmpText.name, tmpText.font.name))
                continue;

            tmpText.font = Replacement.Asset;
            break;
        }
    }

    private void ProcessObject(UnityEngine.UI.Text text)
    {
        if (text.font is null)
            return;

        foreach (Replacement<Font> Replacement in fontAssets)
        {
            if (text.font == Replacement.Asset)
                break;

            if (!Replacement.Rule.IsMatch(text.name, text.font.name))
                continue;

            text.font = Replacement.Asset;
            break;
        }
    }
    public void Reset()
    {
        fontAssets.Clear();
        tmpAssets.Clear();
    }
}