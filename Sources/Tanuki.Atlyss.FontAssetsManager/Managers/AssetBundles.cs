using BepInEx;
using BepInEx.Logging;
using System;
using System.Collections.Generic;
using System.IO;
using Tanuki.Atlyss.FontAssetsManager.Extensions;
using Tanuki.Atlyss.FontAssetsManager.Types.Managers.AssetBundles;
using TMPro;
using UnityEngine;
using Object = UnityEngine.Object;

namespace Tanuki.Atlyss.FontAssetsManager.Managers;

public sealed class AssetBundles
{
    public const string ASSETBUNDLES_DIRECTORY_NAME = "Tanuki.Atlyss.FontAssetsManager.AssetBundles";
    public const string ASSETBUNDLES_SEARCH_PATTERN = "*.assetbundle";

    private readonly ManualLogSource manualLogSource;

    public event Action? OnAssetsRefreshFinished;
    public event Action? OnBeforeAssetsRefresh;

    private readonly Dictionary<ulong, Asset> assets;
    private readonly Dictionary<Object, ulong> assetHashes;
    private ushort pendingRefreshes = 0;

    public bool Refreshing => pendingRefreshes > 0;

    internal AssetBundles(ManualLogSource manualLogSource)
    {
        this.manualLogSource = manualLogSource;

        assets = [];
        assetHashes = [];

        Main plugin = Main.Instance;

        plugin.OnLoaded += OnPluginLoaded;
    }

    private void OnPluginLoaded() =>
        Refresh();

    public void Refresh()
    {
        if (Refreshing)
            return;

        if (assets.Count > 0)
            return;

        pendingRefreshes = 0;
        OnBeforeAssetsRefresh?.Invoke();

        string[] directories = Directory.GetDirectories(Paths.PluginPath, ASSETBUNDLES_DIRECTORY_NAME, SearchOption.AllDirectories);
        string[] files;

        AssetBundleCreateRequest assetBundleCreateRequest;
        foreach (string directory in directories)
        {
            files = Directory.GetFiles(directory, ASSETBUNDLES_SEARCH_PATTERN, SearchOption.AllDirectories);
            foreach (string File in files)
            {
                pendingRefreshes++;
                assetBundleCreateRequest = AssetBundle.LoadFromFileAsync(File);
                assetBundleCreateRequest.completed += OnAssetBundleLoaded;
            }
        }
    }

    private void OnAssetBundleLoaded(AsyncOperation asyncOperation)
    {
        AssetBundleCreateRequest assetBundleCreateRequest = (AssetBundleCreateRequest)asyncOperation;
        AssetBundle assetBundle = assetBundleCreateRequest.assetBundle;

        if (!assetBundle)
        {
            OnAssetBundleProcessFinished();
            return;
        }

        ulong hash;

        foreach (TMP_FontAsset tmpFontAsset in assetBundle.LoadAllAssets<TMP_FontAsset>())
        {
            hash = GetAssetHash(assetBundle.name, tmpFontAsset.name);
            if (assets.ContainsKey(hash))
            {
                manualLogSource.LogWarning(Main.Translate("AssetBundle.Duplicate", tmpFontAsset.name, nameof(tmpFontAsset.name), assetBundle.name));
                continue;
            }

            assets.Add(hash, new(tmpFontAsset));
            assetHashes.Add(tmpFontAsset, hash);
        }

        foreach (Font font in assetBundle.LoadAllAssets<Font>())
        {
            hash = GetAssetHash(assetBundle.name, font.name);
            if (assets.ContainsKey(hash))
            {
                manualLogSource.LogWarning(Main.Translate("AssetBundle.Duplicate", font.name, nameof(font.name), assetBundle.name));
                continue;
            }

            assets.Add(hash, new(font));
            assetHashes.Add(font, hash);
        }

        AssetBundleUnloadOperation assetBundleUnloadOperation = assetBundle.UnloadAsync(false);
        assetBundleUnloadOperation.completed += OnAssetBundleUnloaded;
    }

    private void OnAssetBundleUnloaded(AsyncOperation asyncOperation) =>
        OnAssetBundleProcessFinished();

    private void OnAssetBundleProcessFinished()
    {
        pendingRefreshes--;

        if (pendingRefreshes > 0)
            return;

        OnAssetsRefreshFinished?.Invoke();

        if (Configuration.Instance.General.UnloadUnusedAssets.Value)
            DestroyUnusedAssets();
    }

    private ulong GetAssetHash(string assetBundle, string assetName) =>
        ((ulong)assetBundle.GetHashCode() << 32) | (uint)assetName.GetHashCode();

    public T? GetAssetObject<T>(string assetBundle, string assetName) where T : class
    {
        assets.TryGetValue(GetAssetHash(assetBundle, assetName), out Asset asset);

        if (asset is null)
            return null;

        if (asset.Object is not T)
            return null;

        return asset.Object as T;
    }

    public void Use(Object assetObject)
    {
        if (!assetHashes.TryGetValue(assetObject, out ulong Hash))
            return;

        assets[Hash].Uses++;
    }

    public void Unuse(Object assetObject, bool preventUnload)
    {
        if (!assetHashes.TryGetValue(assetObject, out ulong Hash))
            return;

        Asset Asset = assets[Hash];

        if (Asset.Uses > 0)
            Asset.Uses--;

        if (Asset.Uses > 0 || preventUnload)
            return;

        assets.Remove(Hash);
        assetHashes.Remove(assetObject);
        Object.Destroy(assetObject);
    }

    public void DestroyUnusedAssets()
    {
        List<ulong> unused = [];
        foreach (KeyValuePair<ulong, Asset> asset in assets)
        {
            if (asset.Value.Uses > 0)
                continue;

            unused.Add(asset.Key);
        }

        Object assetObject;
        foreach (ulong Hash in unused)
        {
            assetObject = assets[Hash].Object;
            assets.Remove(Hash);
            assetHashes.Remove(assetObject);
            Object.Destroy(assetObject);
        }
    }
}