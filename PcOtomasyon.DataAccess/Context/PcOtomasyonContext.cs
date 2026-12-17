using Microsoft.EntityFrameworkCore;
using PcOtomasyon.Entities;

namespace PcOtomasyon.DataAccess;

/// <summary>
/// Veritabanı ile uygulama arasındaki köprü (Entity Framework Core).
/// Tabloları, sütun kurallarını ve ilişkileri burada tanımlarız.
/// </summary>
public class PcOtomasyonContext : DbContext
{
    public PcOtomasyonContext()
    {
    }

    public PcOtomasyonContext(DbContextOptions<PcOtomasyonContext> options) : base(options)
    {
    }

    public DbSet<Kategori> Kategoriler => Set<Kategori>();
    public DbSet<Marka> Markalar => Set<Marka>();
    public DbSet<Urun> Urunler => Set<Urun>();
    public DbSet<Islemci> Islemciler => Set<Islemci>();
    public DbSet<EkranKarti> EkranKartlari => Set<EkranKarti>();
    public DbSet<Ram> Ramler => Set<Ram>();
    public DbSet<GenelUrun> GenelUrunler => Set<GenelUrun>();
    public DbSet<Musteri> Musteriler => Set<Musteri>();
    public DbSet<Satis> Satislar => Set<Satis>();
    public DbSet<SatisDetay> SatisDetaylari => Set<SatisDetay>();
    public DbSet<SistemAnaliz> SistemAnalizleri => Set<SistemAnaliz>();
    public DbSet<Kullanici> Kullanicilar => Set<Kullanici>();

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        if (!optionsBuilder.IsConfigured)
            optionsBuilder.UseSqlServer(UygulamaAyarlari.BaglantiDizesi);
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Kategori>(e =>
        {
            e.ToTable("Kategoriler");
            e.Property(x => x.Ad).HasMaxLength(50).IsRequired();
            e.Property(x => x.Aciklama).HasMaxLength(250);
            e.HasIndex(x => x.Ad).IsUnique();
        });

        modelBuilder.Entity<Marka>(e =>
        {
            e.ToTable("Markalar");
            e.Property(x => x.Ad).HasMaxLength(50).IsRequired();
            e.HasIndex(x => x.Ad).IsUnique();
        });

        // Kalıtım: tüm ürün türleri tek tabloda, "UrunTipi" sütunu türü belirler (TPH)
        modelBuilder.Entity<Urun>(e =>
        {
            e.ToTable("Urunler");
            e.HasDiscriminator<string>("UrunTipi")
                .HasValue<Islemci>("Islemci")
                .HasValue<EkranKarti>("EkranKarti")
                .HasValue<Ram>("Ram")
                .HasValue<GenelUrun>("Genel");
            e.Property("UrunTipi").HasMaxLength(20);

            e.Property(x => x.Ad).HasMaxLength(150).IsRequired();
            e.Property(x => x.Fiyat).HasPrecision(18, 2);
            e.Property(x => x.Aciklama).HasMaxLength(500);

            // Ürünü olan kategori/marka silinemesin
            e.HasOne(x => x.Kategori).WithMany(k => k.Urunler)
                .HasForeignKey(x => x.KategoriId).OnDelete(DeleteBehavior.Restrict);
            e.HasOne(x => x.Marka).WithMany(m => m.Urunler)
                .HasForeignKey(x => x.MarkaId).OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Islemci>(e =>
        {
            e.Property(x => x.SaatHiziGhz).HasPrecision(4, 2);
            e.Property(x => x.Soket).HasMaxLength(20);
        });

        modelBuilder.Entity<Ram>(e =>
        {
            e.Property(x => x.BellekTipi).HasMaxLength(10);
        });

        modelBuilder.Entity<Musteri>(e =>
        {
            e.ToTable("Musteriler");
            e.Property(x => x.Ad).HasMaxLength(50).IsRequired();
            e.Property(x => x.Soyad).HasMaxLength(50).IsRequired();
            e.Property(x => x.Telefon).HasMaxLength(11).IsRequired();
            e.Property(x => x.Eposta).HasMaxLength(100);
            e.Property(x => x.Adres).HasMaxLength(250);
        });

        modelBuilder.Entity<Satis>(e =>
        {
            e.ToTable("Satislar");
            e.Property(x => x.ToplamTutar).HasPrecision(18, 2);
            // Satışı olan müşteri silinemesin
            e.HasOne(x => x.Musteri).WithMany(m => m.Satislar)
                .HasForeignKey(x => x.MusteriId).OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<SatisDetay>(e =>
        {
            e.ToTable("SatisDetaylari");
            e.Property(x => x.BirimFiyat).HasPrecision(18, 2);
            // Satış silinirse detayları da silinsin
            e.HasOne(x => x.Satis).WithMany(s => s.SatisDetaylari)
                .HasForeignKey(x => x.SatisId).OnDelete(DeleteBehavior.Cascade);
            // Satılmış ürün silinemesin
            e.HasOne(x => x.Urun).WithMany(u => u.SatisDetaylari)
                .HasForeignKey(x => x.UrunId).OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Kullanici>(e =>
        {
            e.ToTable("Kullanicilar");
            e.Property(x => x.KullaniciAdi).HasMaxLength(30).IsRequired();
            e.Property(x => x.AdSoyad).HasMaxLength(100).IsRequired();
            e.Property(x => x.SifreOzeti).HasMaxLength(100).IsRequired();
            e.Property(x => x.Tuz).HasMaxLength(50).IsRequired();
            e.HasIndex(x => x.KullaniciAdi).IsUnique();
        });

        modelBuilder.Entity<SistemAnaliz>(e =>
        {
            e.ToTable("SistemAnalizleri");
            e.Property(x => x.DarbogazNotu).HasMaxLength(500);
            e.HasOne(x => x.Islemci).WithMany()
                .HasForeignKey(x => x.IslemciId).OnDelete(DeleteBehavior.Restrict);
            e.HasOne(x => x.EkranKarti).WithMany()
                .HasForeignKey(x => x.EkranKartiId).OnDelete(DeleteBehavior.Restrict);
            e.HasOne(x => x.Ram).WithMany()
                .HasForeignKey(x => x.RamId).OnDelete(DeleteBehavior.Restrict);
        });
    }
}
