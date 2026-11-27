using BepInEx.Configuration;

namespace Tanuki.Atlyss.FontAssetsManager.Types.Configuration.Sections;

internal class Debug(ConfigFile configFile)
{
    private const string Section = "Debug";
    public ConfigEntry<bool> Enabled = configFile.Bind(Section, "Enabled", false);
}
