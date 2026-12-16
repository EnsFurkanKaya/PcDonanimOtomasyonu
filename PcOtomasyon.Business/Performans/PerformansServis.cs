using Microsoft.EntityFrameworkCore;
using PcOtomasyon.DataAccess;
using PcOtomasyon.Entities;

namespace PcOtomasyon.Business;

/// <summary>
/// Seçilen işlemci + ekran kartı + RAM üçlüsünün performansını hesaplar
/// ve darboğaz analizi yapar.
/// </summary>
public class PerformansServis
{
    // Toplam puandaki ağırlıklar (oyun odaklı): ekran kartı en önemli parça
    private const double EkranKartiAgirligi = 0.45;
    private const double IslemciAgirligi = 0.35;
    private const double RamAgirligi = 0.20;

    // İşlemci puanları formül gereği ekran kartı puanlarından ortalama ~30 puan yüksek çıkıyor.
    // Karşılaştırmadan önce bu fark düzeltilir.
    private const int IslemciDuzeltmesi = 30;

    // Oyunlarda ekran kartının sınırlayıcı olması daha olağan olduğu için
    // işlemci darboğazı için eşikler biraz daha geniş tutulur.
    private const int HafifEkranKartiSiniri = 25;
    private const int BelirginEkranKartiSiniri = 40;
    private const int HafifIslemciSiniri = 30;
    private const int BelirginIslemciSiniri = 45;

    public AnalizSonucu AnalizEt(int islemciId, int ekranKartiId, int ramId)
    {
        using var db = new PcOtomasyonContext();

        var islemci = db.Islemciler.Include(x => x.Marka).FirstOrDefault(x => x.Id == islemciId)
                      ?? throw new IsKuraliException("Lütfen bir işlemci seçin.");
        var ekranKarti = db.EkranKartlari.Include(x => x.Marka).FirstOrDefault(x => x.Id == ekranKartiId)
                         ?? throw new IsKuraliException("Lütfen bir ekran kartı seçin.");
        var ram = db.Ramler.Include(x => x.Marka).FirstOrDefault(x => x.Id == ramId)
                  ?? throw new IsKuraliException("Lütfen bir RAM seçin.");

        return Hesapla(islemci, ekranKarti, ram);
    }

    /// <summary>
    /// Analizin kendisi. Her parça puanını kendi PerformansPuaniHesapla() metoduyla
    /// hesaplar (çok biçimlilik); bu metot hangi parça olduğunu bilmek zorunda değildir.
    /// </summary>
    public static AnalizSonucu Hesapla(Islemci islemci, EkranKarti ekranKarti, Ram ram)
    {
        IPerformansOlculebilir[] parcalar = { islemci, ekranKarti, ram };
        int[] puanlar = parcalar.Select(p => p.PerformansPuaniHesapla()).ToArray();
        int islemciPuani = puanlar[0], ekranKartiPuani = puanlar[1], ramPuani = puanlar[2];

        int toplam = (int)Math.Round(
            ekranKartiPuani * EkranKartiAgirligi +
            islemciPuani * IslemciAgirligi +
            ramPuani * RamAgirligi);

        var (durum, not) = DarbogazBul(islemciPuani, ekranKartiPuani);

        var uyarilar = new List<string>();
        if (ram.KapasiteGb < 16)
            uyarilar.Add("16 GB altı RAM, güncel oyun ve uygulamalarda yetersiz kalabilir.");
        if (ekranKarti.VramGb < 8)
            uyarilar.Add("8 GB altı VRAM, yeni oyunlarda yüksek doku ayarlarını sınırlayabilir.");

        return new AnalizSonucu
        {
            Islemci = islemci,
            EkranKarti = ekranKarti,
            Ram = ram,
            IslemciPuani = islemciPuani,
            EkranKartiPuani = ekranKartiPuani,
            RamPuani = ramPuani,
            ToplamPuan = toplam,
            Seviye = SeviyeBul(toplam),
            Darbogaz = durum,
            DarbogazNotu = not,
            Uyarilar = uyarilar,
            Kullanimlar = KullanimlariBul(islemci, ekranKarti, ram, islemciPuani, ekranKartiPuani, ramPuani)
        };
    }

