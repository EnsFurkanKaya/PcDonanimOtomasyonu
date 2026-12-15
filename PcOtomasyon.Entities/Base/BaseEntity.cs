namespace PcOtomasyon.Entities;

/// <summary>
/// Tüm tabloların ortak taban sınıfı.
/// Her kaydın bir Id'si ve oluşturulma tarihi olur.
/// Soyut (abstract) olduğu için tek başına nesnesi oluşturulamaz.
/// </summary>
public abstract class BaseEntity
{
    public int Id { get; set; }

    public DateTime OlusturmaTarihi { get; set; } = DateTime.Now;
}
