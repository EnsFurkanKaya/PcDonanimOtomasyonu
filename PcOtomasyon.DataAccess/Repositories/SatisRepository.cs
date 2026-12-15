using Microsoft.EntityFrameworkCore;
using PcOtomasyon.Entities;

namespace PcOtomasyon.DataAccess;

public class SatisRepository : Repository<Satis>
{
    public SatisRepository(PcOtomasyonContext context) : base(context)
    {
    }

    /// <summary>Satışları müşteri bilgisiyle, en yeniden eskiye getirir.</summary>
    public override List<Satis> GetirHepsi()
        => Tablo.Include(s => s.Musteri)
                .OrderByDescending(s => s.Tarih)
                .ToList();

    /// <summary>Bir satışı tüm kalemleri ve ürünleriyle getirir (fiş görüntüleme için).</summary>
    public Satis? GetirDetayli(int id)
        => Tablo.Include(s => s.Musteri)
                .Include(s => s.SatisDetaylari)
                    .ThenInclude(d => d.Urun)
                        .ThenInclude(u => u!.Marka)
                .FirstOrDefault(s => s.Id == id);

    public List<Satis> TarihAraligi(DateTime baslangic, DateTime bitis)
        => Tablo.Include(s => s.Musteri)
                .Where(s => s.Tarih >= baslangic.Date && s.Tarih < bitis.Date.AddDays(1))
                .OrderByDescending(s => s.Tarih)
                .ToList();
}
