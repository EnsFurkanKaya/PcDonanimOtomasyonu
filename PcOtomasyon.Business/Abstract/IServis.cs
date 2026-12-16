using PcOtomasyon.Entities;

namespace PcOtomasyon.Business;

/// <summary>
/// Arayüzün kullandığı ortak servis işlemleri.
/// Formlar doğrudan veritabanına değil, bu servislere erişir.
/// </summary>
public interface IServis<T> where T : BaseEntity
{
    List<T> GetirHepsi();
    T? GetirId(int id);
    void Ekle(T varlik);
    void Guncelle(T varlik);
    void Sil(int id);
}
