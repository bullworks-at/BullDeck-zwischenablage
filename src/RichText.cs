using System.Globalization;
using System.Net;
using System.Text;
using System.Text.RegularExpressions;

namespace Zwischenablage;

/// <summary>
/// Wandelt das HTML aus dem Editor (Fett, Kursiv, Unterstrichen, Durchgestrichen, Schriftfarbe, Aufzählungen,
/// Absätze) in RTF, in reinen Text und in das Windows-Format „HTML Format“ um. Unbekannte Tags werden
/// übergangen, ihr Text bleibt erhalten.
/// </summary>
public static class RichText
{
    static readonly Regex Token = new(@"<(/?)([a-zA-Z0-9]+)([^>]*)>|([^<]+)", RegexOptions.Compiled);
    static readonly Regex ColorAttr = new(@"color\s*=\s*[""']?(#[0-9a-fA-F]{6}|#[0-9a-fA-F]{3})|color\s*:\s*(#[0-9a-fA-F]{6}|#[0-9a-fA-F]{3}|rgb\(\s*\d+\s*,\s*\d+\s*,\s*\d+\s*\))", RegexOptions.Compiled | RegexOptions.IgnoreCase);

    sealed class Style { public bool B, I, U, S; public int Color; public Style Copy() => (Style)MemberwiseClone(); }

    /// <summary>Ergebnis: RTF-Dokument und reiner Text (für Programme ohne Formatierung).</summary>
    public sealed record Result(string Rtf, string Plain);

    public static Result Convert(string html)
    {
        var body = new StringBuilder();
        var plain = new StringBuilder();
        var colors = new List<string>();      // Farbtabelle, Index 1…n
        var stack = new Stack<(string Tag, Style Style)>();
        var cur = new Style();
        var lists = new Stack<(bool Ordered, int Count)>();
        bool lineStart = true, anyText = false;

        void Para()
        {
            // neuer Absatz (nicht am Anfang, nicht doppelt)
            if (!anyText || lineStart) return;
            body.Append("\\par\n");
            plain.Append("\r\n");
            lineStart = true;
        }
        void ApplyStyle(Style s)
        {
            body.Append(s.B ? "\\b" : "\\b0").Append(s.I ? "\\i" : "\\i0").Append(s.U ? "\\ul" : "\\ulnone").Append(s.S ? "\\strike" : "\\strike0")
                .Append("\\cf").Append(s.Color).Append(' ');
        }
        void ListIndent() => body.Append(lists.Count > 0 ? $"\\pard\\li{360 * lists.Count}\\fi-260 " : "\\pard ");

        foreach (Match m in Token.Matches(html))
        {
            if (m.Groups[4].Success)
            {
                var text = WebUtility.HtmlDecode(m.Groups[4].Value).Replace('\u00A0', ' ').Replace("\r", "").Replace("\n", " ");
                if (text.Length == 0) continue;
                if (lineStart) { ListIndent(); ApplyStyle(cur); }
                body.Append(Escape(text));
                plain.Append(text);
                lineStart = false; anyText = true;
                continue;
            }
            bool close = m.Groups[1].Value == "/";
            string tag = m.Groups[2].Value.ToLowerInvariant(), attrs = m.Groups[3].Value;
            switch (tag)
            {
                case "br":
                    if (lineStart && anyText) { body.Append("\\par\n"); plain.Append("\r\n"); }
                    else if (!lineStart) { body.Append("\\par\n"); plain.Append("\r\n"); lineStart = true; }
                    else { body.Append("\\pard\\par\n"); plain.Append("\r\n"); anyText = true; }
                    continue;
                case "div": case "p": case "h1": case "h2": case "h3":
                    Para();
                    if (tag[0] == 'h') goto case "b";
                    continue;
                case "ul": case "ol":
                    Para();
                    if (close) { if (lists.Count > 0) lists.Pop(); }
                    else lists.Push((tag == "ol", 0));
                    continue;
                case "li":
                    if (close) { Para(); continue; }
                    Para();
                    {
                        var (ordered, count) = lists.Count > 0 ? lists.Pop() : (false, 0);
                        count++;
                        lists.Push((ordered, count));
                        ListIndent(); ApplyStyle(new Style());
                        var mark = ordered ? count.ToString(CultureInfo.InvariantCulture) + "." : "\u2022";
                        body.Append(Escape(mark)).Append("\\tab ");
                        plain.Append(new string(' ', 2 * (lists.Count - 1))).Append(mark).Append(' ');
                        ApplyStyle(cur);
                        lineStart = false; anyText = true;
                    }
                    continue;
                case "b": case "strong": case "i": case "em": case "u": case "s": case "strike": case "del": case "font": case "span":
                    break;
                default:
                    continue;
            }
            // Zeichenformate: beim Öffnen Stil merken, beim Schließen zurück
            if (close)
            {
                while (stack.Count > 0)
                {
                    var (t, s) = stack.Pop();
                    cur = s;
                    if (t == tag || (t == "strong" && tag == "b") || (t == "em" && tag == "i")) break;
                }
                if (!lineStart) ApplyStyle(cur);
                continue;
            }
            stack.Push((tag, cur));
            cur = cur.Copy();
            switch (tag)
            {
                case "b": case "strong": case "h1": case "h2": case "h3": cur.B = true; break;
                case "i": case "em": cur.I = true; break;
                case "u": cur.U = true; break;
                case "s": case "strike": case "del": cur.S = true; break;
            }
            var a = attrs.ToLowerInvariant();
            if (a.Contains("font-weight: bold") || a.Contains("font-weight:bold") || a.Contains("font-weight: 700")) cur.B = true;
            if (a.Contains("font-style: italic")) cur.I = true;
            if (a.Contains("underline")) cur.U = true;
            if (a.Contains("line-through")) cur.S = true;
            var cm = ColorAttr.Match(attrs);
            if (cm.Success && ParseColor(cm.Groups[1].Success ? cm.Groups[1].Value : cm.Groups[2].Value) is { } col)
            {
                int idx = colors.IndexOf(col);
                if (idx < 0) { colors.Add(col); idx = colors.Count - 1; }
                cur.Color = idx + 1;
            }
            if (!lineStart) ApplyStyle(cur);
        }

        // letzten Absatzwechsel weglassen (sonst hängt beim Einfügen eine Leerzeile an)
        var bodyText = body.ToString();
        if (bodyText.EndsWith("\\par\n")) bodyText = bodyText[..^5];
        var rtf = new StringBuilder("{\\rtf1\\ansi\\ansicpg1252\\deff0\\uc1{\\fonttbl{\\f0\\fswiss Calibri;}}{\\colortbl ;");
        foreach (var c in colors)
            rtf.Append($"\\red{System.Convert.ToInt32(c[1..3], 16)}\\green{System.Convert.ToInt32(c[3..5], 16)}\\blue{System.Convert.ToInt32(c[5..7], 16)};");
        rtf.Append("}\n\\f0\\fs22 ").Append(bodyText).Append("}");
        return new Result(rtf.ToString(), plain.ToString().TrimEnd());
    }

