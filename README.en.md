# Clipboard (Zwischenablage) for BullDeck

*[Deutsche Version](README.md)*

A plugin in **Stream Deck plugin format** for [BullDeck](https://github.com/bullworks-at/bulldeck): keys with stored text. Pressing a key puts the text on the **clipboard**; paste it with Ctrl+V.

- **ASCII kopieren** (plain text) is useful e.g. for **AI prompts** in Copilot, ChatGPT or Claude.
- **RTF kopieren** (formatted text) is useful e.g. for **signatures in Outlook or Word**.

**Windows only** (10/11).

| Action | What it does |
|---|---|
| **ASCII kopieren** (copy ASCII) | copies the stored text without formatting (up to 5000 characters) |
| **RTF kopieren** (copy RTF) | copies formatted text (up to 5000 characters): font, font size, bold, italic, underline, strikethrough, text colour, bulleted and numbered lists |

## Setup

- **ASCII kopieren:** type or paste the text into the text field of the detail configuration.
- **RTF kopieren:** write the text in the editor and format it with the toolbar (font – all fonts installed in Windows –, font size, B, I, U, S, colour, bullets, numbering, remove formatting; Ctrl+B/I/U work too). Pasted text comes in without foreign formatting.
- A counter shows how many of the 5000 characters are used.

## What the key shows

- Without a key title only the icon (clipboard; with an "A" for RTF), as large as on the other keys.
- With a key title, the title appears below it in the text colour from the main configuration.
- After copying, the key briefly turns green; with a title it shows "Kopiert" (copied). Without stored text it shows "leer" (empty).

## Symbols

Under **Symbol** in the detail configuration you choose what the key shows – like in Sound Control: the default clipboard (with an "A" for RTF), fountain pen, signature, signature with fountain pen, signed document or digital signature. For the included symbols you also pick the **colour**: white for dark keys or dark blue for light keys. The symbols ship inside the plugin (folder `symbols`), so they also work in OpenDeck and the Stream Deck app.

## What goes on the clipboard

RTF kopieren stores the text in three forms at once: **RTF** (Word, Outlook, WordPad), **HTML** (Teams, new Outlook, browsers) and **plain text** (all other programs). Each program picks the best one.

## Requirements

- Windows 10/11, .NET 10 runtime or later.
- Nothing is sent to the internet.

Log: `%LOCALAPPDATA%\bullworks-at\Zwischenablage\zwischenablage.log`.

## Privacy

The plugin **collects no data**, contains no statistics or telemetry and **transmits nothing** – neither to me (the developer, bullworks-at) nor to any other web service.

## License

[PolyForm Strict 1.0.0](LICENSE)
