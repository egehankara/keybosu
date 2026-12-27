<p align="center">
  <picture>
    <source media="(prefers-color-scheme: dark)" srcset="../images/logo-white.svg">
    <img src="../images/logo-black.svg" alt="keybosu!" width="140">
  </picture>
</p>

<h1 align="center">keybosu!</h1>

<p align="center">
  <b>키보드 전체가 플레이 필드입니다.</b><br>
  <a href="https://github.com/ppy/osu">osu!lazer</a>용 룰셋입니다. 화면 속 키보드의 키 안에서 사각형이 커지고, 사각형이 가득 차는 순간 그 키를 누릅니다.
</p>

<p align="center">
  <a href="../../README.md">English</a> · <a href="README.tr.md">Türkçe</a> · <a href="README.ru.md">Русский</a> · <a href="README.pl.md">Polski</a> · <a href="README.de.md">Deutsch</a> · <a href="README.fr.md">Français</a> · <a href="README.es.md">Español</a> · <a href="README.pt-br.md">Português (Brasil)</a> · <a href="README.ja.md">日本語</a> · <b>한국어</b> · <a href="README.zh.md">简体中文</a>
</p>

<p align="center">
  <img src="../images/gameplay.webp" alt="keybosu!">
  <br><sub>YouTube: <a href="https://youtu.be/TPU9UsV1yOU">1</a> · <a href="https://youtu.be/KfI2sbvGv0E">2</a></sub>
</p>

## 플레이 방법

- 이미 가지고 있는 모든 osu! 비트맵을 플레이할 수 있습니다. 자동으로 변환됩니다.
- **사각형이 키를 가득 채우면 그 키를 누르세요.** 정확한 순간에 가장 밝고, 흐려지기 시작하면 늦은 것입니다.
- 실수로 **바로 옆 키**를 눌렀나요? 한 단계 낮게 인정됩니다. Great 대신 Ok, Ok 대신 Meh입니다.
- **스피너:** 스피너가 끝날 때까지 스페이스 바를 누르고 있으세요.

## 모드

osu!에서 익숙한 모드와 keybosu!만의 모드:

- **Original Density** – 맵의 모든 노트를 모든 키에서 (기본적으로는 맵이 쉽게 조정됩니다)
- **Exact Keys** – 맞는 키의 옆 키를 눌러도 아무 일도 일어나지 않습니다
- **Left Hand / Right Hand** – 키보드의 절반만, 한 손 플레이용
- **Home Row** – 손가락을 올려 두는 여덟 개의 키만

## 설치

1. [최신 릴리스](https://github.com/egehankara/keybosu/releases/latest)에서 `osu.Game.Rulesets.Keybosu.dll` 파일을 내려받습니다.
2. osu!lazer 데이터 폴더 안의 `rulesets` 폴더에 넣습니다(없으면 만드세요):
   - Windows: `%AppData%\osu\rulesets\`
   - Linux: `~/.local/share/osu/rulesets/`
   - macOS: `~/Library/Application Support/osu/rulesets/`
3. osu!lazer를 다시 시작합니다. 이제 게임 모드 목록에 **keybosu!**가 있습니다.

## 설정

키에 인쇄된 글자(29가지 배열), 화면 가운데에 놓을 부분, 키의 모양을 고를 수 있습니다.

모양 편집기에서 키를 클릭하면 모든 키, 기본 자리 또는 그 키만의 색을 바꿀 수 있습니다. 스킨은 코드로 공유할 수 있습니다.

![keybosu!](../images/key-look-editor.png)

## 알아 두면 좋은 점

- 커스텀 룰셋은 PP를 주지 않습니다.
- 리플레이는 아직 저장되지 않습니다.
- 버그를 찾았거나 아이디어가 있나요? [이슈를 열어 주세요](https://github.com/egehankara/keybosu/issues/new/choose).
- 게임 속 문장이 어색한가요? [알려 주시면](https://github.com/egehankara/keybosu/issues/new/choose) 고치겠습니다.

모드 설명, 맵 변환 방식, 빌드 방법: [영어 README](../../README.md)
