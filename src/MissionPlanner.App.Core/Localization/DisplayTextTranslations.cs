namespace MissionPlanner.App.Core.Localization;

/// <summary>
/// Reads Mission Planner's translations of the telemetry names (CurrentState's [DisplayText], such as
/// "Altitude (alt)"): ExtLibs/Utilities/Resources/strings_&lt;culture&gt;.txt, lines of
/// <c>English (unit)=translation (unit)</c>. The shared library applies them in the system's language
/// (L10NU); the app takes the names in English and translates them in its own.
/// </summary>
public static class DisplayTextTranslations
{
    /// <summary>The files and the culture each one translates into.</summary>
    public static readonly IReadOnlyList<(string Culture, string File)> Files =
    [
        ("uk", "strings_uk.txt"),
        ("zh-Hans", "strings_zhHans.txt"),
    ];

    /// <summary>
    /// English label → translated label, the "(unit)" taken off both, as the app shows the unit apart
    /// ("Altitude" → "Висота"). Comments, blank lines and the WinForms field captions
    /// (<c>roll.Field=...</c>) are skipped, and so are entries left untranslated.
    /// </summary>
    public static Dictionary<string, string> Read(string text)
    {
        var result = new Dictionary<string, string>(StringComparer.Ordinal);
        foreach (var raw in text.Split('\n'))
        {
            var line = raw.Trim().TrimStart('﻿');
            if (line.Length == 0 || line.StartsWith('#'))
                continue;
            var eq = line.IndexOf('=');
            // L10NU takes only lines with a single '='
            if (eq <= 0 || line.IndexOf('=', eq + 1) >= 0)
                continue;
            var key = line[..eq].Trim();
            if (key.EndsWith(".Field", StringComparison.Ordinal))
                continue;
            var english = Label(key);
            var translated = Label(line[(eq + 1)..]);
            if (english.Length == 0 || translated.Length == 0 || translated == english)
                continue;
            result.TryAdd(english, translated);
        }

        return result;
    }

    // "Altitude (alt)" → "Altitude", as QuickValueCatalog.SplitLabel does
    private static string Label(string text)
    {
        text = text.Trim();
        var open = text.LastIndexOf('(');
        var close = text.LastIndexOf(')');
        return open > 0 && close > open ? text[..open].Trim() : text;
    }
}
