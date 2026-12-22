using System.Globalization;
using System.Security;
using System.Text;
using System.Text.RegularExpressions;

namespace Zwischenablage;

/// <summary>
/// Tastenbilder: Klemmbrett (ASCII: Textzeilen, RTF: „A“ mit farbigen Zeilen). Ohne Anzeigetext nur das Symbol
/// (98 px wie bei den anderen Tasten), mit Anzeigetext darunter der Text in der Schriftfarbe aus BullDeck.
/// Nach dem Kopieren kurz grün, mit Anzeigetext steht dann „Kopiert“ da; ohne hinterlegten Text „leer“.
/// </summary>
public static class KeyImages
{
    const string Fg = "#FFFFFF", Ok = "#4CAF50", Warn = "#E0A030", Accent = "#56B4E9";

    static string Board(string color) =>
        $"<rect x='4.5' y='4' width='15' height='18' rx='2.2' fill='none' stroke='{color}' stroke-width='1.4'/>" +
        $"<rect x='8.5' y='2.3' width='7' height='3.6' rx='1.2' fill='{color}'/>";

    public static string AsciiIcon(string color, string accent) => Board(color) +
        $"<path d='M8 10.5h8M8 14h8M8 17.5h5' stroke='{color}' stroke-width='1.3' stroke-linecap='round'/>" +
        $"<path d='M15.3 17.5h1' stroke='{accent}' stroke-width='1.3' stroke-linecap='round'/>";

    public static string RtfIcon(string color, string accent) => Board(color) +
        $"<text x='8.6' y='14.4' font-family='Georgia, serif' font-size='6.8' font-weight='700' fill='{accent}'>A</text>" +
        $"<path d='M13 11h3M13 14h3' stroke='{color}' stroke-width='1.3' stroke-linecap='round'/>" +
        $"<path d='M8 17.8h8' stroke='{color}' stroke-width='1.3' stroke-linecap='round'/>";

    /// <param name="rtf">RTF-Taste (sonst ASCII).</param>
    /// <param name="caption">Anzeigetext aus BullDeck; leer = kein Text.</param>
    /// <param name="state">"" normal, "ok" gerade kopiert, "empty" kein Text hinterlegt.</param>
    /// <param name="textColor">Schriftfarbe aus BullDeck (titleColor).</param>
    /// <param name="symbol">Gewähltes Symbol (PNG-Data-URL) statt des Klemmbretts.</param>
    public static string Svg(bool rtf, string caption, string state, string textColor = Fg, string? symbol = null)
    {
        var sb = new StringBuilder("<svg xmlns='http://www.w3.org/2000/svg' width='144' height='144' viewBox='0 0 144 144'>");
        if (state == "ok") sb.Append("<rect width='144' height='144' fill='").Append(Ok).Append("'/>");
        string accent = state == "ok" ? Fg : Accent;
        string icon = rtf ? RtfIcon(Fg, accent) : AsciiIcon(Fg, accent);
        caption = caption.Replace("\r", "").Replace('\n', ' ').Trim();
        if (caption.Length == 0)
        {
            if (symbol != null) return sb.Append("<image x='23' y='23' width='98' height='98' href='").Append(symbol).Append("'/></svg>").ToString();
            return sb.Append("<g transform='translate(23 23) scale(4.0833)'>").Append(icon).Append("</g></svg>").ToString();
        }
        if (symbol != null) sb.Append("<image x='45.6' y='18' width='52.8' height='52.8' href='").Append(symbol).Append("'/>");
        else sb.Append("<g transform='translate(45.6 18) scale(2.2)'>").Append(icon).Append("</g>");
        string text = state == "ok" ? "Kopiert" : state == "empty" ? "leer" : caption;
        string color = state == "empty" ? Warn : state == "ok" ? Fg : CleanColor(textColor);
        var t = text.Length <= 13 ? text : text[..12].TrimEnd() + "…";
        float size = t.Length <= 6 ? 30 : t.Length <= 9 ? 24 : t.Length <= 11 ? 20 : 18;
        sb.Append($"<text x='72' y='112' font-family='Segoe UI, Arial, sans-serif' font-size='{size.ToString(CultureInfo.InvariantCulture)}' font-weight='700' fill='{color}' text-anchor='middle'>{SecurityElement.Escape(t)}</text>");
        return sb.Append("</svg>").ToString();
    }

    public static string DataUrl(bool rtf, string caption, string state, string textColor = Fg, string? symbol = null) =>
        "data:image/svg+xml;base64," + Convert.ToBase64String(Encoding.UTF8.GetBytes(Svg(rtf, caption, state, textColor, symbol)));

    /// <summary>Nur #RRGGBB übernehmen, sonst weiß.</summary>
    public static string CleanColor(string? c) => c != null && Regex.IsMatch(c, "^#[0-9a-fA-F]{6}$") ? c : Fg;
}
