using Microsoft.EntityFrameworkCore;
using PcOtomasyon.DataAccess;
using PcOtomasyon.Entities;

namespace PcOtomasyon.Business;

/// <summary>
/// Tüm servislerin soyut taban sınıfı. CRUD işlemlerini bir kez yazar,
/// alt sınıflar sadece kendi kurallarını (KurallariKontrolEt, SilmeKontrolu) ezer.
/// Her işlem kendi veritabanı bağlantısını açıp kapatır (masaüstü uygulamada en güvenli yol).
/// </summary>
public abstract class TemelServis<T> : IServis<T> where T : BaseEntity
{
    /// <summary>Alt sınıflar özel repository kullanmak için bu metodu ezer.</summary>
    protected virtual IRepository<T> RepoOlustur(PcOtomasyonContext db) => new Repository<T>(db);

    public virtual List<T> GetirHepsi()
    {
        using var db = new PcOtomasyonContext();
        return RepoOlustur(db).GetirHepsi();
    }

    public virtual T? GetirId(int id)
    {
        using var db = new PcOtomasyonContext();
        return RepoOlustur(db).GetirId(id);
    }

    public virtual void Ekle(T varlik)
    {
        ArgumentNullException.ThrowIfNull(varlik);
        using var db = new PcOtomasyonContext();
        var repo = RepoOlustur(db);
        KurallariKontrolEt(db, varlik, yeniKayit: true);
        repo.Ekle(varlik);
        GuvenliKaydet(repo.Kaydet);
    }

    public virtual void Guncelle(T varlik)
    {
        ArgumentNullException.ThrowIfNull(varlik);
        using var db = new PcOtomasyonContext();
        var repo = RepoOlustur(db);
        if (!repo.VarMi(x => x.Id == varlik.Id))
            throw new IsKuraliException("Güncellenecek kayıt bulunamadı.");
        KurallariKontrolEt(db, varlik, yeniKayit: false);
        repo.Guncelle(varlik);
        GuvenliKaydet(repo.Kaydet);
    }

    public virtual void Sil(int id)
    {
        using var db = new PcOtomasyonContext();
        var repo = RepoOlustur(db);
        var varlik = repo.GetirId(id) ?? throw new IsKuraliException("Silinecek kayıt bulunamadı.");
        SilmeKontrolu(db, varlik);
        repo.Sil(varlik);
        GuvenliKaydet(repo.Kaydet);
    }

    /// <summary>Ekleme ve güncellemeden önce çalışır. Kural ihlalinde IsKuraliException fırlatır.</summary>
    protected virtual void KurallariKontrolEt(PcOtomasyonContext db, T varlik, bool yeniKayit)
    {
    }

    /// <summary>Silmeden önce çalışır. Kayıt silinemiyorsa IsKuraliException fırlatır.</summary>
    protected virtual void SilmeKontrolu(PcOtomasyonContext db, T varlik)
    {
    }

    /// <summary>Veritabanı hatalarını kullanıcıya gösterilebilir bir mesaja çevirir.</summary>
    protected static void GuvenliKaydet(Func<int> kaydet)
    {
        try
        {
            kaydet();
        }
        catch (DbUpdateException ex)
        {
            throw new IsKuraliException(
                "Kayıt veritabanına yazılamadı: " + (ex.InnerException?.Message ?? ex.Message));
        }
    }
}
