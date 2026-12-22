# Clipboard (Zwischenablage) for BullDeck

*[Deutsche Version](README.md)*

A plugin in **Stream Deck plugin format** for [BullDeck](https://github.com/bullworks-at/bulldeck): keys with stored text. Pressing a key puts the text on the **clipboard**; paste it with Ctrl+V – for example a Copilot prompt, a signature or a text snippet.

**Windows only** (10/11).

| Action | What it does |
|---|---|
| **ASCII kopieren** (copy ASCII) | copies the stored text without formatting (up to 5000 characters) |
| **RTF kopieren** (copy RTF) | copies formatted text (up to 5000 characters): bold, italic, underline, strikethrough, text colour, bulleted and numbered lists |

## Setup

- **ASCII kopieren:** type or paste the text into the text field of the detail configuration.
- **RTF kopieren:** write the text in the editor and format it with the toolbar (B, I, U, S, colour, bullets, numbering, remove formatting; Ctrl+B/I/U work too). Pasted text comes in without foreign formatting.
- A counter shows how many of the 5000 characters are used.

## What the key shows

- Without a key title only the icon (clipboard; with an "A" for RTF), as large as on the other keys.
- With a key title, the title appears below it in the text colour from the main configuration.
- After copying, the key briefly turns green; with a title it shows "Kopiert" (copied). Without stored text it shows "leer" (empty).

## Included icons

The plugin ships a few icons (fountain pen, signature, signed document, digital signature), each in dark blue for light keys and as "… weiß" (white) for dark keys. BullDeck copies them to `icons\BullDeck-Zwischenablage` at startup and on installation; you find them under "Icon wählen …". In the Stream Deck app, pick them via "Set from file" in the plugin folder (`…\com.github.bullworks-at.zwischenablage.sdPlugin\icons`).

## What goes on the clipboard

RTF kopieren stores the text in three forms at once: **RTF** (Word, Outlook, WordPad), **HTML** (Teams, new Outlook, browsers) and **plain text** (all other programs). Each program picks the best one.

## Requirements

- Windows 10/11, .NET 10 runtime or later.
- Nothing is sent to the internet.

Log: `%LOCALAPPDATA%\bullworks-at\Zwischenablage\zwischenablage.log`.

## License

[PolyForm Strict 1.0.0](LICENSE)
