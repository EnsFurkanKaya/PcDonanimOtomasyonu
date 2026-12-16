using System.Globalization;
using Microsoft.EntityFrameworkCore;
using PcOtomasyon.DataAccess;

namespace PcOtomasyon.Business;

/// <summary>Ana ekrandaki kartlar için özet bilgiler.</summary>
public class PanoOzeti
{
    public int UrunCesidi { get; init; }
    public int ToplamStokAdedi { get; init; }
    public decimal ToplamStokDegeri { get; init; }
    public int KritikStokSayisi { get; init; }
    public int MusteriSayisi { get; init; }
    public int BugunkuSatisSayisi { get; init; }
    public decimal BugunkuCiro { get; init; }
    public decimal BuAykiCiro { get; init; }
}

public class UrunSatisOzeti
{
    public string UrunAdi { get; init; } = string.Empty;
    public int ToplamAdet { get; init; }
    public decimal ToplamTutar { get; init; }
}

public class AylikSatisOzeti
{
    public int Yil { get; init; }
    public int Ay { get; init; }
    public string AyAdi { get; init; } = string.Empty;
    public decimal Ciro { get; init; }
    public int SatisSayisi { get; init; }
}

public class KategoriSatisOzeti
{
    public string Kategori { get; init; } = string.Empty;
    public decimal Tutar { get; init; }
}

/// <summary>Dashboard ve raporlar için satış performansı hesaplamaları.</summary>
public class RaporServis
{
    private static readonly CultureInfo Turkce = new("tr-TR");

    public PanoOzeti PanoOzetiGetir()
    {
        using var db = new PcOtomasyonContext();
        var bugun = DateTime.Today;
        var yarin = bugun.AddDays(1);
        var ayBasi = new DateTime(bugun.Year, bugun.Month, 1);
        var bugunkuSatislar = db.Satislar.Where(s => s.Tarih >= bugun && s.Tarih < yarin);

        return new PanoOzeti
        {
            UrunCesidi = db.Urunler.Count(),
            ToplamStokAdedi = db.Urunler.Sum(u => u.StokMiktari),
            ToplamStokDegeri = db.Urunler.Sum(u => u.Fiyat * u.StokMiktari),
            KritikStokSayisi = db.Urunler.Count(u => u.StokMiktari <= u.KritikStok),
            MusteriSayisi = db.Musteriler.Count(),
            BugunkuSatisSayisi = bugunkuSatislar.Count(),
            BugunkuCiro = bugunkuSatislar.Sum(s => s.ToplamTutar),
            BuAykiCiro = db.Satislar.Where(s => s.Tarih >= ayBasi).Sum(s => s.ToplamTutar)
        };
    }

    public List<UrunSatisOzeti> EnCokSatanlar(int adet = 5)
    {
        using var db = new PcOtomasyonContext();
        var gruplar = db.SatisDetaylari
            .GroupBy(d => d.UrunId)
            .Select(g => new
            {
                UrunId = g.Key,
                Adet = g.Sum(x => x.Adet),
                Tutar = g.Sum(x => x.Adet * x.BirimFiyat)
            })
            .OrderByDescending(x => x.Adet)
            .Take(adet)
            .ToList();

        var idler = gruplar.Select(g => g.UrunId).ToList();
        var adlar = db.Urunler.Include(u => u.Marka)
                      .Where(u => idler.Contains(u.Id))
                      .ToList()
                      .ToDictionary(u => u.Id, u => u.ToString());

        return gruplar.Select(g => new UrunSatisOzeti
        {
            UrunAdi = adlar.GetValueOrDefault(g.UrunId, "Silinmiş ürün"),
            ToplamAdet = g.Adet,
            ToplamTutar = g.Tutar
        }).ToList();
    }

    /// <summary>Son N ayın cirosu. Satış olmayan aylar 0 olarak döner (grafik boşluksuz olsun).</summary>
    public List<AylikSatisOzeti> AylikSatislar(int sonKacAy = 6)
    {
        using var db = new PcOtomasyonContext();
        var baslangic = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1).AddMonths(-(sonKacAy - 1));

        var veriler = db.Satislar
            .Where(s => s.Tarih >= baslangic)
            .GroupBy(s => new { s.Tarih.Year, s.Tarih.Month })
            .Select(g => new
            {
                g.Key.Year,
                g.Key.Month,
                Ciro = g.Sum(x => x.ToplamTutar),
                Sayi = g.Count()
            })
            .ToList();

        var sonuc = new List<AylikSatisOzeti>();
        for (int i = 0; i < sonKacAy; i++)
        {
            var ay = baslangic.AddMonths(i);
            var veri = veriler.FirstOrDefault(v => v.Year == ay.Year && v.Month == ay.Month);
            sonuc.Add(new AylikSatisOzeti
            {
                Yil = ay.Year,
                Ay = ay.Month,
                AyAdi = $"{Turkce.DateTimeFormat.GetAbbreviatedMonthName(ay.Month)} {ay.Year}",
                Ciro = veri?.Ciro ?? 0,
                SatisSayisi = veri?.Sayi ?? 0
            });
        }
        return sonuc;
    }

    public List<KategoriSatisOzeti> KategoriBazliSatislar()
    {
        using var db = new PcOtomasyonContext();
        return db.SatisDetaylari
            .GroupBy(d => d.Urun!.Kategori!.Ad)
            .Select(g => new KategoriSatisOzeti
            {
                Kategori = g.Key,
                Tutar = g.Sum(x => x.Adet * x.BirimFiyat)
            })
            .OrderByDescending(x => x.Tutar)
            .ToList();
    }
}
