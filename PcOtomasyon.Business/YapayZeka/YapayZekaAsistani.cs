using PcOtomasyon.DataAccess;
using PcOtomasyon.Entities;

namespace PcOtomasyon.Business;

/// <summary>
/// Uygulamanın yapay zeka özellikleri. Hangi servisin (Gemini vb.) kullanıldığını bilmez,
/// sadece IYapayZekaServisi arayüzüyle konuşur.
/// </summary>
public class YapayZekaAsistani
{
    private const string SistemTalimati =
        "Sen bir bilgisayar donanım mağazasında çalışan uzman bir satış danışmanısın. " +
        "Türkçe, kısa, net ve samimi cevap ver. Markdown başlık kullanma, gerekirse kısa maddeler kullan. " +
        "Bilmediğin teknik değerleri uydurma.";

    private readonly IYapayZekaServisi _servis;

    public YapayZekaAsistani() : this(new GeminiServisi())
    {
    }

    public YapayZekaAsistani(IYapayZekaServisi servis)
    {
        _servis = servis;
    }

    /// <summary>Sistem analizi ekranı: seçilen sistemi yorumlar.</summary>
    public Task<string> SistemYorumlaAsync(AnalizSonucu s, CancellationToken iptal = default)
    {
        ArgumentNullException.ThrowIfNull(s);

        string mesaj = $"""
            Aşağıdaki bilgisayar sistemini değerlendir:
            - İşlemci: {s.Islemci} ({s.Islemci.TeknikOzet()}), puan {s.IslemciPuani}/100
            - Ekran kartı: {s.EkranKarti} ({s.EkranKarti.TeknikOzet()}), puan {s.EkranKartiPuani}/100
            - RAM: {s.Ram} ({s.Ram.TeknikOzet()}), puan {s.RamPuani}/100
            Programın hesapladığı toplam puan: {s.ToplamPuan}/100 ({s.Seviye})
            Programın darboğaz analizi: {s.DarbogazNotu}
            Bu üç parçanın toplam fiyatı: {s.ToplamFiyat:N0} TL

            En fazla 6 kısa maddede şunları yaz: sistem hangi kullanım için uygun (oyun, ofis, yayın, render),
            1080p ve 1440p oyunlarda genel olarak ne beklenir, darboğaz hakkındaki yorumun ve varsa bir iyileştirme önerisi.
            """;

        return _servis.YanitAlAsync(SistemTalimati, mesaj, iptal);
    }

    /// <summary>PC toplama asistanı: bütçe ve amaca göre stoktaki ürünlerden sistem önerir.</summary>
    public async Task<string> PcToplamaOnerisiAsync(decimal butce, string kullanimAmaci, CancellationToken iptal = default)
    {
        if (butce <= 0)
            throw new DogrulamaException("Bütçe sıfırdan büyük olmalıdır.");
        if (string.IsNullOrWhiteSpace(kullanimAmaci))
            throw new DogrulamaException("Lütfen kullanım amacını yazın (oyun, ofis, yazılım...).");

        List<Urun> stoktakiler;
        using (var db = new PcOtomasyonContext())
        {
            stoktakiler = new UrunRepository(db).GetirHepsi().Where(u => u.StokMiktari > 0).ToList();
        }
        if (stoktakiler.Count == 0)
            throw new IsKuraliException("Stokta ürün yok, öneri yapılamıyor.");

        string urunListesi = string.Join(Environment.NewLine, stoktakiler.Select(u =>
            $"- [{u.Kategori?.Ad}] {u} | {u.TeknikOzet()} | {u.Fiyat:N0} TL"));

        string mesaj = $"""
            Müşterinin bütçesi: {butce:N0} TL
            Kullanım amacı: {kullanimAmaci.Trim()}

            Mağazanın stoktaki ürünleri:
            {urunListesi}

            Sadece bu listedeki ürünleri kullanarak bütçeyi aşmayan, birbiriyle uyumlu bir sistem öner.
            Uyumluluk kuralları: işlemcinin soketi anakartın soketiyle aynı olmalı (ör. AM5 işlemci + AM5 anakart),
            RAM tipi anakartın desteklediği tiple aynı olmalı (DDR4 / DDR5), güç kaynağı ekran kartına yetmeli.
            Mümkünse işlemci, anakart, RAM, ekran kartı, depolama, güç kaynağı ve kasa öner; amaca gerek yoksa ekran kartını atlayabilirsin.
            Her parçayı listedeki adıyla ve fiyatıyla ayrı satırda yaz, en sonda toplam fiyatı ver
            ve seçimini 2-3 cümleyle açıkla. Bütçe yetmiyorsa bunu açıkça söyle ve en yakın sistemi öner.
            """;

        return await _servis.YanitAlAsync(SistemTalimati, mesaj, iptal);
    }

    /// <summary>Serbest soru-cevap asistanı.</summary>
    public Task<string> SoruSorAsync(string soru, CancellationToken iptal = default)
    {
        if (string.IsNullOrWhiteSpace(soru))
            throw new DogrulamaException("Lütfen bir soru yazın.");
        return _servis.YanitAlAsync(SistemTalimati, soru.Trim(), iptal);
    }
}
