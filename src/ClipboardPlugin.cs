using System.Net.WebSockets;
using System.Text;
using System.Text.Json.Nodes;

// Die Zwischenablage wird über Windows-APIs gefüllt: nur unter Windows.
[assembly: System.Runtime.Versioning.SupportedOSPlatform("windows")]

namespace Zwischenablage;

/// <summary>Einstellungen einer Taste.</summary>
public sealed record ClipSettings(string Text, string Html, string Icon = "", bool IconBlue = false)
{
    /// <summary>Höchstens so viele Zeichen Text (bei RTF: sichtbarer Text).</summary>
    public const int MaxLength = 5000;
    /// <summary>Obergrenze für das gespeicherte HTML der RTF-Taste (Formatierung braucht Platz).</summary>
    public const int MaxHtml = 60000;

    public static ClipSettings Parse(JsonObject? s)
    {
        string Str(string k) => s?[k] is JsonValue v && v.TryGetValue<string>(out var x) ? x : "";
        var t = Str("text"); if (t.Length > MaxLength) t = t[..MaxLength];
        var h = Str("html"); if (h.Length > MaxHtml) h = h[..MaxHtml];
        return new ClipSettings(t, h, Str("icon").Trim(), Str("iconColor") == "blue");
    }
}

/// <summary>
/// Plugin im Stream-Deck-Format für BullDeck: Tasten mit hinterlegtem Text, ein Druck legt ihn in die Zwischenablage.
///  • ASCII kopieren: reiner Text (bis 5000 Zeichen)
///  • RTF kopieren:  formatierter Text (Fett, Kursiv, Farben, Listen) als RTF, HTML und reiner Text
/// Start: Zwischenablage.exe -port P -pluginUUID U -registerEvent registerPlugin -info {...}
/// </summary>
public static class ClipboardPlugin
{
    public const string AsciiUuid = "com.github.bullworks-at.zwischenablage.ascii";
    public const string RtfUuid = "com.github.bullworks-at.zwischenablage.rtf";

    sealed class Ctx
    {
        public JsonObject Settings = new();
        public bool Rtf;
        public string Title = "", TitleColor = "#FFFFFF";
        public string? Image;
        public long OkUntil;
    }

    static readonly Dictionary<string, Ctx> Contexts = new();
    static readonly object Lock = new();
    static ClientWebSocket? _ws;
    static readonly SemaphoreSlim SendLock = new(1, 1);

    public static int Main(string[] args)
    {
        if (!OperatingSystem.IsWindows()) { Console.Error.WriteLine("Nur unter Windows."); return 1; }
        Log.ToFile(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "bullworks-at", "Zwischenablage", "zwischenablage.log"));
        string Arg(string n) { int i = Array.IndexOf(args, n); return i >= 0 && i + 1 < args.Length ? args[i + 1] : throw new ArgumentException($"{n} fehlt"); }
        var port = int.Parse(Arg("-port"));
        var uuid = Arg("-pluginUUID");
        var reg = Arg("-registerEvent");

        _ws = new ClientWebSocket();
        _ws.ConnectAsync(new Uri($"ws://127.0.0.1:{port}"), default).GetAwaiter().GetResult();
        Send(new JsonObject { ["event"] = reg, ["uuid"] = uuid });
        Log.Info("Zwischenablage-Plugin verbunden");

