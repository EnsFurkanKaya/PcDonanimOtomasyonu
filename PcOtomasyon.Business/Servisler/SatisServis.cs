using Microsoft.EntityFrameworkCore;
using PcOtomasyon.DataAccess;
using PcOtomasyon.Entities;

namespace PcOtomasyon.Business;

/// <summary>Sepetteki tek bir satır: hangi üründen kaç adet.</summary>
public record SepetKalemi(int UrunId, int Adet);

public class SatisServis : TemelServis<Satis>
{
    protected override IRepository<Satis> RepoOlustur(PcOtomasyonContext db) => new SatisRepository(db);

    /// <summary>Satış doğrudan eklenmez; stok kontrolü için SatisTamamla kullanılır.</summary>
    public override void Ekle(Satis varlik)
        => throw new IsKuraliException("Yeni satış için SatisTamamla metodunu kullanın.");

    public override void Guncelle(Satis varlik)
        => throw new IsKuraliException("Tamamlanmış bir satış değiştirilemez. Gerekirse satışı iptal edin.");

    /// <summary>
    /// Sepetteki ürünleri satar: stokları düşer, satışı ve detaylarını kaydeder.
    /// Hepsi tek bir işlem (transaction) içinde yapılır; bir adım hata verirse
    /// hiçbir değişiklik kaydedilmez. Yeni satışın Id'sini döndürür.
    /// </summary>
    public int SatisTamamla(int musteriId, OdemeTipi odemeTipi, IEnumerable<SepetKalemi> sepet)
    {
        var kalemler = sepet?
            .GroupBy(k => k.UrunId)
            .Select(g => new SepetKalemi(g.Key, g.Sum(k => k.Adet)))
            .ToList() ?? new List<SepetKalemi>();

        if (kalemler.Count == 0)
            throw new IsKuraliException("Sepet boş. Satış için en az bir ürün ekleyin.");

        using var db = new PcOtomasyonContext();
        using var islem = db.Database.BeginTransaction();

        if (!db.Musteriler.Any(m => m.Id == musteriId))
            throw new IsKuraliException("Lütfen bir müşteri seçin.");

        var satis = new Satis
        {
            MusteriId = musteriId,
            OdemeTipi = odemeTipi,
            Tarih = DateTime.Now
        };

        foreach (var kalem in kalemler)
        {
            var urun = db.Urunler.Find(kalem.UrunId)
                       ?? throw new IsKuraliException("Sepetteki bir ürün artık mevcut değil.");
            urun.StokDus(kalem.Adet);      // stok yetmezse DogrulamaException
            satis.UrunEkle(urun, kalem.Adet);
        }

        new SatisRepository(db).Ekle(satis);
        GuvenliKaydet(db.SaveChanges);
        islem.Commit();
        return satis.Id;
    }

    /// <summary>Satışı iptal eder: ürünleri stoğa geri ekler ve satışı siler.</summary>
    public override void Sil(int id)
    {
        Oturum.YoneticiGerekli("Satış iptal etmek");
        using var db = new PcOtomasyonContext();
        using var islem = db.Database.BeginTransaction();

        var satis = new SatisRepository(db).GetirDetayli(id)
                    ?? throw new IsKuraliException("İptal edilecek satış bulunamadı.");

        foreach (var detay in satis.SatisDetaylari)
            detay.Urun?.StokEkle(detay.Adet);

        db.Satislar.Remove(satis);
        GuvenliKaydet(db.SaveChanges);
        islem.Commit();
    }

    public Satis? GetirDetayli(int id)
    {
        using var db = new PcOtomasyonContext();
        return new SatisRepository(db).GetirDetayli(id);
    }

    public List<Satis> TarihAraligi(DateTime baslangic, DateTime bitis)
    {
        if (bitis < baslangic)
            throw new DogrulamaException("Bitiş tarihi başlangıç tarihinden önce olamaz.");
        using var db = new PcOtomasyonContext();
        return new SatisRepository(db).TarihAraligi(baslangic, bitis);
    }

    /// <summary>Sepete eklemeden önce stok kontrolü için.</summary>
    public int MevcutStok(int urunId)
    {
        using var db = new PcOtomasyonContext();
        return db.Urunler.Where(u => u.Id == urunId).Select(u => u.StokMiktari).FirstOrDefault();
    }
}
