using System.ComponentModel.DataAnnotations.Schema;

namespace PcOtomasyon.Entities;

/// <summary>
/// Satıştaki tek bir satır: hangi üründen kaç adet, hangi fiyattan satıldı.
/// </summary>
public class SatisDetay : BaseEntity
{
    private int _adet = 1;
    private decimal _birimFiyat;

    public int SatisId { get; set; }
    public Satis? Satis { get; set; }

    public int UrunId { get; set; }
    public Urun? Urun { get; set; }

    public int Adet
    {
        get => _adet;
        set
        {
            if (value <= 0)
                throw new DogrulamaException("Adet sıfırdan büyük olmalıdır.");
            _adet = value;
        }
    }

    /// <summary>
    /// Satış anındaki fiyat. Ürünün fiyatı sonradan değişse bile
    /// eski satışın tutarı bozulmasın diye ayrıca saklanır.
    /// </summary>
    public decimal BirimFiyat
    {
        get => _birimFiyat;
        set
        {
            if (value <= 0)
                throw new DogrulamaException("Birim fiyat sıfırdan büyük olmalıdır.");
            _birimFiyat = value;
        }
    }

    [NotMapped]
    public decimal AraToplam => Adet * BirimFiyat;
}
