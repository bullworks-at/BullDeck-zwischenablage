namespace Zwischenablage;

/// <summary>
/// Mitgelieferte Symbole (Ordner „symbols“ im Plugin), in den Einstellungen wählbar wie bei Sound Control.
/// Jedes Symbol gibt es in Weiß (für dunkle Tasten) und Dunkelblau (für helle Tasten).
/// </summary>
public static class Symbols
{
    /// <summary>Kennung → Anzeigename (Reihenfolge wie in der Auswahl).</summary>
    public static readonly (string Id, string Name)[] All =
    {
        ("fuellfeder", "Füllfeder"),
        ("unterschrift", "Unterschrift"),
        ("unterschrift-feder", "Unterschrift mit Füllfeder"),
        ("dokument", "Signiertes Dokument"),
        ("signatur", "Digitale Signatur"),
    };

    static readonly Dictionary<string, string?> Cache = new();

    /// <summary>PNG als Data-URL, null = kein Symbol gewählt oder Datei fehlt (dann das Klemmbrett).</summary>
    public static string? DataUrl(string id, bool blue)
    {
        if (id.Length == 0 || !All.Any(s => s.Id == id)) return null;
        var file = id + (blue ? "" : "-weiss") + ".png";
        lock (Cache)
        {
            if (Cache.TryGetValue(file, out var c)) return c;
            var path = Path.Combine(AppContext.BaseDirectory, "symbols", file);
            try { c = "data:image/png;base64," + Convert.ToBase64String(File.ReadAllBytes(path)); }
            catch (IOException) { Log.Warn("Symbol fehlt: " + path); c = null; }
            return Cache[file] = c;
        }
    }
}
