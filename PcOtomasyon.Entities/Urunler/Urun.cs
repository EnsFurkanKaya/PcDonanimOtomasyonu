using System.ComponentModel.DataAnnotations.Schema;

namespace PcOtomasyon.Entities;

/// <summary>
/// Tüm ürünlerin soyut taban sınıfı.
/// Islemci, EkranKarti, Ram ve GenelUrun bu sınıftan türer (kalıtım).
/// Veritabanında hepsi tek "Urunler" tablosunda tutulur; hangi türden olduğunu
/// "UrunTipi" sütunu belirler (Entity Framework TPH yöntemi).
/// </summary>
public abstract class Urun : BaseEntity, IPerformansOlculebilir
{
    private string _ad = string.Empty;
    private decimal _fiyat;
    private int _stokMiktari;
    private int _kritikStok = 5;

    public string Ad
    {
        get => _ad;
        set
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new DogrulamaException("Ürün adı boş olamaz.");
            if (value.Trim().Length > 150)
                throw new DogrulamaException("Ürün adı en fazla 150 karakter olabilir.");
            _ad = value.Trim();
        }
    }

    public decimal Fiyat
    {
        get => _fiyat;
        set
        {
            if (value <= 0)
                throw new DogrulamaException("Fiyat sıfırdan büyük olmalıdır.");
            _fiyat = value;
        }
    }

    public int StokMiktari
    {
        get => _stokMiktari;
        set
        {
            if (value < 0)
                throw new DogrulamaException("Stok miktarı negatif olamaz.");
            _stokMiktari = value;
        }
    }

    /// <summary>Stok bu sayıya ya da altına düşünce ürün "kritik stok" sayılır.</summary>
    public int KritikStok
    {
        get => _kritikStok;
        set
        {
            if (value < 0)
                throw new DogrulamaException("Kritik stok değeri negatif olamaz.");
            _kritikStok = value;
        }
    }

    public string? Aciklama { get; set; }

    // İlişkiler
    public int KategoriId { get; set; }
    public Kategori? Kategori { get; set; }

    public int MarkaId { get; set; }
    public Marka? Marka { get; set; }

    public ICollection<SatisDetay> SatisDetaylari { get; set; } = new List<SatisDetay>();

    // Hesaplanan özellikler (veritabanına yazılmaz)

    [NotMapped]
    public bool KritikStoktaMi => StokMiktari <= KritikStok;

    /// <summary>Arayüzde gösterilecek tür adı ("İşlemci", "Ekran Kartı"...).</summary>
    [NotMapped]
    public abstract string UrunTipiAdi { get; }

    [NotMapped]
    public int PerformansPuani => PerformansPuaniHesapla();

    /// <summary>
    /// Her ürün türü puanını kendi teknik özelliklerinden kendi yöntemiyle hesaplar
    /// (çok biçimlilik). Sonuç 0-100 arasıdır.
    /// </summary>
    public abstract int PerformansPuaniHesapla();

    /// <summary>Ürünün kısa teknik özeti. Alt sınıflar kendi bilgilerini ekler.</summary>
    public virtual string TeknikOzet() => Ad;

    /// <summary>Stoktan düşer. Yeterli stok yoksa hata verir.</summary>
    public void StokDus(int adet)
    {
        if (adet <= 0)
            throw new DogrulamaException("Adet sıfırdan büyük olmalıdır.");
        if (adet > StokMiktari)
            throw new DogrulamaException($"{Ad} için yeterli stok yok. Mevcut stok: {StokMiktari}");
        StokMiktari -= adet;
    }

    public void StokEkle(int adet)
    {
        if (adet <= 0)
            throw new DogrulamaException("Adet sıfırdan büyük olmalıdır.");
        StokMiktari += adet;
    }

    /// <summary>Puanı 0-100 aralığında tutan yardımcı metot.</summary>
    protected static int PuaniSinirla(double puan) => (int)Math.Round(Math.Clamp(puan, 0, 100));

    public override string ToString() => Marka is null ? Ad : $"{Marka.Ad} {Ad}";
}
