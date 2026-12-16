using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using PcOtomasyon.DataAccess;

namespace PcOtomasyon.Business;

/// <summary>
/// Google Gemini API'sine HttpClient ile istek gönderir.
/// API anahtarı ve model adı appsettings.json dosyasından okunur.
/// </summary>
public class GeminiServisi : IYapayZekaServisi
{
    private const string TemelAdres = "https://generativelanguage.googleapis.com/v1beta/models/";

    // HttpClient her istekte yeniden oluşturulmaz; tek nesne paylaşılır.
    private static readonly HttpClient Http = new() { Timeout = TimeSpan.FromSeconds(90) };

    private readonly string _apiAnahtari;
    private readonly string _model;

    public GeminiServisi() : this(UygulamaAyarlari.GeminiApiAnahtari, UygulamaAyarlari.GeminiModel)
    {
    }

    public GeminiServisi(string? apiAnahtari, string model)
    {
        if (string.IsNullOrWhiteSpace(apiAnahtari) || apiAnahtari.StartsWith("BURAYA"))
            throw new IsKuraliException(
                "Gemini API anahtarı ayarlanmamış. appsettings.json dosyasındaki Gemini:ApiAnahtari alanını doldurun.");
        _apiAnahtari = apiAnahtari.Trim();
        _model = model.Trim();
    }

    public async Task<string> YanitAlAsync(string sistemTalimati, string mesaj, CancellationToken iptal = default)
    {
        var govde = new
        {
            systemInstruction = new { parts = new[] { new { text = sistemTalimati } } },
            contents = new[] { new { role = "user", parts = new[] { new { text = mesaj } } } },
            generationConfig = new { temperature = 0.7 }
        };

        using var istek = new HttpRequestMessage(HttpMethod.Post, $"{TemelAdres}{_model}:generateContent")
        {
            Content = JsonContent.Create(govde)
        };
        istek.Headers.Add("x-goog-api-key", _apiAnahtari);

        HttpResponseMessage yanit;
        try
        {
            yanit = await Http.SendAsync(istek, iptal);
        }
        catch (TaskCanceledException) when (!iptal.IsCancellationRequested)
        {
            throw new IsKuraliException("Yapay zeka servisi zamanında yanıt vermedi. Lütfen tekrar deneyin.");
        }
        catch (HttpRequestException ex)
        {
            throw new IsKuraliException(
                "Yapay zeka servisine bağlanılamadı. İnternet bağlantınızı kontrol edin. (" + ex.Message + ")");
        }

        using (yanit)
        {
            string json = await yanit.Content.ReadAsStringAsync(iptal);
            if (!yanit.IsSuccessStatusCode)
                throw new IsKuraliException(
                    $"Yapay zeka servisi hata döndürdü ({(int)yanit.StatusCode}): {HataMesajiniAyikla(json)}");
            return MetniAyikla(json);
        }
    }

    /// <summary>Yanıttaki candidates[0].content.parts[].text alanlarını birleştirir.</summary>
    private static string MetniAyikla(string json)
    {
        using var belge = JsonDocument.Parse(json);
        var kok = belge.RootElement;

        if (kok.TryGetProperty("candidates", out var adaylar) && adaylar.GetArrayLength() > 0 &&
            adaylar[0].TryGetProperty("content", out var icerik) &&
            icerik.TryGetProperty("parts", out var parcalar))
        {
            var metin = new StringBuilder();
            foreach (var parca in parcalar.EnumerateArray())
            {
                if (parca.TryGetProperty("text", out var t))
                    metin.Append(t.GetString());
            }
            if (metin.Length > 0)
                return metin.ToString().Trim();
        }

        if (kok.TryGetProperty("promptFeedback", out var geriBildirim) &&
            geriBildirim.TryGetProperty("blockReason", out var neden))
            throw new IsKuraliException($"Yapay zeka bu isteği yanıtlamadı (sebep: {neden.GetString()}).");

        throw new IsKuraliException("Yapay zeka boş bir yanıt döndürdü. Lütfen tekrar deneyin.");
    }

    private static string HataMesajiniAyikla(string json)
    {
        try
        {
            using var belge = JsonDocument.Parse(json);
            if (belge.RootElement.TryGetProperty("error", out var hata) &&
                hata.TryGetProperty("message", out var mesaj))
                return mesaj.GetString() ?? json;
        }
        catch (JsonException)
        {
            // Yanıt JSON değilse olduğu gibi gösterilir
        }
        return json.Length > 300 ? json[..300] : json;
    }
}
