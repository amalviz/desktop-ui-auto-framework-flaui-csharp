namespace AutoDesktopUi.Utilities;

/// <summary>
/// Normalizes calculator display strings for assertions (spacing, non-breaking spaces).
/// </summary>
public static class DisplayTextNormalizer
{
    public static string StripGroupingAndSpaces(string raw)
    {
        var s = raw.Trim();
        var separators = new[] { ' ', '\u00A0' };
        foreach (var sep in separators)
            s = s.Replace(sep.ToString(), string.Empty);

        return s;
    }
}
