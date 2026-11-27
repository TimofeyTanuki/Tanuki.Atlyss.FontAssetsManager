using Nessie.ATLYSS.EasySettings;
using System;

namespace Tanuki.Atlyss.FontAssetsManager.Managers;

internal sealed class NessieEasySettings
{
    public const string GUID = "EasySettings";

    public event Action<SettingsTab>? OnModSettingsTabInitialized;
    public event Action? OnSettingsApplied;

    internal NessieEasySettings()
    {
        if (!BepInEx.Bootstrap.Chainloader.PluginInfos.ContainsKey(GUID))
            return;

        Settings.OnInitialized.AddListener(OnInitialized);
        Settings.OnApplySettings.AddListener(OnApplySettings);
    }

    private void OnInitialized()
    {
        SettingsTab settingsTab = Settings.GetOrAddCustomTab(PluginInfo.NAME);

        OnModSettingsTabInitialized?.Invoke(settingsTab);
    }

    private void OnApplySettings() => OnSettingsApplied?.Invoke();
}