namespace Tanuki.Atlyss.FontAssetsManager.Types;

internal sealed class Replacement<T>(Rule rule, T asset)
{
    public Rule Rule = rule;
    public T Asset = asset;
}
