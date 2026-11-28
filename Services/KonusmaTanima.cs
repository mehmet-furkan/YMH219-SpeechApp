using System.Globalization;
using System.Speech.Recognition;
using SpeechApp.Models;

namespace SpeechApp.Services;

/// <summary>
/// Mikrofondan konuşmayı metne çeviren (Speech-to-Text) servis.
/// Windows'ta kurulu konuşma tanıyıcıyı (SpeechRecognitionEngine) serbest dikte dilbilgisiyle kullanır.
/// Tanınan her cümle <see cref="MetinTanindi"/> olayıyla bildirilir.
/// </summary>
public sealed class KonusmaTanima : IDisposable
{
    private SpeechRecognitionEngine? _motor;

    public event EventHandler<TanimaSonucu>? MetinTanindi;

    /// <summary>Dinleme başladığında true, durduğunda false ile tetiklenir.</summary>
    public event EventHandler<bool>? DinlemeDegisti;

    /// <summary>Mikrofon ses seviyesi 0-100 (konuşulduğunu göstermek için).</summary>
    public event EventHandler<int>? SesSeviyesiDegisti;

    public bool Dinliyor { get; private set; }

    /// <summary>Tanımanın yaptığı dil, ör. "en-US". Dinleme hiç başlamadıysa kurulu ilk tanıyıcının dili.</summary>
    public string Dil => (_motor?.RecognizerInfo.Culture ?? TaniyiciSec()?.Culture)?.Name ?? "yok";

    /// <summary>Bilgisayarda kurulu tanıyıcıların dilleri.</summary>
    public static IReadOnlyList<string> KuruluDiller() =>
        SpeechRecognitionEngine.InstalledRecognizers().Select(r => r.Culture.Name).ToList();

    /// <summary>
    /// Mikrofonu dinlemeye başlar.
    /// Tanıyıcı ya da mikrofon yoksa <see cref="KonusmaServisiException"/> fırlatır.
    /// </summary>
    public void Baslat()
    {
        if (Dinliyor) return;

        try
        {
            _motor ??= MotoruOlustur();
            _motor.SetInputToDefaultAudioDevice(); // mikrofon yoksa InvalidOperationException
            _motor.RecognizeAsync(RecognizeMode.Multiple); // durdurulana kadar sürekli dinle
        }
        catch (InvalidOperationException ex)
        {
            throw new KonusmaServisiException(
                "Mikrofona erişilemedi. Bir mikrofonun bağlı ve Windows ayarlarında " +
                "(Gizlilik > Mikrofon) masaüstü uygulamalarına izin verilmiş olduğundan emin olun.", ex);
        }

        Dinliyor = true;
        DinlemeDegisti?.Invoke(this, true);
    }

    /// <summary>Dinlemeyi durdurur. O an söylenmekte olan cümle yarıda kesilir.</summary>
    public void Durdur()
    {
        if (!Dinliyor || _motor is null) return;
        _motor.RecognizeAsyncCancel();
        // Dinliyor=false ve olay, motorun RecognizeCompleted olayında ayarlanır.
    }

    private SpeechRecognitionEngine MotoruOlustur()
    {
        var bilgi = TaniyiciSec() ?? throw new KonusmaServisiException(
            "Bu bilgisayarda konuşma tanıyıcı kurulu değil. " +
            "Windows Ayarlar > Zaman ve dil > Konuşma bölümünden bir konuşma dili ekleyin.");

        var motor = new SpeechRecognitionEngine(bilgi);
        motor.LoadGrammar(new DictationGrammar()); // serbest konuşma (belirli kelime listesi yok)

        motor.SpeechRecognized += (_, e) =>
            MetinTanindi?.Invoke(this, new TanimaSonucu(e.Result.Text, e.Result.Confidence, DateTime.Now));

        motor.AudioLevelUpdated += (_, e) => SesSeviyesiDegisti?.Invoke(this, e.AudioLevel);

        motor.RecognizeCompleted += (_, _) =>
        {
            Dinliyor = false;
            DinlemeDegisti?.Invoke(this, false);
        };

        return motor;
    }

    /// <summary>Önce Türkçe tanıyıcıyı, yoksa kurulu ilk tanıyıcıyı seçer.</summary>
    private static RecognizerInfo? TaniyiciSec()
    {
        var hepsi = SpeechRecognitionEngine.InstalledRecognizers();
        return hepsi.FirstOrDefault(r => r.Culture.Equals(new CultureInfo("tr-TR")))
            ?? hepsi.FirstOrDefault();
    }

    public void Dispose()
    {
        if (Dinliyor) _motor?.RecognizeAsyncCancel();
        _motor?.Dispose();
    }
}
