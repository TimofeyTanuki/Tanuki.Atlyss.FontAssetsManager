using System;
using System.Diagnostics.CodeAnalysis;
using Tanuki.Atlyss.FontAssetsManager.Managers;

namespace Tanuki.Atlyss.FontAssetsManager;

[BepInEx.BepInPlugin(PluginInfo.GUID, PluginInfo.NAME, PluginInfo.VERSION)]
[BepInEx.BepInDependency(Core.PluginInfo.GUID, BepInEx.BepInDependency.DependencyFlags.HardDependency)]
[BepInEx.BepInDependency(NessieEasySettings.GUID, BepInEx.BepInDependency.DependencyFlags.SoftDependency)]
public sealed class Main : Core.Bases.Plugin
{
    private static Main instance = null!;
    private Types.Main.Managers managers = null!;
    private Types.Main.Services services = null!;
    private bool reloaded = false;

    public event Action? OnInitialized;

    public static Main Instance => instance;
    public Types.Main.Managers Managers => managers;
    public Types.Main.Services Services => services;

    internal string ConfigurationDirectory => configurationDirectory;


    [SuppressMessage("CodeQuality", "IDE0051")]
    private void Awake()
    {
        instance = this;

        Configuration.Initialize(Config);

        AssetBundles assetBundlesManager = new(Logger);

        managers = new()
        {
            AssetBundles = assetBundlesManager,
            NessieEasySettings = new()
        };

        services = new()
        {
            UnknownCharactersReplace = new(),
            Fallbacks = new(Logger, assetBundlesManager),
            Replacements = new(Logger, assetBundlesManager),
            Debug = new(Logger)
        };

        OnInitialized?.Invoke();
    }

    protected override void Load()
    {
        Logger.LogInfo("Tanuki.Atlyss.FontAssetsManager by Timofey Tanuki / tanu.su");

        if (reloaded)
            Config.Reload();
    }

    protected override void Unload() =>
        reloaded = true;
}
