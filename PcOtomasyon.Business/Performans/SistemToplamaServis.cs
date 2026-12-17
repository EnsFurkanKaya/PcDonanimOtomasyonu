using PcOtomasyon.Entities;

namespace PcOtomasyon.Business;

/// <summary>Sistem toplama sihirbazındaki parça yuvaları.</summary>
public enum Slot
{
    Islemci,
    Anakart,
    Ram,
    EkranKarti,
    Depolama,
    GucKaynagi,
    Kasa,
    Sogutucu
}

/// <summary>Bir yuva için aday ürün: uyumlu mu, öneri puanı kaç, neden.</summary>
public class SlotAdayi
{
    public required Urun Urun { get; init; }
    public bool Uyumlu { get; init; }
    public int OneriPuani { get; init; }
    public string Not { get; init; } = string.Empty;

    // Tablo sütunları için kısa yollar
    public string UrunAdi => Urun.ToString();
    public string TeknikOzet => Urun.TeknikOzet();
    public decimal Fiyat => Urun.Fiyat;
    public int Stok => Urun.StokMiktari;
}

/// <summary>
/// Slot slot sistem toplama: seçilen yuva için stoktaki adayları, diğer seçili parçalarla
/// uyumuna ve sisteme ne kadar iyi oturduğuna göre puanlayıp sıralar.
/// Uyumluluk için UyumlulukServis yeniden kullanılır (kod tekrarı yok).
/// </summary>
public static class SistemToplamaServis
{
    public static string SlotAdi(Slot slot) => slot switch
    {
        Slot.Islemci => "İşlemci",
        Slot.Anakart => "Anakart",
        Slot.Ram => "RAM",
        Slot.EkranKarti => "Ekran Kartı",
        Slot.Depolama => "Depolama",
        Slot.GucKaynagi => "Güç Kaynağı",
        Slot.Kasa => "Kasa",
        Slot.Sogutucu => "Soğutucu",
        _ => slot.ToString()
    };

    /// <summary>Ürünün hangi yuvaya ait olduğunu bulur (yoksa null).</summary>
    public static Slot? SlotunuBul(Urun urun) => urun switch
    {
        Islemci => Slot.Islemci,
        Ram => Slot.Ram,
        EkranKarti => Slot.EkranKarti,
        _ => urun.Kategori?.Ad switch
        {
            "Anakart" => Slot.Anakart,
            "Depolama" => Slot.Depolama,
            "Güç Kaynağı" => Slot.GucKaynagi,
            "Kasa" => Slot.Kasa,
            "Soğutucu" => Slot.Sogutucu,
            _ => null
        }
    };

    /// <summary>
    /// Yuva için adayları döndürür: önce uyumlular, sonra öneri puanı yüksek olanlar, sonra ucuz olanlar.
    /// </summary>
    public static List<SlotAdayi> Adaylar(Slot slot, IReadOnlyDictionary<Slot, Urun> secilenler, IEnumerable<Urun> stok)
    {
        // Bu yuvanın kendisi hariç diğer seçili parçalar
        var digerleri = secilenler.Where(s => s.Key != slot).Select(s => s.Value).ToList();

        return stok
            .Where(u => u.StokMiktari > 0 && SlotunuBul(u) == slot)
            .Select(u => AdayOlustur(slot, u, digerleri))
            .OrderByDescending(a => a.Uyumlu)
            .ThenByDescending(a => a.OneriPuani)
            .ThenBy(a => a.Fiyat)
            .ToList();
    }

    private static SlotAdayi AdayOlustur(Slot slot, Urun aday, List<Urun> digerleri)
    {
        // Aday sisteme takılmış gibi uyumluluk kontrolü yapılır
        var sorunlar = UyumlulukServis.Kontrol(digerleri.Append(aday))
            .Where(s => s.Durum == UyumDurumu.Sorun)
            .Select(s => s.Mesaj)
            .ToList();

        bool uyumlu = sorunlar.Count == 0;
        var (puan, not) = Puanla(slot, aday, digerleri);
        return new SlotAdayi
        {
            Urun = aday,
            Uyumlu = uyumlu,
            OneriPuani = uyumlu ? puan : 0,
            Not = uyumlu ? not : sorunlar[0]
        };
    }

