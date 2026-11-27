using UnityEngine;

namespace Tanuki.Atlyss.FontAssetsManager.Types.Managers.AssetBundles;

internal sealed class Asset(Object asset)
{
    public Object Object = asset;
    public ushort Uses = 0;
}
