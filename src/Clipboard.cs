using System.Runtime.InteropServices;
using System.Text;

namespace Zwischenablage;

/// <summary>Text bzw. formatierten Text in die Windows-Zwischenablage legen.</summary>
public static class Clipboard
{
    const uint CF_UNICODETEXT = 13;

    public static bool SetText(string text) => Set(text, null, null);

    /// <summary>Formatierter Text: RTF (Word, Outlook, WordPad), HTML (Browser, Teams, neues Outlook) und reiner Text.</summary>
    public static bool SetRich(string plain, string rtf, byte[] html) => Set(plain, rtf, html);

    static bool Set(string plain, string? rtf, byte[]? html)
    {
        // Die Zwischenablage kann kurz von einem anderen Programm belegt sein: einige Male versuchen
        for (int i = 0; i < 10; i++)
        {
            if (OpenClipboard(IntPtr.Zero))
            {
                try
                {
                    EmptyClipboard();
                    if (!Put(CF_UNICODETEXT, Encoding.Unicode.GetBytes(plain + "\0"))) return false;
                    if (rtf != null) Put(RegisterClipboardFormatW("Rich Text Format"), Encoding.ASCII.GetBytes(rtf + "\0"));
                    if (html != null) Put(RegisterClipboardFormatW("HTML Format"), html);
                    return true;
                }
                finally { CloseClipboard(); }
            }
            Thread.Sleep(50);
        }
        return false;
    }

    static bool Put(uint format, byte[] data)
    {
        var h = GlobalAlloc(0x0002 /* GMEM_MOVEABLE */, (UIntPtr)data.Length);
        if (h == IntPtr.Zero) return false;
        var p = GlobalLock(h);
        Marshal.Copy(data, 0, p, data.Length);
        GlobalUnlock(h);
        if (SetClipboardData(format, h) != IntPtr.Zero) return true; // gehört jetzt der Zwischenablage
        GlobalFree(h);
        return false;
    }

    [DllImport("user32.dll", SetLastError = true)] static extern bool OpenClipboard(IntPtr owner);
    [DllImport("user32.dll")] static extern bool CloseClipboard();
    [DllImport("user32.dll")] static extern bool EmptyClipboard();
    [DllImport("user32.dll")] static extern IntPtr SetClipboardData(uint format, IntPtr mem);
    [DllImport("user32.dll", CharSet = CharSet.Unicode)] static extern uint RegisterClipboardFormatW(string name);
    [DllImport("kernel32.dll")] static extern IntPtr GlobalAlloc(uint flags, UIntPtr bytes);
    [DllImport("kernel32.dll")] static extern IntPtr GlobalLock(IntPtr h);
    [DllImport("kernel32.dll")] static extern bool GlobalUnlock(IntPtr h);
    [DllImport("kernel32.dll")] static extern IntPtr GlobalFree(IntPtr h);
}
