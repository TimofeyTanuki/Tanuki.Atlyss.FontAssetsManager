using Newtonsoft.Json.Linq;
using Tanuki.Atlyss.FontAssetsManager.Services;

namespace Tanuki.Atlyss.FontAssetsManager.Types.Main;

public sealed class Services
{
    private UnknownCharactersReplace unknownCharactersReplace = null!;
    private Fallbacks fallbacks = null!;
    private Replacements replacements = null!;
    private Debug debug = null!;

    public UnknownCharactersReplace UnknownCharactersReplace { get => unknownCharactersReplace; internal set => unknownCharactersReplace = value; }
    public Fallbacks Fallbacks { get => fallbacks; internal set => fallbacks = value; }
    public Replacements Replacements { get => replacements; internal set => replacements = value; }
    public Debug Debug { get => debug; internal set => debug = value; }

    internal Services() { }
}
