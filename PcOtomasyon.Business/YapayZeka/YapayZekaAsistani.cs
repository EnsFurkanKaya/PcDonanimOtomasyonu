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

    /// <summary>
    /// Sistem toplama sihirbazı: bir yuva için uyumlu adaylar arasından en uygununu seçtirir.
    /// Dönen değer: önerilen ürünün Id'si (bulunamazsa null) ve kısa gerekçe.
    /// </summary>
    public async Task<(int? UrunId, string Gerekce)> SlotOnerisiAsync(Slot slot, IEnumerable<Urun> secilenler,
        IEnumerable<SlotAdayi> adaylar, string? kullanimAmaci = null, CancellationToken iptal = default)
    {
        var uyumlular = adaylar.Where(a => a.Uyumlu).Take(25).ToList();
        if (uyumlular.Count == 0)
            throw new IsKuraliException("Bu parça için seçili sistemle uyumlu bir ürün yok.");

        string sistem = string.Join(Environment.NewLine, secilenler.Select(u =>
            $"- {u.Kategori?.Ad}: {u} ({u.TeknikOzet()}), {u.Fiyat:N0} TL"));
        if (string.IsNullOrWhiteSpace(sistem))
            sistem = "- (henüz parça seçilmedi)";

        string liste = string.Join(Environment.NewLine, uyumlular.Select(a =>
            $"[{a.Urun.Id}] {a.Urun} | {a.Urun.TeknikOzet()} | {a.Urun.Fiyat:N0} TL | program notu: {a.Not}"));

        string mesaj = $"""
            Müşteri için bir bilgisayar topluyoruz. Şu ana kadar seçilen parçalar:
            {sistem}
            {(string.IsNullOrWhiteSpace(kullanimAmaci) ? "" : "Kullanım amacı: " + kullanimAmaci)}

            Şimdi "{SistemToplamaServis.SlotAdi(slot)}" seçilecek. Aşağıdaki seçeneklerin hepsi sistemle uyumlu:
            {liste}

            Fiyat/performans dengesini ve diğer parçalarla uyumu gözeterek EN UYGUN tek ürünü seç.
            Cevabın ilk satırında SADECE seçtiğin ürünün köşeli parantez içindeki numarasını yaz (ör. 57).
            İkinci satırdan itibaren en fazla 2 kısa cümleyle nedenini açıkla.
            """;

        string cevap = await _servis.YanitAlAsync(SistemTalimati, mesaj, iptal);

        // İlk satırdaki sayıyı bul; listede olmayan bir numara gelirse dikkate alma
        var satirlar = cevap.Split('\n', StringSplitOptions.RemoveEmptyEntries);
        int? urunId = null;
        if (satirlar.Length > 0)
        {
            var eslesme = System.Text.RegularExpressions.Regex.Match(satirlar[0], @"\d+");
            if (eslesme.Success && int.TryParse(eslesme.Value, out int id) && uyumlular.Any(a => a.Urun.Id == id))
                urunId = id;
        }
        string gerekce = string.Join(" ", satirlar.Skip(urunId is null ? 0 : 1)).Trim();
        return (urunId, gerekce);
    }
}
