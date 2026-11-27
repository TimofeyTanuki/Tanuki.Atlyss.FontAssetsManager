using System;
using System.Text.RegularExpressions;

namespace Tanuki.Atlyss.FontAssetsManager.Types;

internal sealed class Rule(Regex objectName, Regex fontName) : IEquatable<Rule>
{
    private readonly Regex
        ObjectName = objectName,
        FontName = fontName;

    public bool IsMatch(string ObjectName, string FontName) =>
        this.ObjectName.IsMatch(ObjectName) && this.FontName.IsMatch(FontName);

    public bool Equals(Rule Other) =>
        ObjectName.ToString() == Other.ObjectName.ToString() && FontName.ToString() == Other.FontName.ToString();
}
