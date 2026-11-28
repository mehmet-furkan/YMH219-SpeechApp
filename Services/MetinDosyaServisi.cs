using System.Text;
using SpeechApp.Models;

namespace SpeechApp.Services;

/// <summary>Okunacak metni ve tanıma sonuçlarını .txt dosyasına yazar / dosyadan okur (UTF-8).</summary>
public static class MetinDosyaServisi
{
    public const string Filtre = "Metin dosyası (*.txt)|*.txt|Tüm dosyalar (*.*)|*.*";

    public static void MetniKaydet(string yol, string metin) =>
        File.WriteAllText(yol, metin, Encoding.UTF8);

    public static string MetniOku(string yol) =>
        File.ReadAllText(yol, Encoding.UTF8);

    /// <summary>Tanıma sonuçlarını her satıra bir sonuç olacak şekilde, başlıkla birlikte yazar.</summary>
    public static void SonuclariKaydet(string yol, IEnumerable<TanimaSonucu> sonuclar)
    {
        using var yazici = new StreamWriter(yol, false, Encoding.UTF8);
        yazici.WriteLine($"Konuşma tanıma sonuçları — {DateTime.Now:dd.MM.yyyy HH:mm}");
        yazici.WriteLine(new string('-', 50));
        foreach (var sonuc in sonuclar)
            yazici.WriteLine(sonuc);
    }
}
