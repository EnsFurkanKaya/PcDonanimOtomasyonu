using PcOtomasyon.DataAccess;
using PcOtomasyon.Entities;

namespace PcOtomasyon.Business;

public class KategoriServis : TemelServis<Kategori>
{
    public override List<Kategori> GetirHepsi() => base.GetirHepsi().OrderBy(k => k.Ad).ToList();

    protected override void KurallariKontrolEt(PcOtomasyonContext db, Kategori kategori, bool yeniKayit)
    {
        Oturum.YoneticiGerekli("Kategori tanımlamak");
        if (db.Kategoriler.Any(k => k.Ad == kategori.Ad && k.Id != kategori.Id))
            throw new IsKuraliException($"'{kategori.Ad}' adında bir kategori zaten var.");
    }

    protected override void SilmeKontrolu(PcOtomasyonContext db, Kategori kategori)
    {
        Oturum.YoneticiGerekli("Kategori silmek");
        if (db.Urunler.Any(u => u.KategoriId == kategori.Id))
            throw new IsKuraliException(
                "Bu kategoriye ait ürünler var. Önce ürünleri silin ya da başka kategoriye taşıyın.");
    }
}
