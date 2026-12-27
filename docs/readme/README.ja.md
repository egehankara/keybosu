<p align="center">
  <picture>
    <source media="(prefers-color-scheme: dark)" srcset="../images/logo-white.svg">
    <img src="../images/logo-black.svg" alt="keybosu!" width="140">
  </picture>
</p>

<h1 align="center">keybosu!</h1>

<p align="center">
  <b>キーボード全体がプレイフィールド。</b><br>
  <a href="https://github.com/ppy/osu">osu!lazer</a> 用のルールセットです。画面上のキーボードのキーの中で四角が大きくなり、四角がいっぱいになった瞬間にそのキーを押します。
</p>

<p align="center">
  <a href="../../README.md">English</a> · <a href="README.tr.md">Türkçe</a> · <a href="README.ru.md">Русский</a> · <a href="README.pl.md">Polski</a> · <a href="README.de.md">Deutsch</a> · <a href="README.fr.md">Français</a> · <a href="README.es.md">Español</a> · <a href="README.pt-br.md">Português (Brasil)</a> · <b>日本語</b> · <a href="README.ko.md">한국어</a> · <a href="README.zh.md">简体中文</a>
</p>

<p align="center">
  <img src="../images/gameplay.webp" alt="keybosu!">
  <br><sub>YouTube: <a href="https://youtu.be/TPU9UsV1yOU">1</a> · <a href="https://youtu.be/KfI2sbvGv0E">2</a></sub>
</p>

## 遊び方

- 手持ちの osu! ビートマップはすべてそのまま遊べます。自動で変換されます。
- **四角がキーを埋めたら、そのキーを押します。** ちょうどのタイミングで一番明るくなり、薄くなり始めたら遅れています。
- うっかり**すぐ隣のキー**を押しても大丈夫。1 段階低い判定でカウントされます（Great は Ok に、Ok は Meh に）。
- **スピナー：** 終わるまでスペースキーを押し続けます。

## Mod

osu! でおなじみの Mod と、keybosu! 独自の Mod：

- **Original Density** – マップのすべてのノーツをすべてのキーで（通常は簡単に調整されます）
- **Exact Keys** – 正しいキーの隣を押しても何も起こりません
- **Left Hand / Right Hand** – キーボードの片側だけ。片手プレイ用
- **Home Row** – 指を置く 8 つのキーだけ

## インストール

1. [最新リリース](https://github.com/egehankara/keybosu/releases/latest)から `osu.Game.Rulesets.Keybosu.dll` をダウンロードします。
2. osu!lazer のデータフォルダ内の `rulesets` フォルダに入れます（なければ作成してください）：
   - Windows: `%AppData%\osu\rulesets\`
   - Linux: `~/.local/share/osu/rulesets/`
   - macOS: `~/Library/Application Support/osu/rulesets/`
3. osu!lazer を再起動します。ゲームモードの一覧に **keybosu!** が表示されます。

## 設定

キーに印字されている文字（29 種類の配列）、画面の中央に置く部分、キーの見た目を選べます。

外観エディターでキーをクリックすると、すべてのキー、ホームポジション、またはそのキーだけの色を変えられます。スキンはコードとして共有できます。

![keybosu!](../images/key-look-editor.png)

## 知っておくとよいこと

- カスタムルールセットでは PP は獲得できません。
- リプレイはまだ記録されません。
- バグやアイデアがありますか？ [Issue を作成](https://github.com/egehankara/keybosu/issues/new/choose)してください。
- ゲーム内の文章に不自然なところがあれば、[お知らせください](https://github.com/egehankara/keybosu/issues/new/choose)。修正します。

Mod の詳細、マップの変換方法、ビルド方法：[英語の README](../../README.md)
