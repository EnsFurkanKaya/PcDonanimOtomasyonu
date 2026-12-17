using PcOtomasyon.DataAccess;
using PcOtomasyon.Entities;

namespace PcOtomasyon.Business;

public class MarkaServis : TemelServis<Marka>
{
    public override List<Marka> GetirHepsi() => base.GetirHepsi().OrderBy(m => m.Ad).ToList();

    protected override void KurallariKontrolEt(PcOtomasyonContext db, Marka marka, bool yeniKayit)
    {
        Oturum.YoneticiGerekli("Marka tanımlamak");
        if (db.Markalar.Any(m => m.Ad == marka.Ad && m.Id != marka.Id))
            throw new IsKuraliException($"'{marka.Ad}' adında bir marka zaten var.");
    }

    protected override void SilmeKontrolu(PcOtomasyonContext db, Marka marka)
    {
        Oturum.YoneticiGerekli("Marka silmek");
        if (db.Urunler.Any(u => u.MarkaId == marka.Id))
            throw new IsKuraliException("Bu markaya ait ürünler var, marka silinemez.");
    }
}
