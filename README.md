# Zwischenablage für BullDeck

*[English version](README.en.md)*

Ein Plugin im **Stream-Deck-Plugin-Format** für [BullDeck](https://github.com/bullworks-at/bulldeck): Tasten mit hinterlegtem Text. Ein Druck legt den Text in die **Zwischenablage**, mit Strg+V fügst du ihn ein.

- **ASCII kopieren** (reiner Text) eignet sich z. B. für **KI-Prompts** in Copilot, ChatGPT oder Claude.
- **RTF kopieren** (formatierter Text) eignet sich z. B. für **Signaturen in Outlook oder Word**.

**Läuft nur unter Windows** (10/11).

| Aktion | Was sie macht |
|---|---|
| **ASCII kopieren** | kopiert den hinterlegten Text ohne Formatierung (bis 5000 Zeichen) |
| **RTF kopieren** | kopiert formatierten Text (bis 5000 Zeichen): Schriftart, Schriftgröße, Fett, Kursiv, Unterstrichen, Durchgestrichen, Schriftfarbe, Aufzählungen und Nummerierungen |

## Einrichten

- **ASCII kopieren:** Text in das Textfeld der Detail Konfiguration schreiben oder einfügen.
- **RTF kopieren:** Text im Editor schreiben und mit der Formatierungsleiste gestalten (Schriftart – alle in Windows installierten –, Schriftgröße, F, K, U, S, Farbe, • Liste, 1. Liste, Format entfernen; Strg+B/I/U gehen auch). Eingefügter Text kommt ohne fremde Formatierung herein.
- Ein Zähler zeigt, wie viele der 5000 Zeichen belegt sind.

## Was die Taste zeigt

- Ohne Anzeigetext nur das Symbol (Klemmbrett; bei RTF mit „A“), so groß wie bei den anderen Tasten.
- Mit Anzeigetext darunter der Text in der Schriftfarbe aus der Haupt Konfiguration.
- Nach dem Kopieren wird die Taste kurz grün, mit Anzeigetext steht „Kopiert“ da. Ist noch kein Text hinterlegt, steht „leer“ auf der Taste.

## Symbole

In der Detail Konfiguration wählst du unter **Symbol**, was auf der Taste zu sehen ist – wie bei Sound Control:

- **Standard (Klemmbrett)** – bei RTF mit „A“
- **Füllfeder**, **Unterschrift**, **Unterschrift mit Füllfeder**, **Signiertes Dokument**, **Digitale Signatur**

Bei den mitgelieferten Symbolen wählst du die **Farbe**: Weiß für dunkle Tasten oder Dunkelblau für helle Tasten. Die Symbole liegen im Plugin (Ordner `symbols`) und funktionieren so auch in OpenDeck und der Stream-Deck-App.

## Was in der Zwischenablage landet

RTF kopieren legt den Text gleich in drei Formen ab: als **RTF** (Word, Outlook, WordPad), als **HTML** (Teams, neues Outlook, Browser) und als **reinen Text** (alle anderen Programme). Jedes Programm nimmt sich die beste Form.

## Voraussetzungen

- Windows 10/11, .NET 10 Runtime oder neuer.
- Es wird nichts ins Internet geschickt.

Protokoll: `%LOCALAPPDATA%\bullworks-at\Zwischenablage\zwischenablage.log`.

## Datenschutz

Das Plugin **sammelt keine Daten**, enthält keine Statistik oder Telemetrie und **überträgt nichts** – weder an mich (den Entwickler, bullworks-at) noch an irgendeinen anderen Web-Dienst.

## Lizenz

[PolyForm Strict 1.0.0](LICENSE)
