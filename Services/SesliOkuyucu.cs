using System.Speech.Synthesis;
using SpeechApp.Models;

namespace SpeechApp.Services;

/// <summary>
/// Metni hoparlörden okuyan (Text-to-Speech) servis.
/// System.Speech'in SpeechSynthesizer sınıfını sarar; form bu sınıfı bilmez,
/// sadece Oku / Duraklat / DevamEt / Durdur çağırır ve olayları dinler.
/// </summary>
public sealed class SesliOkuyucu : IDisposable
{
    private readonly SpeechSynthesizer _sentezleyici = new();
    private Prompt? _aktifOkuma; // iptal edilen eski okumanın "bitti" olayını ayırt etmek için

    /// <summary>Durum değiştiğinde (Boşta / Okuyor / Duraklatıldı) tetiklenir.</summary>
    public event EventHandler<OkumaDurumu>? DurumDegisti;

    /// <summary>Okunan kelimenin metin içindeki konumu (vurgulama için): (başlangıç, uzunluk).</summary>
    public event EventHandler<(int Baslangic, int Uzunluk)>? KelimeOkunuyor;

    public OkumaDurumu Durum { get; private set; } = OkumaDurumu.Bosta;

    public SesliOkuyucu()
    {
        _sentezleyici.SetOutputToDefaultAudioDevice();
        _sentezleyici.SpeakProgress += (_, e) => KelimeOkunuyor?.Invoke(this, (e.CharacterPosition, e.CharacterCount));
        _sentezleyici.SpeakCompleted += (_, e) =>
        {
            if (e.Prompt != _aktifOkuma) return; // iptal edilmiş eski bir okumanın bildirimi
            _aktifOkuma = null;
            DurumuAyarla(OkumaDurumu.Bosta);
        };
    }

    /// <summary>Bilgisayarda kurulu ve etkin olan seslerin adları (ör. "Microsoft Zira Desktop").</summary>
    public IReadOnlyList<string> Sesler() =>
        _sentezleyici.GetInstalledVoices()
            .Where(s => s.Enabled)
            .Select(s => s.VoiceInfo.Name ?? "")
            .ToList();

    /// <summary>Sesin dili ve cinsiyeti gibi kısa bilgi: "en-US, Female".</summary>
    public string SesBilgisi(string sesAdi)
    {
        var ses = _sentezleyici.GetInstalledVoices().FirstOrDefault(s => s.VoiceInfo.Name == sesAdi);
        return ses is null ? "" : $"{ses.VoiceInfo.Culture?.Name}, {ses.VoiceInfo.Gender}";
    }

    public void SesSec(string sesAdi) => _sentezleyici.SelectVoice(sesAdi);

    /// <summary>Okuma hızı: -10 (en yavaş) ile 10 (en hızlı) arası, 0 normal.</summary>
    public int Hiz
    {
        get => _sentezleyici.Rate;
        set => _sentezleyici.Rate = Math.Clamp(value, -10, 10);
    }

    /// <summary>Ses yüksekliği: 0-100.</summary>
    public int SesSeviyesi
    {
        get => _sentezleyici.Volume;
        set => _sentezleyici.Volume = Math.Clamp(value, 0, 100);
    }

    /// <summary>Metni arka planda okumaya başlar; arayüz donmaz. Önceki okuma varsa iptal edilir.</summary>
    public void Oku(string metin)
    {
        if (string.IsNullOrWhiteSpace(metin))
            throw new ArgumentException("Okunacak metin boş olamaz.", nameof(metin));

        Durdur();
        DurumuAyarla(OkumaDurumu.Okuyor);
        _aktifOkuma = _sentezleyici.SpeakAsync(metin);
    }

    public void Duraklat()
    {
        if (Durum != OkumaDurumu.Okuyor) return;
        _sentezleyici.Pause();
        DurumuAyarla(OkumaDurumu.Duraklatildi);
    }

    public void DevamEt()
    {
        if (Durum != OkumaDurumu.Duraklatildi) return;
        _sentezleyici.Resume();
        DurumuAyarla(OkumaDurumu.Okuyor);
    }

    /// <summary>Okumayı tamamen durdurur.</summary>
    public void Durdur()
    {
        if (Durum == OkumaDurumu.Bosta) return;

        // Duraklatılmış sentezleyicide iptal, devam ettirilene kadar tamamlanmaz;
        // bu yüzden önce Resume, sonra iptal.
        if (Durum == OkumaDurumu.Duraklatildi)
            _sentezleyici.Resume();

        _aktifOkuma = null;
        _sentezleyici.SpeakAsyncCancelAll();
        DurumuAyarla(OkumaDurumu.Bosta);
    }

    private void DurumuAyarla(OkumaDurumu yeni)
    {
        if (Durum == yeni) return;
        Durum = yeni;
        DurumDegisti?.Invoke(this, yeni);
    }

    public void Dispose() => _sentezleyici.Dispose();
}
