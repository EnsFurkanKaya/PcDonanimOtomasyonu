using Microsoft.Extensions.Configuration;

namespace PcOtomasyon.DataAccess;

/// <summary>
/// Bağlantı dizesi ve API anahtarı gibi gizli ayarları appsettings.json dosyasından okur.
/// appsettings.json .gitignore ile GitHub'a gönderilmez; repoda sadece
/// appsettings.example.json şablonu bulunur.
/// </summary>
public static class UygulamaAyarlari
{
    private const string DosyaAdi = "appsettings.json";

    private static IConfigurationRoot? _ayarlar;

    private static IConfigurationRoot Ayarlar => _ayarlar ??= Yukle();

    public static string BaglantiDizesi
    {
        get
        {
            string? dize = Ayarlar.GetConnectionString("Varsayilan");
            if (string.IsNullOrWhiteSpace(dize))
                throw new InvalidOperationException(
                    "appsettings.json içinde 'ConnectionStrings:Varsayilan' bulunamadı.");
            return dize;
        }
    }

    public static string? GeminiApiAnahtari => Ayarlar["Gemini:ApiAnahtari"];

    public static string GeminiModel => Ayarlar["Gemini:Model"] ?? "gemini-3.5-flash-lite";

    private static IConfigurationRoot Yukle()
    {
        string? klasor = DosyaKlasorunuBul();
        if (klasor is null)
            throw new FileNotFoundException(
                "appsettings.json bulunamadı. PcOtomasyon.UI içindeki appsettings.example.json " +
                "dosyasını kopyalayıp adını appsettings.json yapın.");

        return new ConfigurationBuilder()
            .SetBasePath(klasor)
            .AddJsonFile(DosyaAdi, optional: false, reloadOnChange: false)
            .Build();
    }

    /// <summary>
    /// Dosyayı önce programın çalıştığı klasörde arar. Migration komutları çalışırken
    /// klasör farklı olabileceği için üst klasörlerdeki PcOtomasyon.UI projesine de bakar.
    /// </summary>
    private static string? DosyaKlasorunuBul()
    {
        var adaylar = new List<string> { AppContext.BaseDirectory, Directory.GetCurrentDirectory() };

        var dizin = new DirectoryInfo(Directory.GetCurrentDirectory());
        while (dizin is not null)
        {
            adaylar.Add(dizin.FullName);
            adaylar.Add(Path.Combine(dizin.FullName, "PcOtomasyon.UI"));
            dizin = dizin.Parent;
        }

        return adaylar.FirstOrDefault(k => File.Exists(Path.Combine(k, DosyaAdi)));
    }
}
