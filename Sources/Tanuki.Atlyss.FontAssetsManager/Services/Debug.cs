using BepInEx.Configuration;
using BepInEx.Logging;
using Tanuki.Atlyss.FontAssetsManager.Extensions;

namespace Tanuki.Atlyss.FontAssetsManager.Services;

public sealed class Debug
{
    private ConfigEntry<bool> ConfigurationEntry => Configuration.Instance.Debug.Enabled;
    private readonly ManualLogSource manualLogSource;
    private bool currentState = false;

    internal Debug(ManualLogSource manualLogSource)
    {
        this.manualLogSource = manualLogSource;

        Main plugin = Main.Instance;

        plugin.OnLoaded += OnPluginLoaded;
        plugin.OnUnload += OnPluginUnload;
    }


    private void OnPluginLoaded() => SetState(ConfigurationEntry.Value);

    private void OnPluginUnload() =>
        SetState(false);

    public void SetState(bool state)
    {
        if (currentState == state)
            return;

        currentState = state;

        if (currentState)
        {
            Patches.TMPro.TextMeshPro.OnEnable.OnPostfix += OnTextMeshProObjectEnabled;
            Patches.UnityEngine.UI.Text.OnEnable.OnPostfix += OnTextEnabled;
        }
        else
        {
            Patches.TMPro.TextMeshPro.OnEnable.OnPostfix -= OnTextMeshProObjectEnabled;
            Patches.UnityEngine.UI.Text.OnEnable.OnPostfix -= OnTextEnabled;
        }
    }

    private void OnTextEnabled(UnityEngine.UI.Text instance)
    {
        if (instance.font is null)
            return;

        manualLogSource.LogInfo(Main.Translate("Debug.Text.OnObjectEnabled", instance.name, instance.font.name, instance.text));
    }

    private void OnTextMeshProObjectEnabled(TMPro.TextMeshPro instance) =>
        manualLogSource.LogInfo(Main.Translate("Debug.TextMeshPro.OnObjectEnabled", instance.name, instance.font.name, instance.text));
}
