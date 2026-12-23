using System.Text;
using System.Text.Json.Nodes;
using Zwischenablage;
using Xunit;

public class RichTextTests
{
    [Fact]
    public void Formate_werden_zu_RTF()
    {
        var r = RichText.Convert("Hallo <b>fett</b> <i>kursiv</i> <u>unter</u> <strike>weg</strike>");
        Assert.StartsWith("{\\rtf1", r.Rtf);
        Assert.Contains("\\b\\i0", r.Rtf);
        Assert.Contains("\\b0\\i\\ulnone", r.Rtf);
        Assert.Contains("\\b0\\i0\\ul\\", r.Rtf);
        Assert.Contains("\\strike\\", r.Rtf);
        Assert.Equal("Hallo fett kursiv unter weg", r.Plain);
        Assert.EndsWith("}", r.Rtf);
    }

    [Fact]
    public void Farben_kommen_in_die_Farbtabelle()
    {
        var r = RichText.Convert("<font color=\"#ff0000\">rot</font> <span style=\"color: rgb(0, 0, 255);\">blau</span>");
        Assert.Contains("\\red255\\green0\\blue0;", r.Rtf);
        Assert.Contains("\\red0\\green0\\blue255;", r.Rtf);
        // nach der Farbe folgen Schrift und Größe (\f0\fs22 = Calibri 11)
        Assert.Contains("\\cf1\\f0\\fs22 rot", r.Rtf);
        Assert.Contains("\\cf2\\f0\\fs22 blau", r.Rtf);
    }

    [Fact]
    public void Schriftart_und_Groesse()
    {
        var r = RichText.Convert("A <font face=\"Georgia\"><span style=\"font-size: 14pt;\">gross</span></font> <font face=\"'Times New Roman', serif\">T</font>");
        Assert.Contains("{\\f0\\fnil Calibri;}{\\f1\\fnil Georgia;}{\\f2\\fnil Times New Roman;}", r.Rtf);
        Assert.Contains("\\f1\\fs28 gross", r.Rtf);
        Assert.Contains("\\f2\\fs22 T", r.Rtf);
        Assert.Equal("A gross T", r.Plain);
        Assert.Equal("<font style=\"font-family:'Georgia'\"><span style=\"font-size:14pt\">g</span></font>",
            RichText.Sanitize("<font face=\"Georgia\"><span style=\"font-size: 14pt;\">g</span></font>"));
    }

    [Fact]
    public void Listen_und_Absaetze()
    {
        var r = RichText.Convert("Start<ul><li>eins</li><li>zwei</li></ul><ol><li>A</li></ol><div>Ende</div>");
        Assert.Equal("Start\r\n• eins\r\n• zwei\r\n1. A\r\nEnde", r.Plain);
        Assert.Contains("\\u8226?\\tab", r.Rtf);
        Assert.Contains("1.\\tab", r.Rtf);
        Assert.DoesNotContain("\\par\n}", r.Rtf);   // keine Leerzeile am Ende
    }

    [Fact]
    public void Sonderzeichen_werden_maskiert()
    {
        Assert.Equal("\\{a\\\\b\\} \\u196?\\u8364?", RichText.Escape("{a\\b} Ä€"));
        Assert.Equal("a < b & c", RichText.Convert("a &lt; b &amp; c").Plain);
    }

    [Fact]
    public void HTML_wird_bereinigt_und_mit_Kopf_versehen()
    {
        var clean = RichText.Sanitize("<b onclick='x()'>a</b><script>alert(1)</script><img src=x><font color='#f00'>r</font>");
        Assert.Equal("<b>a</b><font style=\"color:#FF0000\">r</font>", clean);
        var bytes = RichText.ClipboardHtml(clean);
        var s = Encoding.UTF8.GetString(bytes);
        int start = int.Parse(s.Split("StartFragment:")[1][..10]), end = int.Parse(s.Split("EndFragment:")[1][..10]);
        Assert.Equal(clean, Encoding.UTF8.GetString(bytes, start, end - start));
    }

    [Fact]
    public void Einstellungen_werden_begrenzt()
    {
        var s = ClipSettings.Parse(new JsonObject { ["text"] = new string('x', 6000) });
        Assert.Equal(5000, s.Text.Length);
        Assert.Equal("", ClipSettings.Parse(null).Html);
    }

    [Fact]
    public void Gewaehltes_Symbol_ersetzt_das_Klemmbrett()
    {
        var svg = KeyImages.Svg(true, "", "", "#FFFFFF", "data:image/png;base64,AAAA");
        Assert.Contains("<image x='23' y='23' width='98' height='98' href='data:image/png;base64,AAAA'", svg);
        Assert.Contains("<image x='45.6'", KeyImages.Svg(false, "Mail", "", "#FFFFFF", "data:image/png;base64,AAAA"));
        Assert.Null(Symbols.DataUrl("", false));
        Assert.Null(Symbols.DataUrl("gibtsnicht", false));
        var s = ClipSettings.Parse(new JsonObject { ["icon"] = "signatur", ["iconColor"] = "blue" });
        Assert.Equal(("signatur", true), (s.Icon, s.IconBlue));
    }

    [Fact]
    public void Taste_ohne_Anzeigetext_zeigt_nur_das_Symbol()
    {
        Assert.DoesNotContain("<text x='72'", KeyImages.Svg(false, "", "ok"));
        Assert.Contains("scale(4.0833)", KeyImages.Svg(true, "", ""));
        Assert.Contains("#4CAF50", KeyImages.Svg(true, "", "ok"));
        Assert.Contains(">Kopiert<", KeyImages.Svg(true, "Mail", "ok"));
        Assert.Contains(">leer<", KeyImages.Svg(false, "Mail", "empty"));
        Assert.Contains("fill='#FF0000'", KeyImages.Svg(false, "Mail", "", "#FF0000"));
    }
}
