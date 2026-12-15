using Microsoft.EntityFrameworkCore;
using PcOtomasyon.Entities;

namespace PcOtomasyon.DataAccess;

/// <summary>
/// Program açılırken veritabanını hazırlar: eksik migration'ları uygular,
/// veritabanı boşsa örnek verileri ekler (demo için).
/// </summary>
public static class VeritabaniHazirlayici
{
    public static void Hazirla()
    {
        using var db = new PcOtomasyonContext();
        db.Database.Migrate();

        if (!db.Kategoriler.Any())
            OrnekVerileriEkle(db);
    }

    private static void OrnekVerileriEkle(PcOtomasyonContext db)
    {
        // Kategoriler
        var katIslemci = new Kategori { Ad = "İşlemci" };
        var katEkranKarti = new Kategori { Ad = "Ekran Kartı" };
        var katRam = new Kategori { Ad = "RAM" };
        var katDepolama = new Kategori { Ad = "Depolama" };
        var katGuc = new Kategori { Ad = "Güç Kaynağı" };
        var katKasa = new Kategori { Ad = "Kasa" };
        var katMonitor = new Kategori { Ad = "Monitör" };
        db.Kategoriler.AddRange(katIslemci, katEkranKarti, katRam, katDepolama, katGuc, katKasa, katMonitor);

        // Markalar
        var intel = new Marka { Ad = "Intel" };
        var amd = new Marka { Ad = "AMD" };
        var asus = new Marka { Ad = "ASUS" };
        var msi = new Marka { Ad = "MSI" };
        var sapphire = new Marka { Ad = "Sapphire" };
        var kingston = new Marka { Ad = "Kingston" };
        var corsair = new Marka { Ad = "Corsair" };
        var gskill = new Marka { Ad = "G.Skill" };
        var samsung = new Marka { Ad = "Samsung" };
        db.Markalar.AddRange(intel, amd, asus, msi, sapphire, kingston, corsair, gskill, samsung);

        // İşlemciler (fiyatlar örnek değerdir)
        db.Urunler.AddRange(
            new Islemci { Ad = "Core i5-14400F", Marka = intel, Kategori = katIslemci, CekirdekSayisi = 10, SaatHiziGhz = 4.7m, Soket = "LGA1700", Fiyat = 6500, StokMiktari = 12 },
            new Islemci { Ad = "Core i7-14700K", Marka = intel, Kategori = katIslemci, CekirdekSayisi = 20, SaatHiziGhz = 5.6m, Soket = "LGA1700", Fiyat = 14500, StokMiktari = 4 },
            new Islemci { Ad = "Ryzen 5 7600", Marka = amd, Kategori = katIslemci, CekirdekSayisi = 6, SaatHiziGhz = 5.1m, Soket = "AM5", Fiyat = 7000, StokMiktari = 9 },
            new Islemci { Ad = "Ryzen 7 7800X3D", Marka = amd, Kategori = katIslemci, CekirdekSayisi = 8, SaatHiziGhz = 5.0m, Soket = "AM5", Fiyat = 16000, StokMiktari = 3 },
            new Islemci { Ad = "Ryzen 9 7950X", Marka = amd, Kategori = katIslemci, CekirdekSayisi = 16, SaatHiziGhz = 5.7m, Soket = "AM5", Fiyat = 21000, StokMiktari = 2 });

        // Ekran kartları (benchmark: yaklaşık 3DMark Time Spy grafik puanı)
        db.Urunler.AddRange(
            new EkranKarti { Ad = "GeForce RTX 4060 Dual", Marka = asus, Kategori = katEkranKarti, VramGb = 8, BenchmarkPuani = 10600, Fiyat = 12500, StokMiktari = 8 },
            new EkranKarti { Ad = "GeForce RTX 4060 Ti Ventus", Marka = msi, Kategori = katEkranKarti, VramGb = 8, BenchmarkPuani = 13500, Fiyat = 15500, StokMiktari = 5 },
            new EkranKarti { Ad = "GeForce RTX 4070 Super Gaming", Marka = msi, Kategori = katEkranKarti, VramGb = 12, BenchmarkPuani = 20000, Fiyat = 26000, StokMiktari = 4 },
            new EkranKarti { Ad = "Radeon RX 7800 XT Pulse", Marka = sapphire, Kategori = katEkranKarti, VramGb = 16, BenchmarkPuani = 19500, Fiyat = 22500, StokMiktari = 3 },
            new EkranKarti { Ad = "GeForce RTX 4080 Super TUF", Marka = asus, Kategori = katEkranKarti, VramGb = 16, BenchmarkPuani = 28000, Fiyat = 45000, StokMiktari = 1 });

        // RAM'ler
        db.Urunler.AddRange(
            new Ram { Ad = "Fury Beast 16GB DDR4", Marka = kingston, Kategori = katRam, KapasiteGb = 16, FrekansMhz = 3200, BellekTipi = "DDR4", Fiyat = 1500, StokMiktari = 20 },
            new Ram { Ad = "Vengeance 32GB DDR5", Marka = corsair, Kategori = katRam, KapasiteGb = 32, FrekansMhz = 6000, BellekTipi = "DDR5", Fiyat = 4200, StokMiktari = 10 },
            new Ram { Ad = "Trident Z5 64GB DDR5", Marka = gskill, Kategori = katRam, KapasiteGb = 64, FrekansMhz = 6400, BellekTipi = "DDR5", Fiyat = 9500, StokMiktari = 2 });

        // Genel ürünler (performans puanı yok)
        db.Urunler.AddRange(
            new GenelUrun { Ad = "990 Pro 1TB NVMe SSD", Marka = samsung, Kategori = katDepolama, Fiyat = 4500, StokMiktari = 15 },
            new GenelUrun { Ad = "RM750e 750W 80+ Gold", Marka = corsair, Kategori = katGuc, Fiyat = 4000, StokMiktari = 7 },
            new GenelUrun { Ad = "4000D Airflow Kasa", Marka = corsair, Kategori = katKasa, Fiyat = 3800, StokMiktari = 4 },
            new GenelUrun { Ad = "TUF Gaming 27\" 165Hz Monitör", Marka = asus, Kategori = katMonitor, Fiyat = 8500, StokMiktari = 6 });

        // Örnek müşteriler (kurgusal kişiler)
        db.Musteriler.AddRange(
            new Musteri { Ad = "Ahmet", Soyad = "Yılmaz", Telefon = "05551112233", Eposta = "ahmet@ornek.com" },
            new Musteri { Ad = "Ayşe", Soyad = "Demir", Telefon = "05552223344" },
            new Musteri { Ad = "Mehmet", Soyad = "Kaya", Telefon = "05553334455", Adres = "Ankara" });

        db.SaveChanges();
    }
}
