using PcOtomasyon.DataAccess;
using PcOtomasyon.Entities;

namespace PcOtomasyon.Business;

public class UrunServis : TemelServis<Urun>
{
    protected override IRepository<Urun> RepoOlustur(PcOtomasyonContext db) => new UrunRepository(db);

    public override void Ekle(Urun urun)
    {
        Oturum.YoneticiGerekli("Ürün eklemek");
        ArgumentNullException.ThrowIfNull(urun);
        // Kategori ve marka Id ile bağlanır; nesneleri dolu gelirse
        // veritabanına ikinci kez eklenmeye çalışılmasın diye temizlenir.
        urun.Kategori = null;
        urun.Marka = null;
        base.Ekle(urun);
    }

    public override void Guncelle(Urun urun)
    {
        Oturum.YoneticiGerekli("Ürün düzenlemek");
        ArgumentNullException.ThrowIfNull(urun);
        // Düzenleme ekranında kategori/marka değişmiş olabilir; eski nesneler
        // kayda karışmasın diye sadece Id'ler kullanılır.
        urun.Kategori = null;
        urun.Marka = null;
        base.Guncelle(urun);
    }

    protected override void KurallariKontrolEt(PcOtomasyonContext db, Urun urun, bool yeniKayit)
    {
        if (!db.Kategoriler.Any(k => k.Id == urun.KategoriId))
            throw new IsKuraliException("Lütfen geçerli bir kategori seçin.");
        if (!db.Markalar.Any(m => m.Id == urun.MarkaId))
            throw new IsKuraliException("Lütfen geçerli bir marka seçin.");
        if (db.Urunler.Any(u => u.Ad == urun.Ad && u.MarkaId == urun.MarkaId && u.Id != urun.Id))
            throw new IsKuraliException("Bu markada aynı adlı bir ürün zaten kayıtlı.");
    }

    protected override void SilmeKontrolu(PcOtomasyonContext db, Urun urun)
    {
        Oturum.YoneticiGerekli("Ürün silmek");
        if (db.SatisDetaylari.Any(d => d.UrunId == urun.Id))
            throw new IsKuraliException(
                "Bu ürün geçmiş satışlarda kullanılmış, silinemez. İsterseniz stoğunu sıfırlayabilirsiniz.");
        if (db.SistemAnalizleri.Any(a => a.IslemciId == urun.Id || a.EkranKartiId == urun.Id || a.RamId == urun.Id))
            throw new IsKuraliException("Bu ürün kayıtlı bir sistem analizinde kullanılıyor, silinemez.");
    }

    public List<Urun> KritikStoktakiler()
    {
        using var db = new PcOtomasyonContext();
        return new UrunRepository(db).KritikStoktakiler();
    }

    /// <summary>Stokta olan belirli türdeki ürünler. Örnek: GetirTure&lt;Islemci&gt;()</summary>
    public List<TUrun> GetirTure<TUrun>() where TUrun : Urun
    {
        using var db = new PcOtomasyonContext();
        return new UrunRepository(db).GetirTure<TUrun>();
    }

    // ---------------------------------------------------------------- Toplu fiyat

    public const decimal EnDusukOran = -90m;
    public const decimal EnYuksekOran = 300m;

    /// <summary>
    /// Fiyatı verilen yüzde kadar değiştirir. yuvarla: sonuç en yakın 10 TL'ye yuvarlanır
    /// (ör. 12.347 → 12.350). Sonuç hiçbir zaman 1 TL'nin altına düşmez.
    /// </summary>
    public static decimal YeniFiyatHesapla(decimal fiyat, decimal yuzde, bool yuvarla)
    {
        decimal yeni = fiyat * (1 + yuzde / 100m);
        yeni = yuvarla
            ? Math.Round(yeni / 10m, MidpointRounding.AwayFromZero) * 10m
            : Math.Round(yeni, 2, MidpointRounding.AwayFromZero);
        return Math.Max(1m, yeni);
    }

    /// <summary>
    /// Seçilen kategori ve/veya markadaki tüm ürünlerin fiyatını yüzde ile günceller (zam / indirim).
    /// Filtre verilmezse tüm ürünler etkilenir. Tek işlemde kaydedilir. Etkilenen ürün sayısını döner.
    /// </summary>
    public int TopluFiyatGuncelle(int? kategoriId, int? markaId, decimal yuzde, bool yuvarla)
    {
        Oturum.YoneticiGerekli("Toplu fiyat güncellemek");
        if (yuzde == 0)
            throw new IsKuraliException("Değişim oranı 0 olamaz.");
        if (yuzde < EnDusukOran || yuzde > EnYuksekOran)
            throw new IsKuraliException($"Değişim oranı %{EnDusukOran} ile %{EnYuksekOran} arasında olmalı.");

        using var db = new PcOtomasyonContext();
        var urunler = db.Urunler
            .Where(u => (kategoriId == null || u.KategoriId == kategoriId) && (markaId == null || u.MarkaId == markaId))
            .ToList();
        if (urunler.Count == 0)
            throw new IsKuraliException("Seçilen kategori ve markada ürün yok.");

        foreach (var urun in urunler)
            urun.Fiyat = YeniFiyatHesapla(urun.Fiyat, yuzde, yuvarla);
        GuvenliKaydet(db.SaveChanges);
        return urunler.Count;
    }

    /// <summary>Tedarikçiden mal gelince stok artırma.</summary>
    public void StokEkle(int urunId, int adet)
    {
        Oturum.YoneticiGerekli("Stok girişi yapmak");
        using var db = new PcOtomasyonContext();
        var urun = db.Urunler.Find(urunId) ?? throw new IsKuraliException("Ürün bulunamadı.");
        urun.StokEkle(adet);
        GuvenliKaydet(db.SaveChanges);
    }
}
