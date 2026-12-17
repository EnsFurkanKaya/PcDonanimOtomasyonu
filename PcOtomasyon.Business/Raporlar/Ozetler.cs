using Microsoft.EntityFrameworkCore;
using PcOtomasyon.DataAccess;
using PcOtomasyon.Entities;

namespace PcOtomasyon.Business;

/// <summary>Kategori ya da marka listesinde gösterilen özet satırı.</summary>
public class TanimOzeti
{
    public int Id { get; init; }
    public string Ad { get; init; } = string.Empty;
    public int UrunSayisi { get; init; }
    public int ToplamStok { get; init; }
    public decimal StokDegeri { get; init; }
}

/// <summary>Müşteri listesinde gösterilen, alışveriş bilgileriyle zenginleştirilmiş satır.</summary>
public class MusteriOzeti
{
    public int Id { get; init; }
    public string Ad { get; init; } = string.Empty;
    public string Soyad { get; init; } = string.Empty;
    public string AdSoyad => $"{Ad} {Soyad}";
    public string Telefon { get; init; } = string.Empty;
    public string? Eposta { get; init; }
    public string? Adres { get; init; }
    public DateTime KayitTarihi { get; init; }
    public int SatisSayisi { get; init; }
    public decimal ToplamHarcama { get; init; }
    public DateTime? SonAlisveris { get; init; }
}

/// <summary>Bir müşterinin geçmiş satışlarından bir satır.</summary>
public class MusteriSatisi
{
    public int FisNo { get; init; }
    public DateTime Tarih { get; init; }
    public OdemeTipi OdemeTipi { get; init; }
    public decimal ToplamTutar { get; init; }
    public int UrunAdedi { get; init; }
    public string Urunler { get; init; } = string.Empty;
}

/// <summary>Bir ürünün satış istatistikleri (ürün kartında gösterilir).</summary>
public class UrunIstatistigi
{
    public int SatilanAdet { get; init; }
    public decimal Ciro { get; init; }
    public int SatisSayisi { get; init; }
    public int MusteriSayisi { get; init; }
    public DateTime? SonSatis { get; init; }
    public List<AylikSatisOzeti> Aylik { get; init; } = new();
}

/// <summary>Bir müşterinin kategorilere göre harcaması.</summary>
public class KategoriHarcamasi
{
    public string Kategori { get; init; } = string.Empty;
    public decimal Tutar { get; init; }
}

/// <summary>Listeleme ekranları için toplu özet sorguları.</summary>
public class OzetServis
{
    public List<TanimOzeti> KategoriOzetleri()
    {
        using var db = new PcOtomasyonContext();
        return db.Kategoriler
            .Select(k => new TanimOzeti
            {
                Id = k.Id,
                Ad = k.Ad,
                UrunSayisi = k.Urunler.Count,
                ToplamStok = k.Urunler.Sum(u => u.StokMiktari),
                StokDegeri = k.Urunler.Sum(u => u.Fiyat * u.StokMiktari)
            })
            .OrderBy(k => k.Ad)
            .ToList();
    }

    public List<TanimOzeti> MarkaOzetleri()
    {
        using var db = new PcOtomasyonContext();
        return db.Markalar
            .Select(m => new TanimOzeti
            {
                Id = m.Id,
                Ad = m.Ad,
                UrunSayisi = m.Urunler.Count,
                ToplamStok = m.Urunler.Sum(u => u.StokMiktari),
                StokDegeri = m.Urunler.Sum(u => u.Fiyat * u.StokMiktari)
            })
            .OrderBy(m => m.Ad)
            .ToList();
    }

