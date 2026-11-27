using BepInEx.Configuration;
using System;
using System.Text;
using TMPro;

namespace Tanuki.Atlyss.FontAssetsManager.Services;

public sealed class UnknownCharactersReplace
{
    private readonly Main plugin;
    private ConfigEntry<bool> ConfigurationEntry => Configuration.Instance.General.ReplaceUnknownCharactersWithCodes;
    private bool currentState = false;

    internal UnknownCharactersReplace()
    {
        plugin = Main.Instance;

        plugin.OnLoaded += OnPluginLoaded;
        plugin.OnUnload += OnPluginUnload;

        plugin.OnInitialized += OnPluginInitialized;
    }

    private void OnPluginInitialized()
    {
        Managers.NessieEasySettings nessieEasySettings = plugin.Managers.NessieEasySettings;
        nessieEasySettings.OnModSettingsTabInitialized += OnModSettingsTabInitialized;
        nessieEasySettings.OnSettingsApplied += OnModSettingsApplied;

    }

    private void OnModSettingsTabInitialized(Nessie.ATLYSS.EasySettings.SettingsTab settingsTab) =>
        settingsTab.AddToggle("Replace unknown characters with codes", ConfigurationEntry);

    private void RefreshSettings() => SetState(ConfigurationEntry.Value);

    private void OnModSettingsApplied() => RefreshSettings();

    private void OnPluginLoaded() => RefreshSettings();

    private void OnPluginUnload() =>
        SetState(false);

    public void SetState(bool state)
    {
        if (currentState == state)
            return;

        currentState = state;

        if (currentState)
            Patches.TMPro.TMP_Text.Text_Setter.OnPrefix += Text_Setter_OnPrefix;
        else
            Patches.TMPro.TMP_Text.Text_Setter.OnPrefix -= Text_Setter_OnPrefix;
    }

    private void Text_Setter_OnPrefix(TMP_Text __instance, ref string value)
    {
        if (string.IsNullOrEmpty(value))
            return;

        if (!__instance.font)
            return;

        StringBuilder StringBuilder = new();

        foreach (char Character in value)
        {
            if (__instance.font.HasCharacter(Character, true))
            {
                StringBuilder.Append(Character);
                continue;
            }

            StringBuilder.Append($"\\u{Convert.ToInt32(Character)}");
        }

        value = StringBuilder.ToString();
    }
}