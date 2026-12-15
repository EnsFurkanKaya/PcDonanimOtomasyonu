using System.ComponentModel.DataAnnotations.Schema;

namespace PcOtomasyon.Entities;

/// <summary>
/// Bir satış işlemi (fiş). Satılan ürünler SatisDetaylari listesinde tutulur.
/// </summary>
public class Satis : BaseEntity
{
    public int MusteriId { get; set; }
    public Musteri? Musteri { get; set; }

    public DateTime Tarih { get; set; } = DateTime.Now;

    public OdemeTipi OdemeTipi { get; set; } = OdemeTipi.Nakit;

    /// <summary>
    /// Satış anındaki toplam. Raporlarda hızlı okumak için ayrıca saklanır;
    /// her zaman ToplamHesapla() ile güncellenir.
    /// </summary>
    public decimal ToplamTutar { get; private set; }

    public ICollection<SatisDetay> SatisDetaylari { get; set; } = new List<SatisDetay>();

    [NotMapped]
    public int ToplamUrunAdedi => SatisDetaylari.Sum(d => d.Adet);

    /// <summary>
    /// Satışa ürün ekler. Ürün zaten sepetteyse adedini artırır.
    /// Fiyat, satış anındaki fiyat olarak kaydedilir.
    /// </summary>
    public void UrunEkle(Urun urun, int adet)
    {
        ArgumentNullException.ThrowIfNull(urun);
        if (adet <= 0)
            throw new DogrulamaException("Adet sıfırdan büyük olmalıdır.");

        var mevcut = SatisDetaylari.FirstOrDefault(d => d.UrunId == urun.Id && urun.Id != 0);
        if (mevcut is not null)
        {
            mevcut.Adet += adet;
        }
        else
        {
            SatisDetaylari.Add(new SatisDetay
            {
                Urun = urun,
                UrunId = urun.Id,
                BirimFiyat = urun.Fiyat,
                Adet = adet
            });
        }
        ToplamHesapla();
    }

    public void UrunCikar(SatisDetay detay)
    {
        SatisDetaylari.Remove(detay);
        ToplamHesapla();
    }

    public decimal ToplamHesapla()
    {
        ToplamTutar = SatisDetaylari.Sum(d => d.AraToplam);
        return ToplamTutar;
    }
}
