using System.Runtime.InteropServices;

namespace Zwischenablage;

/// <summary>Namen aller in Windows installierten Schriftfamilien (GDI EnumFontFamiliesEx), alphabetisch.</summary>
public static class Fonts
{
    static List<string>? _cache;

    public static List<string> Installed()
    {
        if (_cache != null) return _cache;
        var names = new SortedSet<string>(StringComparer.OrdinalIgnoreCase);
        var dc = GetDC(IntPtr.Zero);
        try
        {
            var lf = new LOGFONTW { lfCharSet = 1 /* DEFAULT_CHARSET: alle Familien */ };
            EnumFontFamExProc cb = (ref ENUMLOGFONTEXW e, IntPtr tm, uint type, IntPtr l) =>
            {
                var n = e.elfLogFont.lfFaceName;
                if (n.Length > 0 && n[0] != '@') names.Add(n);   // „@…“ = senkrechte Varianten
                return 1;
            };
            EnumFontFamiliesExW(dc, ref lf, cb, IntPtr.Zero, 0);
            GC.KeepAlive(cb);
        }
        finally { ReleaseDC(IntPtr.Zero, dc); }
        return _cache = names.ToList();
    }

    delegate int EnumFontFamExProc(ref ENUMLOGFONTEXW lpelfe, IntPtr lpntme, uint fontType, IntPtr lParam);

    [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
    struct LOGFONTW
    {
        public int lfHeight, lfWidth, lfEscapement, lfOrientation, lfWeight;
        public byte lfItalic, lfUnderline, lfStrikeOut, lfCharSet, lfOutPrecision, lfClipPrecision, lfQuality, lfPitchAndFamily;
        [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 32)] public string lfFaceName;
    }

    [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
    struct ENUMLOGFONTEXW
    {
        public LOGFONTW elfLogFont;
        [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 64)] public string elfFullName;
        [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 32)] public string elfStyle;
        [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 32)] public string elfScript;
    }

    [DllImport("gdi32.dll", CharSet = CharSet.Unicode)] static extern int EnumFontFamiliesExW(IntPtr hdc, ref LOGFONTW lf, EnumFontFamExProc proc, IntPtr lParam, uint flags);
    [DllImport("user32.dll")] static extern IntPtr GetDC(IntPtr h);
    [DllImport("user32.dll")] static extern int ReleaseDC(IntPtr h, IntPtr dc);
}
