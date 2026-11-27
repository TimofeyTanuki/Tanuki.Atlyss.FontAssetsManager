using BepInEx.Configuration;
using Tanuki.Atlyss.FontAssetsManager.Types.Configuration.Sections;

namespace Tanuki.Atlyss.FontAssetsManager;

internal sealed class Configuration
{
    public static Configuration Instance = null!;

    public General General;
    public Debug Debug;

    public static void Initialize(ConfigFile configFile)
    {
        if (Instance is not null)
            return;

        Instance = new(configFile);
    }

    private Configuration(ConfigFile configFile)
    {
        General = new(configFile);
        Debug = new(configFile);
    }
}
