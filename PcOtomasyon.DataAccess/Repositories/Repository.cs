using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using PcOtomasyon.Entities;

namespace PcOtomasyon.DataAccess;

/// <summary>
/// IRepository arayüzünün genel uygulaması.
/// Özel sorgu gereken tablolar (Urun, Satis) bu sınıftan türeyip metotları ezer.
/// </summary>
public class Repository<T> : IRepository<T> where T : BaseEntity
{
    protected readonly PcOtomasyonContext Context;
    protected readonly DbSet<T> Tablo;

    public Repository(PcOtomasyonContext context)
    {
        Context = context;
        Tablo = context.Set<T>();
    }

    public virtual List<T> GetirHepsi() => Tablo.ToList();

    public virtual List<T> Bul(Expression<Func<T, bool>> kosul) => Tablo.Where(kosul).ToList();

    public virtual T? GetirId(int id) => Tablo.Find(id);

    public bool VarMi(Expression<Func<T, bool>> kosul) => Tablo.Any(kosul);

    public void Ekle(T varlik) => Tablo.Add(varlik);

    public void Guncelle(T varlik) => Tablo.Update(varlik);

    public void Sil(T varlik) => Tablo.Remove(varlik);

    public int Kaydet() => Context.SaveChanges();
}
