# Zwischenablage für BullDeck

*[English version](README.en.md)*

Ein Plugin im **Stream-Deck-Plugin-Format** für [BullDeck](https://github.com/bullworks-at/bulldeck): Tasten mit hinterlegtem Text. Ein Druck legt den Text in die **Zwischenablage**, mit Strg+V fügst du ihn ein – etwa einen Prompt für Copilot, eine Signatur oder einen Textbaustein.

**Läuft nur unter Windows** (10/11).

| Aktion | Was sie macht |
|---|---|
| **ASCII kopieren** | kopiert den hinterlegten Text ohne Formatierung (bis 5000 Zeichen) |
| **RTF kopieren** | kopiert formatierten Text (bis 5000 Zeichen): Fett, Kursiv, Unterstrichen, Durchgestrichen, Schriftfarbe, Aufzählungen und Nummerierungen |

## Einrichten

- **ASCII kopieren:** Text in das Textfeld der Detail Konfiguration schreiben oder einfügen.
- **RTF kopieren:** Text im Editor schreiben und mit der Formatierungsleiste gestalten (F, K, U, S, Farbe, • Liste, 1. Liste, Format entfernen; Strg+B/I/U gehen auch). Eingefügter Text kommt ohne fremde Formatierung herein.
- Ein Zähler zeigt, wie viele der 5000 Zeichen belegt sind.

## Was die Taste zeigt

- Ohne Anzeigetext nur das Symbol (Klemmbrett; bei RTF mit „A“), so groß wie bei den anderen Tasten.
- Mit Anzeigetext darunter der Text in der Schriftfarbe aus der Haupt Konfiguration.
- Nach dem Kopieren wird die Taste kurz grün, mit Anzeigetext steht „Kopiert“ da. Ist noch kein Text hinterlegt, steht „leer“ auf der Taste.

## Mitgelieferte Icons

Im Plugin liegen einige Icons (Füllfeder, Unterschrift, signiertes Dokument, digitale Signatur), jeweils in Dunkelblau für helle Tasten und als „… weiß“ für dunkle Tasten. BullDeck kopiert sie beim Start und beim Installieren nach `icons\BullDeck-Zwischenablage`, dort findest du sie bei „Icon wählen …“. In der Stream-Deck-App wählst du sie über „Bild aus Datei“ im Plugin-Ordner (`…\com.github.bullworks-at.zwischenablage.sdPlugin\icons`).

## Was in der Zwischenablage landet

RTF kopieren legt den Text gleich in drei Formen ab: als **RTF** (Word, Outlook, WordPad), als **HTML** (Teams, neues Outlook, Browser) und als **reinen Text** (alle anderen Programme). Jedes Programm nimmt sich die beste Form.

## Voraussetzungen

- Windows 10/11, .NET 10 Runtime oder neuer.
- Es wird nichts ins Internet geschickt.

Protokoll: `%LOCALAPPDATA%\bullworks-at\Zwischenablage\zwischenablage.log`.

## Lizenz

[PolyForm Strict 1.0.0](LICENSE)
