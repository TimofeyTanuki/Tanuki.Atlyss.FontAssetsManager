namespace Tanuki.Atlyss.FontAssetsManager.Types.Main;

public sealed class Managers
{
    private FontAssetsManager.Managers.AssetBundles assetBundles = null!;
    private FontAssetsManager.Managers.NessieEasySettings nessieEasySettings = null!;

    public FontAssetsManager.Managers.AssetBundles AssetBundles { get => assetBundles; internal set => assetBundles = value; }
    internal FontAssetsManager.Managers.NessieEasySettings NessieEasySettings { get => nessieEasySettings; set => nessieEasySettings = value; }

    internal Managers() { }
}
