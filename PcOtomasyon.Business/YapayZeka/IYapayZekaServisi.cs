namespace PcOtomasyon.Business;

/// <summary>
/// Yapay zeka servis sağlayıcısı için arayüz.
/// Şu an GeminiServisi kullanılıyor; ileride başka bir servise (Claude, OpenAI, Ollama)
/// geçmek için sadece bu arayüzü uygulayan yeni bir sınıf yazmak yeterli.
/// </summary>
public interface IYapayZekaServisi
{
    Task<string> YanitAlAsync(string sistemTalimati, string mesaj, CancellationToken iptal = default);
}
