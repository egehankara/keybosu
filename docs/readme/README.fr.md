<p align="center">
  <picture>
    <source media="(prefers-color-scheme: dark)" srcset="../images/logo-white.svg">
    <img src="../images/logo-black.svg" alt="keybosu!" width="140">
  </picture>
</p>

<h1 align="center">keybosu!</h1>

<p align="center">
  <b>Tout ton clavier est le terrain de jeu.</b><br>
  Un ruleset pour <a href="https://github.com/ppy/osu">osu!lazer</a> : des carrés grandissent dans les touches d'un clavier à l'écran, et tu appuies sur chaque touche au moment où son carré est plein.
</p>

<p align="center">
  <a href="../../README.md">English</a> · <a href="README.tr.md">Türkçe</a> · <a href="README.ru.md">Русский</a> · <a href="README.pl.md">Polski</a> · <a href="README.de.md">Deutsch</a> · <b>Français</b> · <a href="README.es.md">Español</a> · <a href="README.pt-br.md">Português (Brasil)</a> · <a href="README.ja.md">日本語</a> · <a href="README.ko.md">한국어</a> · <a href="README.zh.md">简体中文</a>
</p>

<p align="center">
  <img src="../images/gameplay.webp" alt="keybosu!">
  <br><sub>YouTube: <a href="https://youtu.be/TPU9UsV1yOU">1</a> · <a href="https://youtu.be/KfI2sbvGv0E">2</a></sub>
</p>

## Comment jouer

- Toutes tes beatmaps osu! fonctionnent : elles sont converties automatiquement.
- **Appuie sur la touche quand le carré la remplit.** Il est le plus lumineux au moment exact ; s'il commence à s'effacer, tu es en retard.
- Tu as touché la touche **juste à côté** par erreur ? Ça compte quand même, un cran en dessous : Ok au lieu de Great, Meh au lieu de Ok.
- **Spinners :** maintiens Espace jusqu'à la fin du spinner.

## Mods

Les mods que tu connais d'osu!, plus ceux de keybosu! :

- **Original Density** – toutes les notes de la map, sur toutes les touches (par défaut, les maps sont simplifiées)
- **Exact Keys** – appuyer sur une touche voisine de la bonne ne fait rien
- **Left Hand / Right Hand** – une moitié du clavier, pour jouer d'une seule main
- **Home Row** – seulement les huit touches où reposent tes doigts

## Installation

1. Télécharge `osu.Game.Rulesets.Keybosu.dll` depuis la [dernière version](https://github.com/egehankara/keybosu/releases/latest).
2. Place-le dans le dossier `rulesets` de ton dossier de données osu!lazer (crée-le s'il n'existe pas) :
   - Windows: `%AppData%\osu\rulesets\`
   - Linux: `~/.local/share/osu/rulesets/`
   - macOS: `~/Library/Application Support/osu/rulesets/`
3. Redémarre osu!lazer. **keybosu!** est maintenant dans la liste des modes de jeu.

## Paramètres

Choisis ce qui est imprimé sur tes touches (29 dispositions), ce qui se trouve au milieu de l'écran et l'apparence des touches.

Dans l'éditeur d'apparence, clique sur une touche pour changer les couleurs de toutes les touches, de la rangée de repos ou de cette touche seulement. Tu peux partager ton skin sous forme de code.

![keybosu!](../images/key-look-editor.png)

## Bon à savoir

- Les rulesets personnalisés ne donnent jamais de PP.
- Les replays ne sont pas encore enregistrés.
- Un bug ou une idée ? [Ouvre une issue](https://github.com/egehankara/keybosu/issues/new/choose).
- Un texte du jeu sonne bizarrement ? [Signale-le](https://github.com/egehankara/keybosu/issues/new/choose) et il sera corrigé.

Détails des mods, conversion des maps et compilation : [README en anglais](../../README.md).
