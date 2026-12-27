<p align="center">
  <picture>
    <source media="(prefers-color-scheme: dark)" srcset="../images/logo-white.svg">
    <img src="../images/logo-black.svg" alt="keybosu!" width="140">
  </picture>
</p>

<h1 align="center">keybosu!</h1>

<p align="center">
  <b>整个键盘就是你的游戏区域。</b><br>
  <a href="https://github.com/ppy/osu">osu!lazer</a> 的自定义模式：方块在屏幕键盘的按键里逐渐变大，方块填满的那一刻按下对应的键。
</p>

<p align="center">
  <a href="../../README.md">English</a> · <a href="README.tr.md">Türkçe</a> · <a href="README.ru.md">Русский</a> · <a href="README.pl.md">Polski</a> · <a href="README.de.md">Deutsch</a> · <a href="README.fr.md">Français</a> · <a href="README.es.md">Español</a> · <a href="README.pt-br.md">Português (Brasil)</a> · <a href="README.ja.md">日本語</a> · <a href="README.ko.md">한국어</a> · <b>简体中文</b>
</p>

<p align="center">
  <img src="../images/gameplay.webp" alt="keybosu!">
  <br><sub>YouTube: <a href="https://youtu.be/TPU9UsV1yOU">1</a> · <a href="https://youtu.be/KfI2sbvGv0E">2</a></sub>
</p>

## 玩法

- 你已有的所有 osu! 谱面都能玩，会自动转换。
- **方块填满按键时按下它。** 时机正好时方块最亮；如果开始变淡，就说明晚了。
- 不小心按到了**紧挨着的键**？仍然算数，只是低一档：Great 变成 Ok，Ok 变成 Meh。
- **转盘：** 按住空格键，直到转盘结束。

## Mod

你熟悉的 osu! Mod，以及 keybosu! 自己的 Mod：

- **Original Density** – 谱面的全部音符，使用全部按键（默认会降低谱面难度）
- **Exact Keys** – 按到正确按键旁边的键没有任何效果
- **Left Hand / Right Hand** – 只用半边键盘，适合单手游玩
- **Home Row** – 只用手指停放的八个基准键

## 安装

1. 从[最新版本](https://github.com/egehankara/keybosu/releases/latest)下载 `osu.Game.Rulesets.Keybosu.dll`。
2. 把它放进 osu!lazer 数据文件夹里的 `rulesets` 文件夹（没有就新建一个）：
   - Windows: `%AppData%\osu\rulesets\`
   - Linux: `~/.local/share/osu/rulesets/`
   - macOS: `~/Library/Application Support/osu/rulesets/`
3. 重启 osu!lazer。**keybosu!** 就会出现在游戏模式列表中。

## 设置

选择你的键帽上印的是什么（29 种布局）、屏幕中央显示哪个部分，以及按键的外观。

在外观编辑器里点击一个键，就能更改所有按键、基准键或仅这个键的颜色。你可以用一段代码分享自己的皮肤。

![keybosu!](../images/key-look-editor.png)

## 须知

- 自定义模式不会获得 PP。
- 目前还不会录制回放。
- 发现问题或有想法？[提交 issue](https://github.com/egehankara/keybosu/issues/new/choose)。
- 游戏里有哪句话读起来很奇怪？[告诉我们](https://github.com/egehankara/keybosu/issues/new/choose)，我们会修正。

Mod 详情、谱面转换方式和编译方法：[英文 README](../../README.md)。