        var buf = new byte[1 << 16];
        while (_ws.State == WebSocketState.Open)
        {
            var ms = new MemoryStream();
            WebSocketReceiveResult r;
            try
            {
                do { r = _ws.ReceiveAsync(buf, default).GetAwaiter().GetResult(); ms.Write(buf, 0, r.Count); }
                while (!r.EndOfMessage && r.MessageType != WebSocketMessageType.Close);
            }
            catch (WebSocketException) { break; }
            if (r.MessageType == WebSocketMessageType.Close) break;
            try { Handle(JsonNode.Parse(Encoding.UTF8.GetString(ms.ToArray()))!.AsObject()); }
            catch (Exception e) { Log.Error("Nachricht: " + e.Message); }
        }
        return 0;
    }

    static void Send(JsonObject m)
    {
        var ws = _ws;
        if (ws?.State != WebSocketState.Open) return;
        SendLock.Wait();
        try { ws.SendAsync(Encoding.UTF8.GetBytes(m.ToJsonString()), WebSocketMessageType.Text, true, default).GetAwaiter().GetResult(); }
        catch (Exception) { }
        finally { SendLock.Release(); }
    }

    static void Handle(JsonObject m)
    {
        var ev = (string?)m["event"]; var ctx = (string?)m["context"]; var action = (string?)m["action"];
        var settings = m["payload"]?["settings"] as JsonObject;
        switch (ev)
        {
            case "willAppear":
                if (action != AsciiUuid && action != RtfUuid) return;
                lock (Lock) Contexts[ctx!] = new Ctx { Settings = (JsonObject?)settings?.DeepClone() ?? new JsonObject(), Rtf = action == RtfUuid };
                UpdateKey(ctx!);
                break;
            case "willDisappear":
                lock (Lock) Contexts.Remove(ctx!);
                break;
            case "didReceiveSettings":
                lock (Lock) if (Contexts.TryGetValue(ctx!, out var c)) c.Settings = (JsonObject?)settings?.DeepClone() ?? new JsonObject();
                UpdateKey(ctx!);
                break;
            case "titleParametersDidChange":
                lock (Lock)
                    if (Contexts.TryGetValue(ctx!, out var tc))
                    {
                        tc.Title = (string?)m["payload"]?["title"] ?? "";
                        tc.TitleColor = KeyImages.CleanColor((string?)m["payload"]?["titleParameters"]?["titleColor"]);
                    }
                UpdateKey(ctx!);
                break;
            case "sendToPlugin":
                // Der Editor fragt nach den installierten Schriften (der Browser darf sie nicht selbst auflisten)
                if (m["payload"]?["getFonts"] is not null)
                {
                    var arr = new JsonArray();
                    try { foreach (var f in Fonts.Installed()) arr.Add(f); }
                    catch (Exception e) { Log.Error("Schriften: " + e.Message); }
                    Send(new JsonObject { ["event"] = "sendToPropertyInspector", ["context"] = ctx, ["action"] = action, ["payload"] = new JsonObject { ["fonts"] = arr } });
                }
                break;
            case "keyDown":
                lock (Lock)
                {
                    if (!Contexts.TryGetValue(ctx!, out var kc)) return;
                    // Einstellungen aus dem Tastendruck (aktueller als die gemerkten)
                    if (settings != null) kc.Settings = (JsonObject)settings.DeepClone();
                }
                Copy(ctx!);
                break;
        }
    }

    static void Copy(string ctx)
    {
        ClipSettings s; bool rtf;
        lock (Lock) { if (!Contexts.TryGetValue(ctx, out var c)) return; s = ClipSettings.Parse(c.Settings); rtf = c.Rtf; }
        bool ok; int chars;
        try
        {
            if (rtf)
            {
                var r = RichText.Convert(s.Html);
                chars = r.Plain.Length;
                ok = chars > 0 && Clipboard.SetRich(r.Plain, r.Rtf, RichText.ClipboardHtml(RichText.Sanitize(s.Html)));
            }
            else
            {
                chars = s.Text.Length;
                ok = chars > 0 && Clipboard.SetText(s.Text);
            }
        }
        catch (Exception e) { Log.Error("Kopieren: " + e.Message); ok = false; chars = -1; }
        if (!ok)
        {
            Log.Warn(chars == 0 ? "Kein Text hinterlegt" : "Zwischenablage ist belegt");
            Send(new JsonObject { ["event"] = "showAlert", ["context"] = ctx });
            return;
        }
        Log.Info($"{(rtf ? "RTF" : "Text")} kopiert ({chars} Zeichen)");
        lock (Lock) if (Contexts.TryGetValue(ctx, out var oc)) oc.OkUntil = Environment.TickCount64 + 1500;
        UpdateKey(ctx);
        Task.Delay(1600).ContinueWith(_ => UpdateKey(ctx));
    }

    static void UpdateKey(string ctx)
    {
        string img;
        lock (Lock)
        {
            if (!Contexts.TryGetValue(ctx, out var c)) return;
            var s = ClipSettings.Parse(c.Settings);
            bool empty = c.Rtf ? RichText.Convert(s.Html).Plain.Length == 0 : s.Text.Length == 0;
            img = KeyImages.DataUrl(c.Rtf, c.Title, Environment.TickCount64 < c.OkUntil ? "ok" : empty ? "empty" : "", c.TitleColor, Symbols.DataUrl(s.Icon, s.IconBlue));
            if (img == c.Image) return;
            c.Image = img;
        }
        Send(new JsonObject { ["event"] = "setImage", ["context"] = ctx, ["payload"] = new JsonObject { ["image"] = img, ["target"] = 0 } });
    }
}
