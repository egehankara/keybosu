<p align="center">
  <picture>
    <source media="(prefers-color-scheme: dark)" srcset="../images/logo-white.svg">
    <img src="../images/logo-black.svg" alt="keybosu!" width="140">
  </picture>
</p>

<h1 align="center">keybosu!</h1>

<p align="center">
  <b>Вся ваша клавиатура — игровое поле.</b><br>
  Рулсет для <a href="https://github.com/ppy/osu">osu!lazer</a>: в клавишах экранной клавиатуры растут квадраты, и вы нажимаете каждую клавишу в тот момент, когда её квадрат заполнился.
</p>

<p align="center">
  <a href="../../README.md">English</a> · <a href="README.tr.md">Türkçe</a> · <b>Русский</b> · <a href="README.pl.md">Polski</a> · <a href="README.de.md">Deutsch</a> · <a href="README.fr.md">Français</a> · <a href="README.es.md">Español</a> · <a href="README.pt-br.md">Português (Brasil)</a> · <a href="README.ja.md">日本語</a> · <a href="README.ko.md">한국어</a> · <a href="README.zh.md">简体中文</a>
</p>

<p align="center">
  <img src="../images/gameplay.webp" alt="keybosu!">
  <br><sub>YouTube: <a href="https://youtu.be/TPU9UsV1yOU">1</a> · <a href="https://youtu.be/KfI2sbvGv0E">2</a></sub>
</p>

## Как играть

- Работают все карты osu!, которые у вас уже есть: они преобразуются автоматически.
- **Нажмите клавишу, когда квадрат её заполнит.** Ярче всего он точно в нужный момент; если начал бледнеть, вы опоздали.
- Случайно попали по **соседней клавише**? Нажатие всё равно засчитается, но на ступень ниже: Ok вместо Great, Meh вместо Ok.
- **Спиннеры:** удерживайте пробел, пока спиннер не закончится.

## Моды

Знакомые по osu! моды и собственные моды keybosu!:

- **Original Density** – все ноты карты на всех клавишах (обычно карты упрощаются)
- **Exact Keys** – нажатие клавиши рядом с нужной ничего не даёт
- **Left Hand / Right Hand** – одна половина клавиатуры, для игры одной рукой
- **Home Row** – только восемь клавиш, на которых лежат пальцы

## Установка

1. Скачайте `osu.Game.Rulesets.Keybosu.dll` из [последнего релиза](https://github.com/egehankara/keybosu/releases/latest).
2. Положите файл в папку `rulesets` в папке данных osu!lazer (создайте её, если её нет):
   - Windows: `%AppData%\osu\rulesets\`
   - Linux: `~/.local/share/osu/rulesets/`
   - macOS: `~/Library/Application Support/osu/rulesets/`
3. Перезапустите osu!lazer. **keybosu!** появится в списке режимов игры.

## Настройки

Выберите, что напечатано на ваших клавишах (29 раскладок), что будет в центре экрана и как выглядят клавиши.

В редакторе внешнего вида щёлкните клавишу, чтобы изменить цвета всех клавиш, основного ряда или только её. Своим скином можно поделиться в виде кода.

![keybosu!](../images/key-look-editor.png)

## Полезно знать

- Пользовательские рулсеты никогда не дают PP.
- Реплеи пока не записываются.
- Нашли ошибку или есть идея? [Создайте issue](https://github.com/egehankara/keybosu/issues/new/choose).
- Какой-то текст в игре звучит странно? [Сообщите об этом](https://github.com/egehankara/keybosu/issues/new/choose), и его исправят.

Подробности о модах, преобразовании карт и сборке: [README на английском](../../README.md).