    /// <summary>#RGB, #RRGGBB oder rgb(r, g, b) → #RRGGBB.</summary>
    static string? ParseColor(string v)
    {
        v = v.Trim();
        if (v.StartsWith("rgb", StringComparison.OrdinalIgnoreCase))
        {
            var n = Regex.Matches(v, @"\d+").Select(x => Math.Clamp(int.Parse(x.Value, CultureInfo.InvariantCulture), 0, 255)).ToArray();
            return n.Length >= 3 ? $"#{n[0]:X2}{n[1]:X2}{n[2]:X2}" : null;
        }
        if (v.Length == 4) return $"#{v[1]}{v[1]}{v[2]}{v[2]}{v[3]}{v[3]}".ToUpperInvariant();
        return v.Length == 7 ? v.ToUpperInvariant() : null;
    }

    /// <summary>Text für RTF: \ { } maskieren, alles außerhalb von ASCII als \uN? (Unicode).</summary>
    public static string Escape(string s)
    {
        var sb = new StringBuilder(s.Length);
        foreach (var ch in s)
        {
            if (ch == '\\' || ch == '{' || ch == '}') sb.Append('\\').Append(ch);
            else if (ch == '\t') sb.Append("\\tab ");
            else if (ch < 128) sb.Append(ch);
            else sb.Append("\\u").Append((short)ch).Append('?');
        }
        return sb.ToString();
    }

    /// <summary>Windows-Zwischenablageformat „HTML Format“ (UTF-8 mit Kopf und Byte-Positionen).</summary>
    public static byte[] ClipboardHtml(string fragment)
    {
        const string head = "Version:0.9\r\nStartHTML:{0:D10}\r\nEndHTML:{1:D10}\r\nStartFragment:{2:D10}\r\nEndFragment:{3:D10}\r\n";
        string pre = "<html><body style=\"font-family:Calibri,sans-serif;font-size:11pt\"><!--StartFragment-->", post = "<!--EndFragment--></body></html>";
        int headLen = Encoding.UTF8.GetByteCount(string.Format(CultureInfo.InvariantCulture, head, 0, 0, 0, 0));
        int startHtml = headLen, startFrag = startHtml + Encoding.UTF8.GetByteCount(pre);
        int endFrag = startFrag + Encoding.UTF8.GetByteCount(fragment), endHtml = endFrag + Encoding.UTF8.GetByteCount(post);
        var all = string.Format(CultureInfo.InvariantCulture, head, startHtml, endHtml, startFrag, endFrag) + pre + fragment + post;
        return Encoding.UTF8.GetBytes(all + "\0");
    }

    /// <summary>Nur erlaubte Tags behalten (für „HTML Format“): Skripte, Stile und Ereignisse fallen weg.</summary>
    public static string Sanitize(string html)
    {
        var sb = new StringBuilder();
        bool skip = false;   // Inhalt von script/style nicht übernehmen
        foreach (Match m in Token.Matches(html))
        {
            if (m.Groups[4].Success) { if (!skip) sb.Append(m.Groups[4].Value); continue; }
            var tag = m.Groups[2].Value.ToLowerInvariant();
            if (tag is "script" or "style") { skip = m.Groups[1].Value != "/"; continue; }
            if (tag is not ("b" or "strong" or "i" or "em" or "u" or "s" or "strike" or "br" or "div" or "p" or "ul" or "ol" or "li" or "font" or "span")) continue;
            if (m.Groups[1].Value == "/") { if (tag != "br") sb.Append("</").Append(tag).Append('>'); continue; }
            var cm = ColorAttr.Match(m.Groups[3].Value);
            if (cm.Success && (tag is "font" or "span") && ParseColor(cm.Groups[1].Success ? cm.Groups[1].Value : cm.Groups[2].Value) is { } c)
                sb.Append('<').Append(tag).Append(" style=\"color:").Append(c).Append("\">");
            else sb.Append('<').Append(tag).Append('>');
        }
        return sb.ToString();
    }
}
