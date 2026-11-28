namespace SpeechApp.Services;

/// <summary>
/// Mikrofon veya konuşma tanıyıcıya erişilemediğinde fırlatılır.
/// Mesajı doğrudan kullanıcıya gösterilecek şekilde Türkçe ve anlaşılır yazılır.
/// </summary>
public class KonusmaServisiException : Exception
{
    public KonusmaServisiException(string mesaj, Exception? icHata = null) : base(mesaj, icHata) { }
}
