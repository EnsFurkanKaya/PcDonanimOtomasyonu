using System.Linq.Expressions;
using PcOtomasyon.Entities;

namespace PcOtomasyon.DataAccess;

/// <summary>
/// Her tablo için ortak veri işlemleri (CRUD).
/// Generic (T) olduğu için tek arayüz tüm tablolar için kullanılır.
/// </summary>
public interface IRepository<T> where T : BaseEntity
{
    List<T> GetirHepsi();
    List<T> Bul(Expression<Func<T, bool>> kosul);
    T? GetirId(int id);
    bool VarMi(Expression<Func<T, bool>> kosul);
    void Ekle(T varlik);
    void Guncelle(T varlik);
    void Sil(T varlik);
    int Kaydet();
}
