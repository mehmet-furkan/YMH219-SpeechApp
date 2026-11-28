namespace SpeechApp.Models;

/// <summary>
/// Mikrofondan tanınan tek bir cümle: metin, tanıyıcının güven oranı ve zaman damgası.
/// Değişmez (immutable) bir kayıttır.
/// </summary>
public sealed record TanimaSonucu(string Metin, float Guven, DateTime Zaman)
{
    /// <summary>Liste ve dosya için tek satır: "[14:05:12] hello world (%87)".</summary>
    public override string ToString() => $"[{Zaman:HH:mm:ss}] {Metin} (%{Guven * 100:0})";
}
