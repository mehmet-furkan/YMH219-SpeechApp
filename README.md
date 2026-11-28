# YMH219-SpeechApp — Sesli Okuma ve Konuşma Tanıma

Yazılan metni bilgisayarın sesiyle okuyan (**Text-to-Speech**) ve mikrofondan konuşulanı yazıya çeviren (**Speech-to-Text**) bir Windows Forms uygulaması.
Pencerenin sol yarısı okuma, sağ yarısı dinleme bölümüdür. Alttaki durum çubuğu hangi işlemin o an aktif olduğunu renkli olarak gösterir.

> YMH 219 Nesne Tabanlı Programlama — Ek Uygulama Ödevi (Ses İşlemleri)

## Ekran Görüntüleri

**Okuma sırasında:** o an okunan kelime metin kutusunda seçili görünür ("aloud"). Okuma sürerken *Oku* butonu pasiftir, durum çubuğunda yeşil **Okuma: okunuyor…** yazar.

![Okuma sırasında](docs/okuma.png)

**Dinleme açıkken:** buton *Dinlemeyi durdur* olur, sağdaki çubuk mikrofon ses seviyesini gösterir, durum çubuğunda kırmızı **Mikrofon: dinleniyor…** yazar.

![Dinleme açıkken](docs/dinleme.png)

## Kullanılan Teknolojiler

- C# / .NET 10 (`net10.0-windows`)
- Windows Forms
- NuGet: **System.Speech**
  - `SpeechSynthesizer` → `SpeakAsync`, `Pause`, `Resume`, `SpeakAsyncCancelAll`, `SpeakProgress` olayı
  - `SpeechRecognitionEngine` + `DictationGrammar` → `SetInputToDefaultAudioDevice`, `RecognizeAsync(RecognizeMode.Multiple)`

## Kurulum ve Çalıştırma

Gereksinim: Windows, [.NET 10 SDK](https://dotnet.microsoft.com/download), konuşma tanıma için bir mikrofon.

**Visual Studio ile:** `YMH219-SpeechApp.slnx` dosyasını açın ve **F5** ile çalıştırın.

**Komut satırı ile:**

```bash
git clone https://github.com/mehmet-furkan/YMH219-SpeechApp.git
cd YMH219-SpeechApp
dotnet run
```

## Temel Özellikler

**Metni sesli okuma (sol bölüm)**
- RichTextBox'taki metni okuma: **Oku**, **Duraklat / Devam et**, **Durdur**, **Temizle**
- Okunan kelimenin metin içinde **anlık vurgulanması**
- Bilgisayarda kurulu **sesler arasından seçim** (dil ve cinsiyet bilgisiyle)
- **Okuma hızı** ayarı (−10 … +10)
- Metni **dosyadan açma** ve **.txt olarak kaydetme**

**Konuşmayı yazıya çevirme (sağ bölüm)**
- Tek butonla **dinlemeye başla / durdur**; durdurulana kadar sürekli dinler
- Tanınan cümleler metin alanına eklenir
- Her sonuç **zaman damgası ve güven oranıyla** listelenir: `[09:27:17] hello world (%87)`
- Mikrofon **ses seviyesi göstergesi** (konuşulduğu anlaşılsın diye)
- Tanınan metni **okuma alanına aktarma** (söyleneni geri okutma)
- Sonuçları **.txt olarak kaydetme**

**Klavye kısayolları:** `F5` oku, `F6` duraklat / devam et, `Esc` okumayı durdur, `F8` dinlemeyi aç / kapat.

**Durum göstergesi:** durum çubuğunda iki ayrı gösterge vardır. Okuma için boşta / okunuyor / duraklatıldı, mikrofon için kapalı / dinleniyor / hata. Hangi işlemin aktif olduğu her an görünür.

## Proje Yapısı

```
Models/
  OkumaDurumu.cs             → Bosta / Okuyor / Duraklatildi
  TanimaSonucu.cs            → record: Metin, Guven, Zaman (+ ToString ile tek satır)
Services/
  SesliOkuyucu.cs            → SpeechSynthesizer'ı sarar; Oku/Duraklat/DevamEt/Durdur, ses ve hız; olaylar
  KonusmaTanima.cs           → SpeechRecognitionEngine'i sarar; Baslat/Durdur; MetinTanindi olayı
  KonusmaServisiException.cs → mikrofon / tanıyıcı yoksa kullanıcıya gösterilecek anlaşılır hata
  MetinDosyaServisi.cs       → .txt kaydet / aç (UTF-8)
AnaForm.cs                   → arayüz olayları; servisleri çağırır, olaylarını dinler
AnaForm.Designer.cs          → form tasarımı
```

Form `System.Speech` sınıflarını doğrudan kullanmaz. Ses işi servislerdedir, form yalnızca servislerin **olaylarına** (`DurumDegisti`, `KelimeOkunuyor`, `MetinTanindi`, `DinlemeDegisti`, `SesSeviyesiDegisti`) abone olur.
Bu olaylar arka plan iş parçacığından gelebildiği için arayüz güncellemesi `BeginInvoke` ile arayüz iş parçacığına aktarılır.

## Hata Yönetimi

| Durum | Davranış |
|---|---|
| Okunacak metin boş | Okuma başlamaz, kullanıcı bilgilendirilir |
| Bilgisayarda hiç ses (TTS) kurulu değil | *Oku* butonu pasif olur, "Kurulu ses bulunamadı" yazar |
| Mikrofon yok / izin verilmemiş | `InvalidOperationException` yakalanır → `KonusmaServisiException` ile "Mikrofona erişilemedi…" mesajı, durum çubuğunda **Mikrofon: hata** |
| Konuşma tanıyıcı kurulu değil | "Bu bilgisayarda konuşma tanıyıcı kurulu değil…" mesajı |
| Duraklatılmışken durdurma | Önce devam ettirilip sonra iptal edilir (duraklatılmış sentezleyicide iptal takılı kalır) |
| İptal edilen eski okumanın geç gelen "bitti" olayı | Yok sayılır (yeni okuma yanlışlıkla "boşta" görünmez) |
| Dosya okunamıyor / yazılamıyor | `IOException` / `UnauthorizedAccessException` yakalanır, mesaj gösterilir |

## Bilinen Sınırlamalar

- Konuşma tanıma **Windows'ta kurulu dile bağlıdır**. Bu bilgisayarda yalnızca **en-US** tanıyıcı kurulu olduğu için **İngilizce konuşma** tanınır. Uygulama Türkçe (tr-TR) tanıyıcı kuruluysa önce onu seçer.
- Kurulu sesler de dile bağlıdır (bu bilgisayarda Microsoft Zira ve David, ikisi de en-US). Türkçe metin İngilizce aksanla okunur.
- Serbest dikte (`DictationGrammar`) **eğitimsiz** çalışır. Gürültülü ortamda ya da hoparlör sesi mikrofona girerse anlamsız, düşük güvenli sonuçlar çıkabilir. Bu yüzden her sonucun güven oranı gösterilir.
- `System.Speech` yalnızca **Windows**'ta çalışır.

## Öğrenci

**Mehmet Furkan Akyar** — 240541056
