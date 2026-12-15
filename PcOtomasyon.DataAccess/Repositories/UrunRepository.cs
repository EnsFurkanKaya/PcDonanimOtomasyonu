using Microsoft.EntityFrameworkCore;
using PcOtomasyon.Entities;

namespace PcOtomasyon.DataAccess;

public class UrunRepository : Repository<Urun>
{
    public UrunRepository(PcOtomasyonContext context) : base(context)
    {
    }

    /// <summary>Ürünleri kategori ve marka bilgileriyle birlikte getirir.</summary>
    public override List<Urun> GetirHepsi()
        => Tablo.Include(u => u.Kategori)
                .Include(u => u.Marka)
                .OrderBy(u => u.Ad)
                .ToList();

    public override Urun? GetirId(int id)
        => Tablo.Include(u => u.Kategori)
                .Include(u => u.Marka)
                .FirstOrDefault(u => u.Id == id);

    public List<Urun> KritikStoktakiler()
        => Tablo.Include(u => u.Marka)
                .Where(u => u.StokMiktari <= u.KritikStok)
                .OrderBy(u => u.StokMiktari)
                .ToList();

    /// <summary>Belirli türdeki stokta olan ürünleri getirir. Örnek: GetirTure&lt;Islemci&gt;()</summary>
    public List<TUrun> GetirTure<TUrun>() where TUrun : Urun
        => Context.Set<TUrun>()
                  .Include(u => u.Marka)
                  .Where(u => u.StokMiktari > 0)
                  .OrderBy(u => u.Fiyat)
                  .ToList();
}