    public List<MusteriOzeti> MusteriOzetleri()
    {
        using var db = new PcOtomasyonContext();
        return db.Musteriler
            .Select(m => new MusteriOzeti
            {
                Id = m.Id,
                Ad = m.Ad,
                Soyad = m.Soyad,
                Telefon = m.Telefon,
                Eposta = m.Eposta,
                Adres = m.Adres,
                KayitTarihi = m.OlusturmaTarihi,
                SatisSayisi = m.Satislar.Count,
                ToplamHarcama = m.Satislar.Sum(s => s.ToplamTutar),
                SonAlisveris = m.Satislar.Max(s => (DateTime?)s.Tarih)
            })
            .OrderBy(m => m.Ad).ThenBy(m => m.Soyad)
            .ToList();
    }

    public List<MusteriSatisi> MusteriSatislari(int musteriId)
    {
        using var db = new PcOtomasyonContext();
        var satislar = db.Satislar
            .Include(s => s.SatisDetaylari).ThenInclude(d => d.Urun).ThenInclude(u => u!.Marka)
            .Where(s => s.MusteriId == musteriId)
            .OrderByDescending(s => s.Tarih)
            .ToList();

        return satislar.Select(s => new MusteriSatisi
        {
            FisNo = s.Id,
            Tarih = s.Tarih,
            OdemeTipi = s.OdemeTipi,
            ToplamTutar = s.ToplamTutar,
            UrunAdedi = s.SatisDetaylari.Sum(d => d.Adet),
            Urunler = string.Join(", ", s.SatisDetaylari.Select(d =>
                (d.Adet > 1 ? $"{d.Adet}x " : "") + (d.Urun?.ToString() ?? "Silinmiş ürün")))
        }).ToList();
    }

    /// <summary>Ürün kartı için: toplam satış, ciro, müşteri sayısı ve son 6 ayın satış adetleri.</summary>
    public UrunIstatistigi UrunIstatistigi(int urunId, int sonKacAy = 6)
    {
        using var db = new PcOtomasyonContext();
        var satirlar = db.SatisDetaylari
            .Where(d => d.UrunId == urunId)
            .Select(d => new { d.Adet, d.BirimFiyat, d.Satis!.Tarih, d.Satis.MusteriId, d.SatisId })
            .ToList();

        var turkce = new System.Globalization.CultureInfo("tr-TR");
        var baslangic = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1).AddMonths(-(sonKacAy - 1));
        var aylik = Enumerable.Range(0, sonKacAy).Select(i =>
        {
            var ay = baslangic.AddMonths(i);
            return new AylikSatisOzeti
            {
                Yil = ay.Year,
                Ay = ay.Month,
                AyAdi = turkce.DateTimeFormat.GetAbbreviatedMonthName(ay.Month),
                SatisSayisi = satirlar.Where(x => x.Tarih.Year == ay.Year && x.Tarih.Month == ay.Month).Sum(x => x.Adet),
                Ciro = satirlar.Where(x => x.Tarih.Year == ay.Year && x.Tarih.Month == ay.Month).Sum(x => x.Adet * x.BirimFiyat)
            };
        }).ToList();

        return new UrunIstatistigi
        {
            SatilanAdet = satirlar.Sum(x => x.Adet),
            Ciro = satirlar.Sum(x => x.Adet * x.BirimFiyat),
            SatisSayisi = satirlar.Select(x => x.SatisId).Distinct().Count(),
            MusteriSayisi = satirlar.Select(x => x.MusteriId).Distinct().Count(),
            SonSatis = satirlar.Count == 0 ? null : satirlar.Max(x => x.Tarih),
            Aylik = aylik
        };
    }

    /// <summary>Müşteri kartındaki grafik için: müşterinin kategorilere göre toplam harcaması.</summary>
    public List<KategoriHarcamasi> MusteriKategoriHarcamalari(int musteriId)
    {
        using var db = new PcOtomasyonContext();
        return db.SatisDetaylari
            .Where(d => d.Satis!.MusteriId == musteriId)
            .GroupBy(d => d.Urun!.Kategori!.Ad)
            .Select(g => new KategoriHarcamasi { Kategori = g.Key, Tutar = g.Sum(d => d.Adet * d.BirimFiyat) })
            .OrderByDescending(k => k.Tutar)
            .ToList();
    }
}
