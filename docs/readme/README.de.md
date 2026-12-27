<p align="center">
  <picture>
    <source media="(prefers-color-scheme: dark)" srcset="../images/logo-white.svg">
    <img src="../images/logo-black.svg" alt="keybosu!" width="140">
  </picture>
</p>

<h1 align="center">keybosu!</h1>

<p align="center">
  <b>Deine ganze Tastatur ist das Spielfeld.</b><br>
  Ein Ruleset für <a href="https://github.com/ppy/osu">osu!lazer</a>: In den Tasten einer Bildschirmtastatur wachsen Quadrate, und du drückst jede Taste in dem Moment, in dem ihr Quadrat voll ist.
</p>

<p align="center">
  <a href="../../README.md">English</a> · <a href="README.tr.md">Türkçe</a> · <a href="README.ru.md">Русский</a> · <a href="README.pl.md">Polski</a> · <b>Deutsch</b> · <a href="README.fr.md">Français</a> · <a href="README.es.md">Español</a> · <a href="README.pt-br.md">Português (Brasil)</a> · <a href="README.ja.md">日本語</a> · <a href="README.ko.md">한국어</a> · <a href="README.zh.md">简体中文</a>
</p>

<p align="center">
  <img src="../images/gameplay.webp" alt="keybosu!">
  <br><sub>YouTube: <a href="https://youtu.be/TPU9UsV1yOU">1</a> · <a href="https://youtu.be/KfI2sbvGv0E">2</a></sub>
</p>

## So wird gespielt

- Alle deine osu!-Beatmaps funktionieren: Sie werden automatisch umgewandelt.
- **Drücke die Taste, wenn das Quadrat sie ausfüllt.** Genau im richtigen Moment ist es am hellsten; verblasst es, bist du zu spät.
- Aus Versehen die Taste **direkt daneben** getroffen? Das zählt trotzdem, eine Stufe niedriger: Ok statt Great, Meh statt Ok.
- **Spinner:** Halte die Leertaste, bis der Spinner endet.

## Mods

Die Mods, die du aus osu! kennst, und die eigenen von keybosu!:

- **Original Density** – alle Noten der Map auf allen Tasten (normalerweise werden Maps vereinfacht)
- **Exact Keys** – eine Taste neben der richtigen bewirkt nichts
- **Left Hand / Right Hand** – eine Hälfte der Tastatur, zum Spielen mit einer Hand
- **Home Row** – nur die acht Tasten, auf denen deine Finger ruhen

## Installation

1. Lade `osu.Game.Rulesets.Keybosu.dll` aus dem [neuesten Release](https://github.com/egehankara/keybosu/releases/latest) herunter.
2. Lege die Datei in den Ordner `rulesets` in deinem osu!lazer-Datenordner (erstelle ihn, falls er fehlt):
   - Windows: `%AppData%\osu\rulesets\`
   - Linux: `~/.local/share/osu/rulesets/`
   - macOS: `~/Library/Application Support/osu/rulesets/`
3. Starte osu!lazer neu. **keybosu!** steht jetzt in der Liste der Spielmodi.

## Einstellungen

Wähle, was auf deinen Tasten steht (29 Layouts), was in der Bildschirmmitte liegt und wie die Tasten aussehen.

Klicke im Tasten-Editor auf eine Taste, um die Farben aller Tasten, der Grundreihe oder nur dieser Taste zu ändern. Deinen Skin kannst du als Code teilen.

![keybosu!](../images/key-look-editor.png)

## Gut zu wissen

- Eigene Rulesets geben nie PP.
- Replays werden noch nicht aufgezeichnet.
- Fehler gefunden oder eine Idee? [Öffne ein Issue](https://github.com/egehankara/keybosu/issues/new/choose).
- Klingt ein Text im Spiel seltsam? [Sag Bescheid](https://github.com/egehankara/keybosu/issues/new/choose), dann wird er verbessert.

Details zu den Mods, zur Umwandlung der Maps und zum Kompilieren: [englische README](../../README.md).