    /// <summary>
    /// Puanlara ve teknik özelliklere göre sistemin hangi işler için uygun olduğunu belirler.
    /// Eşikler yaklaşık değerlerdir; amaç kullanıcıya hızlı bir fikir vermektir.
    /// </summary>
    private static List<KullanimUygunlugu> KullanimlariBul(Islemci islemci, EkranKarti ekranKarti, Ram ram,
        int cpu, int gpu, int ramPuani)
    {
        static Uygunluk Esik(bool uygun, bool kismen) =>
            uygun ? Uygunluk.Uygun : kismen ? Uygunluk.Kismen : Uygunluk.UygunDegil;

        return new List<KullanimUygunlugu>
        {
            new("Ofis ve günlük kullanım", Uygunluk.Uygun),
            new("1080p oyun", Esik(gpu >= 30, gpu >= 20)),
            new("1440p oyun", Esik(gpu >= 55 && cpu >= 50, gpu >= 40)),
            new("4K oyun", Esik(gpu >= 85 && cpu >= 60, gpu >= 70)),
            new("Canlı yayın (oyun + yayın)", Esik(cpu >= 65 && ram.KapasiteGb >= 32, cpu >= 50 && ram.KapasiteGb >= 16)),
            new("Video düzenleme ve 3D render", Esik(cpu >= 80 && ram.KapasiteGb >= 32, cpu >= 60 && ram.KapasiteGb >= 16)),
            new("Yapay zeka / makine öğrenmesi", Esik(ekranKarti.VramGb >= 16 && ram.KapasiteGb >= 32, ekranKarti.VramGb >= 12))
        };
    }

    private static (DarbogazDurumu, string) DarbogazBul(int islemciPuani, int ekranKartiPuani)
    {
        int fark = (islemciPuani - IslemciDuzeltmesi) - ekranKartiPuani;

        if (fark > BelirginEkranKartiSiniri)
            return (DarbogazDurumu.EkranKartiDarbogazi,
                "Ekran kartı işlemciye göre belirgin şekilde zayıf. Oyunlarda performansı ekran kartı sınırlar; daha güçlü bir ekran kartı önerilir.");
        if (fark > HafifEkranKartiSiniri)
            return (DarbogazDurumu.EkranKartiDarbogazi,
                "Ekran kartı işlemciye göre biraz zayıf kalıyor. Yüksek ayarlarda ekran kartı sınırlayıcı olabilir.");
        if (fark < -BelirginIslemciSiniri)
            return (DarbogazDurumu.IslemciDarbogazi,
                "İşlemci ekran kartına göre belirgin şekilde zayıf. Ekran kartının tam gücü kullanılamaz; daha güçlü bir işlemci önerilir.");
        if (fark < -HafifIslemciSiniri)
            return (DarbogazDurumu.IslemciDarbogazi,
                "İşlemci ekran kartına göre biraz zayıf kalıyor. Özellikle 1080p'de işlemci sınırlayıcı olabilir.");

        return (DarbogazDurumu.Dengeli, "İşlemci ve ekran kartı dengeli. Belirgin bir darboğaz beklenmez.");
    }

    private static string SeviyeBul(int puan) => puan switch
    {
        < 40 => "Giriş seviyesi",
        < 60 => "Orta seviye",
        < 80 => "Üst seviye",
        _ => "Ekstrem seviye"
    };

    /// <summary>Analizi (ve varsa yapay zeka yorumunu) veritabanına kaydeder.</summary>
    public int Kaydet(AnalizSonucu sonuc, string? aiYorumu)
    {
        ArgumentNullException.ThrowIfNull(sonuc);
        using var db = new PcOtomasyonContext();
        var kayit = new SistemAnaliz
        {
            IslemciId = sonuc.Islemci.Id,
            EkranKartiId = sonuc.EkranKarti.Id,
            RamId = sonuc.Ram.Id,
            ToplamPuan = sonuc.ToplamPuan,
            DarbogazNotu = sonuc.DarbogazNotu,
            AiYorumu = aiYorumu,
            Tarih = DateTime.Now
        };
        db.SistemAnalizleri.Add(kayit);
        db.SaveChanges();
        return kayit.Id;
    }

    public List<SistemAnaliz> GecmisAnalizler()
    {
        using var db = new PcOtomasyonContext();
        return db.SistemAnalizleri
                 .Include(a => a.Islemci).ThenInclude(i => i!.Marka)
                 .Include(a => a.EkranKarti).ThenInclude(e => e!.Marka)
                 .Include(a => a.Ram).ThenInclude(r => r!.Marka)
                 .OrderByDescending(a => a.Tarih)
                 .ToList();
    }
}
