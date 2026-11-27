using BepInEx.Configuration;

namespace Tanuki.Atlyss.FontAssetsManager.Types.Configuration.Sections;

internal sealed class General(ConfigFile configFile)
{
    private const string Section = "General";
    public ConfigEntry<bool> ReplaceUnknownCharactersWithCodes = configFile.Bind(Section, "ReplaceUnknownCharactersWithCodes", true);
    public ConfigEntry<bool> UnloadUnusedAssets = configFile.Bind(Section, "DestroyUnusedAssets", true);
    public ConfigEntry<bool> RemoveUselessRuleFiles = configFile.Bind(Section, "RemoveUselessRuleFiles", true);
}
