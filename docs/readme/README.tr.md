<p align="center">
  <picture>
    <source media="(prefers-color-scheme: dark)" srcset="../images/logo-white.svg">
    <img src="../images/logo-black.svg" alt="keybosu!" width="140">
  </picture>
</p>

<h1 align="center">keybosu!</h1>

<p align="center">
  <b>Bütün klavyen oyun alanı.</b><br>
  <a href="https://github.com/ppy/osu">osu!lazer</a> için bir kural seti: ekrandaki klavyenin tuşlarında kareler büyür, kare dolduğu anda o tuşa basarsın.
</p>

<p align="center">
  <a href="../../README.md">English</a> · <b>Türkçe</b> · <a href="README.ru.md">Русский</a> · <a href="README.pl.md">Polski</a> · <a href="README.de.md">Deutsch</a> · <a href="README.fr.md">Français</a> · <a href="README.es.md">Español</a> · <a href="README.pt-br.md">Português (Brasil)</a> · <a href="README.ja.md">日本語</a> · <a href="README.ko.md">한국어</a> · <a href="README.zh.md">简体中文</a>
</p>

<p align="center">
  <img src="../images/gameplay.webp" alt="keybosu!">
  <br><sub>YouTube: <a href="https://youtu.be/TPU9UsV1yOU">1</a> · <a href="https://youtu.be/KfI2sbvGv0E">2</a></sub>
</p>

## Nasıl oynanır

- Elindeki bütün osu! beatmap'leri çalışır, otomatik olarak dönüştürülür.
- **Kare tuşu doldurunca o tuşa bas.** Tam zamanında en parlak halindedir; solmaya başladıysa geç kaldın.
- Yanlışlıkla **hemen yandaki tuşa** mı bastın? Yine sayılır, ama bir kademe düşük: Great yerine Ok, Ok yerine Meh.
- **Spinner'lar:** spinner bitene kadar Boşluk tuşunu basılı tut.

## Modlar

osu!'dan bildiğin modlar ve keybosu!'ya özel olanlar:

- **Original Density** – haritanın bütün notaları, bütün tuşlarda (normalde haritalar kolaylaştırılır)
- **Exact Keys** – doğru tuşun yanındakine basmak hiçbir şey yapmaz
- **Left Hand / Right Hand** – klavyenin bir yarısı, tek elle oynamak için
- **Home Row** – sadece parmaklarının durduğu sekiz tuş

## Kurulum

1. [Son sürümden](https://github.com/egehankara/keybosu/releases/latest) `osu.Game.Rulesets.Keybosu.dll` dosyasını indir.
2. osu!lazer veri klasöründeki `rulesets` klasörüne koy (yoksa oluştur):
   - Windows: `%AppData%\osu\rulesets\`
   - Linux: `~/.local/share/osu/rulesets/`
   - macOS: `~/Library/Application Support/osu/rulesets/`
3. osu!lazer'ı yeniden başlat. **keybosu!** artık oyun modları listesinde.

## Ayarlar

Tuşlarında ne yazdığını (29 klavye düzeni), ekranın ortasında neyin duracağını ve tuşların görünümünü seç.

Tuş görünümü editöründe bir tuşa tıkla; bütün tuşların, temel sıranın ya da sadece o tuşun renklerini değiştir. Skinini kod olarak paylaşabilirsin.

![keybosu!](../images/key-look-editor.png)

## Bilmende fayda var

- Özel kural setleri PP vermez.
- Tekrarlar henüz kaydedilmiyor.
- Bir hata mı buldun ya da bir fikrin mi var? [Issue aç](https://github.com/egehankara/keybosu/issues/new/choose).
- Oyundaki bir yazı tuhaf mı geldi? [Haber ver](https://github.com/egehankara/keybosu/issues/new/choose), düzeltelim.

Mod ayrıntıları, haritaların nasıl dönüştürüldüğü ve derleme: [İngilizce README](../../README.md).
