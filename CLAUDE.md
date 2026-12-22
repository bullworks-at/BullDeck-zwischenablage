# Zwischenablage (BullDeck-Plugin)

Tasten mit hinterlegtem Text, ein Druck legt ihn in die Zwischenablage. Kennung `com.github.bullworks-at.zwischenablage`, Aktionen `.ascii` („ASCII kopieren“) und `.rtf` („RTF kopieren“). Allgemeine Regeln: siehe `..\..\CLAUDE.md`. Hervorgegangen aus „Prompt kopieren“ von Copilot Control.

## Funktion

- ASCII: Einstellung `text` (max. 5000 Zeichen) → CF_UNICODETEXT.
- RTF: Einstellung `html` (Editor im PI, contenteditable mit `execCommand`, styleWithCSS aus → `<b>`, `<i>`, `<u>`, `<strike>`, `<font color>`, `<ul>/<ol>/<li>`, `<div>`, `<br>`; max. 5000 Zeichen sichtbarer Text, HTML max. 60000). Einfügen im Editor nur als reiner Text.
- Schriftart/-größe: Liste der Schriften liefert das Plugin (`Fonts.Installed`, GDI EnumFontFamiliesEx) auf `sendToPlugin {getFonts}` per `sendToPropertyInspector`; Größe per execCommand fontSize 7 → `font-size: Npt`. RTF: Schrifttabelle \\fN, \\fsN (Standard Calibri 11).
- Beim Drücken: `RichText.Convert` → RTF („Rich Text Format“, Farbtabelle, \uN? für Nicht-ASCII) + reiner Text; dazu `RichText.Sanitize` → „HTML Format“ (CF_HTML mit Byte-Positionen). Alle drei Formate in einem OpenClipboard (bis zu 10 Versuche).
- Taste: ohne Anzeigetext nur das Symbol (98 px), mit Anzeigetext dieser in `titleColor` darunter; beim Kopieren 1,5 s grün (mit Anzeigetext „Kopiert“), ohne Text „leer“ + showAlert.

- Symbole: Einstellung `icon` (leer = Klemmbrett, sonst `fuellfeder`, `unterschrift`, `unterschrift-feder`, `dokument`, `signatur`) und `iconColor` (leer = weiß, `blue`); PNGs in `sdPlugin/symbols/<id>[-weiss].png` (196 px, vom User beigestellt), `Symbols.DataUrl` bettet sie als `<image>` ins Tastenbild ein (98 px bzw. klein über dem Text). Kein Ordner „icons“ mehr – BullDeck soll nichts nach `icons\` kopieren.

## Aufbau

- `src/ClipboardPlugin.cs` – Protokoll, `ClipSettings`; `src/RichText.cs` – HTML → RTF/Text/CF_HTML; `src/Clipboard.cs` – Win32-Zwischenablage; `src/KeyImages.cs`; `src/Symbols.cs`.
- Tests: `tests/Zwischenablage.Tests` (`test.bat`). Protokoll: `%LOCALAPPDATA%\bullworks-at\Zwischenablage\zwischenablage.log`.
- Hochladen und Release: `push.bat` eine Ebene höher in `BullDeck-Projekte`. `.github\workflows\release.yml` (liegt zuerst im Hauptordner, von Hand verschieben).
