using PcOtomasyon.DataAccess;
using PcOtomasyon.Entities;

namespace PcOtomasyon.Business;

public class MusteriServis : TemelServis<Musteri>
{
    public override List<Musteri> GetirHepsi()
        => base.GetirHepsi().OrderBy(m => m.Ad).ThenBy(m => m.Soyad).ToList();

    protected override void KurallariKontrolEt(PcOtomasyonContext db, Musteri musteri, bool yeniKayit)
    {
        if (db.Musteriler.Any(m => m.Telefon == musteri.Telefon && m.Id != musteri.Id))
            throw new IsKuraliException("Bu telefon numarasıyla kayıtlı başka bir müşteri var.");
    }

    protected override void SilmeKontrolu(PcOtomasyonContext db, Musteri musteri)
    {
        Oturum.YoneticiGerekli("Müşteri silmek");
        if (db.Satislar.Any(s => s.MusteriId == musteri.Id))
            throw new IsKuraliException("Bu müşterinin satış kayıtları var, silinemez.");
    }
}