    /// <summary>Adayın seçili sisteme ne kadar iyi oturduğunu 0-100 arası puanlar.</summary>
    private static (int Puan, string Not) Puanla(Slot slot, Urun aday, List<Urun> digerleri)
    {
        var islemci = digerleri.OfType<Islemci>().FirstOrDefault();
        var ekranKarti = digerleri.OfType<EkranKarti>().FirstOrDefault();

        switch (slot)
        {
            case Slot.Islemci when ekranKarti is not null:
                return Denge(aday.PerformansPuani, ekranKarti.PerformansPuani, islemciTarafi: true);
            case Slot.EkranKarti when islemci is not null:
                return Denge(islemci.PerformansPuani, aday.PerformansPuani, islemciTarafi: false);
            case Slot.Islemci:
            case Slot.EkranKarti:
            case Slot.Ram:
                return (aday.PerformansPuani, $"Performans puanı {aday.PerformansPuani}");

            case Slot.Anakart:
            {
                int puan = 60;
                string ad = aday.Ad.ToUpperInvariant();
                if (ad.Contains("WIFI")) puan += 10;
                if ((aday.Aciklama ?? "").Contains("ATX") && !(aday.Aciklama ?? "").Contains("mATX")) puan += 10;
                if (ad.Contains("Z790") || ad.Contains("Z890") || ad.Contains("X870")) puan += 15;
                string soket = UyumlulukServis.AnakartSoketi(aday) ?? "?";
                string bellek = UyumlulukServis.AnakartBellekTipi(aday) ?? "?";
                return (Math.Min(100, puan), $"{soket} soket, {bellek}");
            }

            case Slot.GucKaynagi:
            {
                int watt = UyumlulukServis.GucKaynagiWatt(aday) ?? 0;
                if (ekranKarti is null)
                    return (Math.Min(100, watt / 10), $"{watt} W");
                int gereken = UyumlulukServis.OnerilenGuc(ekranKarti, islemci);
                if (watt < gereken)
                    return (10, $"{watt} W, en az {gereken} W önerilir");
                // İhtiyaca en yakın (gereksiz pahalı olmayan) güç kaynağı en yüksek puanı alır
                int fazla = watt - gereken;
                return (Math.Max(40, 100 - fazla / 5), $"{watt} W (ihtiyaç {gereken} W)");
            }

            case Slot.Sogutucu:
            {
                bool guclu = islemci is not null && (islemci.CekirdekSayisi >= 14 || islemci.SaatHiziGhz >= 5.5m);
                string aciklama = aday.Aciklama ?? "";
                bool ustSeviye = aciklama.Contains("Sıvı") || aciklama.Contains("çift kule");
                int puan = guclu ? (ustSeviye ? 95 : 55) : (ustSeviye ? 70 : 85);
                string not = guclu
                    ? (ustSeviye ? "Güçlü işlemci için uygun" : "Güçlü işlemciye yetersiz kalabilir")
                    : "İşlemci için yeterli";
                return (puan, not);
            }

            case Slot.Depolama:
            {
                string aciklama = aday.Aciklama ?? "";
                int puan = aciklama.Contains("PCIe") ? 80 : aciklama.Contains("SATA") ? 60 : 40;
                if (aday.Ad.Contains("2TB") || aday.Ad.Contains("4TB")) puan += 10;
                return (Math.Min(100, puan), aciklama);
            }

            default:
                return (70, aday.Aciklama ?? string.Empty);
        }
    }

    /// <summary>
    /// İşlemci ile ekran kartı arasındaki dengeye göre puan (darboğaz ne kadar azsa o kadar iyi).
    /// PerformansServis'teki darboğaz düzeltmesiyle aynı yaklaşım kullanılır.
    /// </summary>
    private static (int, string) Denge(int islemciPuani, int ekranKartiPuani, bool islemciTarafi)
    {
        int fark = (islemciPuani - 30) - ekranKartiPuani;
        // Sistem Analizi ekranıyla aynı eşikler: işlemci zayıfsa 30, ekran kartı zayıfsa 25 puana kadar fark dengeli sayılır
        int tolerans = fark < 0 ? 30 : 25;
        int ceza = Math.Max(0, Math.Abs(fark) - tolerans) * 2;
        int kendiPuani = islemciTarafi ? islemciPuani : ekranKartiPuani;
        int puan = Math.Clamp(kendiPuani / 2 + 50 - ceza, 0, 100);

        string not = Math.Abs(fark) <= tolerans ? "Dengeli, darboğaz yok"
            : fark > 0 ? (islemciTarafi ? "Ekran kartına göre fazla güçlü" : "İşlemciye göre zayıf kalır")
            : (islemciTarafi ? "Ekran kartını sınırlar (darboğaz)" : "İşlemci bu kartı sınırlar");
        return (puan, not);
    }
}
