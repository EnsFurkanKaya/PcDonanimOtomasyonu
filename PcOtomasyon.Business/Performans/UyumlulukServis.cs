using System.Text.RegularExpressions;
using PcOtomasyon.Entities;

namespace PcOtomasyon.Business;

public enum UyumDurumu
{
    Uygun,
    Uyari,
    Sorun
}

/// <summary>Tek bir uyumluluk kontrolünün sonucu.</summary>
public record UyumSonucu(UyumDurumu Durum, string Mesaj);

/// <summary>
/// Sepetteki parçaların birbiriyle uyumunu kontrol eder:
/// işlemci-anakart soketi, RAM tipi (DDR4/DDR5) ve güç kaynağının yeterliliği.
/// Anakart ve güç kaynağı bilgileri ürün adı ve açıklamasından okunur
/// (ör. anakart açıklaması "AM5, DDR5, ATX", güç kaynağı adı "RM850x 850W").
/// </summary>
public static class UyumlulukServis
{
    public static List<UyumSonucu> Kontrol(IEnumerable<Urun> sepet)
    {
        var urunler = sepet.ToList();
        var sonuclar = new List<UyumSonucu>();

        var islemci = urunler.OfType<Islemci>().FirstOrDefault();
        var ram = urunler.OfType<Ram>().FirstOrDefault();
        var ekranKarti = urunler.OfType<EkranKarti>().FirstOrDefault();
        var anakart = KategoridekiIlk(urunler, "Anakart");
        var gucKaynagi = KategoridekiIlk(urunler, "Güç Kaynağı");

        if (urunler.OfType<Islemci>().Count() > 1)
            sonuclar.Add(new(UyumDurumu.Uyari, "Sepette birden fazla işlemci var; tek sistem için bir işlemci yeterli."));
        if (urunler.Count(u => KategoriMi(u, "Anakart")) > 1)
            sonuclar.Add(new(UyumDurumu.Uyari, "Sepette birden fazla anakart var."));

        // 1) İşlemci - anakart soketi
        string? anakartSoketi = anakart is null ? null : AnakartSoketi(anakart);
        if (islemci is not null && anakart is not null && anakartSoketi is not null && islemci.Soket is not null)
        {
            sonuclar.Add(string.Equals(islemci.Soket, anakartSoketi, StringComparison.OrdinalIgnoreCase)
                ? new(UyumDurumu.Uygun, $"İşlemci ve anakart soketi uyumlu ({islemci.Soket}).")
                : new(UyumDurumu.Sorun, $"Soket uyumsuz: işlemci {islemci.Soket}, anakart {anakartSoketi}. Bu işlemci bu anakarta takılmaz."));
        }
        else if (islemci is not null && anakart is null)
        {
            sonuclar.Add(new(UyumDurumu.Uyari, $"İşlemci için anakart seçilmedi. {islemci.Soket} soketli bir anakart gerekli."));
        }

        // 2) RAM tipi
        if (ram?.BellekTipi is not null)
        {
            string? gerekenTip = anakart is not null ? AnakartBellekTipi(anakart) : SoketinBellekTipi(islemci?.Soket);
            string kaynak = anakart is not null ? "anakart" : "işlemci platformu";
            if (gerekenTip is not null)
            {
                sonuclar.Add(string.Equals(gerekenTip, ram.BellekTipi, StringComparison.OrdinalIgnoreCase)
                    ? new(UyumDurumu.Uygun, $"RAM tipi uyumlu ({ram.BellekTipi}).")
                    : new(UyumDurumu.Sorun, $"RAM uyumsuz: {kaynak} {gerekenTip} istiyor, sepetteki RAM {ram.BellekTipi}."));
            }
        }

        // 3) Güç kaynağı yeterliliği
        if (ekranKarti is not null)
        {
            int gereken = OnerilenGuc(ekranKarti, islemci);
            int? watt = gucKaynagi is null ? null : GucKaynagiWatt(gucKaynagi);
            if (watt is null)
                sonuclar.Add(new(UyumDurumu.Uyari, $"Bu ekran kartı için en az {gereken} W güç kaynağı önerilir."));
            else if (watt >= gereken)
                sonuclar.Add(new(UyumDurumu.Uygun, $"Güç kaynağı yeterli ({watt} W, önerilen {gereken} W)."));
            else
                sonuclar.Add(new(UyumDurumu.Sorun, $"Güç kaynağı yetersiz: {watt} W var, en az {gereken} W önerilir."));
        }

        return sonuclar;
    }

    /// <summary>Sepette işlemci, ekran kartı ve RAM varsa performans analizi yapar, yoksa null döner.</summary>
    public static AnalizSonucu? PerformansDegerlendir(IEnumerable<Urun> sepet)
    {
        var urunler = sepet.ToList();
        var islemci = urunler.OfType<Islemci>().FirstOrDefault();
        var ekranKarti = urunler.OfType<EkranKarti>().FirstOrDefault();
        var ram = urunler.OfType<Ram>().FirstOrDefault();
        return islemci is null || ekranKarti is null || ram is null
            ? null
            : PerformansServis.Hesapla(islemci, ekranKarti, ram);
    }

    private static bool KategoriMi(Urun urun, string kategori)
        => string.Equals(urun.Kategori?.Ad, kategori, StringComparison.OrdinalIgnoreCase);

    private static Urun? KategoridekiIlk(List<Urun> urunler, string kategori)
        => urunler.FirstOrDefault(u => KategoriMi(u, kategori));

    /// <summary>Anakart açıklamasının ilk bölümü sokettir: "AM5, DDR5, ATX" → "AM5".</summary>
    internal static string? AnakartSoketi(Urun anakart)
    {
        var ilk = anakart.Aciklama?.Split(',').FirstOrDefault()?.Trim();
        return string.IsNullOrWhiteSpace(ilk) ? null : ilk;
    }

    internal static string? AnakartBellekTipi(Urun anakart)
    {
        var eslesme = Regex.Match(anakart.Aciklama ?? string.Empty, @"DDR\d", RegexOptions.IgnoreCase);
        return eslesme.Success ? eslesme.Value.ToUpperInvariant() : null;
    }

    /// <summary>Anakart yoksa işlemci platformundan bellek tipi tahmin edilir (LGA1700 ikisini de destekler).</summary>
    private static string? SoketinBellekTipi(string? soket) => soket?.ToUpperInvariant() switch
    {
        "AM4" => "DDR4",
        "AM5" or "LGA1851" => "DDR5",
        _ => null
    };

    internal static int? GucKaynagiWatt(Urun gucKaynagi)
    {
        var eslesme = Regex.Match($"{gucKaynagi.Ad} {gucKaynagi.Aciklama}", @"(\d{3,4})\s*W\b", RegexOptions.IgnoreCase);
        return eslesme.Success ? int.Parse(eslesme.Groups[1].Value) : null;
    }

    /// <summary>Ekran kartının gücüne (benchmark) ve işlemciye göre yaklaşık önerilen güç kaynağı.</summary>
    public static int OnerilenGuc(EkranKarti ekranKarti, Islemci? islemci)
    {
        int guc = ekranKarti.BenchmarkPuani switch
        {
            >= 40000 => 1000,
            >= 27000 => 850,
            >= 19000 => 750,
            >= 12000 => 650,
            _ => 550
        };
        if (islemci is not null && (islemci.CekirdekSayisi >= 16 || islemci.SaatHiziGhz >= 5.6m))
            guc += 100;   // üst seviye işlemciler daha fazla güç çeker
        return guc;
    }
}
