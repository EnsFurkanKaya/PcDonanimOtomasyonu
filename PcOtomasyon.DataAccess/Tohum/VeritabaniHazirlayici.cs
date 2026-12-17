using Microsoft.EntityFrameworkCore;
using PcOtomasyon.Entities;

namespace PcOtomasyon.DataAccess;

/// <summary>
/// Program açılırken veritabanını hazırlar: eksik migration'ları uygular,
/// veritabanı boşsa örnek verileri ekler (demo için).
/// Fiyatlar ve benchmark puanları yaklaşık/örnek değerlerdir.
/// </summary>
public static class VeritabaniHazirlayici
{
    public static void Hazirla()
    {
        using var db = new PcOtomasyonContext();
        db.Database.Migrate();

        if (!db.Kategoriler.Any())
            OrnekVerileriEkle(db);

        if (!db.Kullanicilar.Any())
            OrnekKullanicilariEkle(db);

        EkKataloguEkle(db);
    }

    /// <summary>
    /// Sonradan kataloğa eklenen ürünler. Her açılışta kontrol edilir, veritabanında olmayanlar eklenir;
    /// böylece mevcut veriler silinmeden katalog genişletilebilir.
    /// </summary>
    private static void EkKataloguEkle(PcOtomasyonContext db)
    {
        var ekler = new (string Kategori, string Marka, string Ad, string Aciklama, decimal Fiyat, int Stok)[]
        {
            // Üst seviye sistemler (RTX 5090 / RTX 4090 + güçlü işlemci) için yüksek watt güç kaynakları
            ("Güç Kaynağı", "MSI", "MAG A850GL 850W", "850 W, 80+ Gold, ATX 3.1", 4300, 8),
            ("Güç Kaynağı", "Corsair", "RM1000x 1000W", "1000 W, 80+ Gold, ATX 3.1", 8200, 5),
            ("Güç Kaynağı", "be quiet!", "Straight Power 12 1200W", "1200 W, 80+ Platinum, ATX 3.0", 10500, 4),
            ("Güç Kaynağı", "Corsair", "HX1200i 1200W", "1200 W, 80+ Platinum, ATX 3.1", 13500, 3),
            ("Güç Kaynağı", "MSI", "MEG Ai1300P 1300W", "1300 W, 80+ Platinum, ATX 3.0", 14500, 3),
            ("Güç Kaynağı", "Seasonic", "Prime TX-1600 1600W", "1600 W, 80+ Titanium, ATX 3.1", 22000, 2),
        };

        var kategoriler = db.Kategoriler.ToDictionary(k => k.Ad);
        var markalar = db.Markalar.ToDictionary(m => m.Ad);
        var mevcutAdlar = db.Urunler.Select(u => u.Ad).ToHashSet();
        bool eklendi = false;

        foreach (var e in ekler)
        {
            if (mevcutAdlar.Contains(e.Ad) || !kategoriler.TryGetValue(e.Kategori, out var kategori))
                continue;
            if (!markalar.TryGetValue(e.Marka, out var marka))
            {
                marka = new Marka { Ad = e.Marka };
                db.Markalar.Add(marka);
                markalar[e.Marka] = marka;
            }
            db.Urunler.Add(new GenelUrun
            {
                Ad = e.Ad, Aciklama = e.Aciklama, Kategori = kategori, Marka = marka,
                Fiyat = e.Fiyat, StokMiktari = e.Stok, KritikStok = 2
            });
            eklendi = true;
        }

        if (eklendi)
            db.SaveChanges();
    }

    /// <summary>İlk açılışta giriş yapılabilsin diye iki örnek hesap.</summary>
    private static void OrnekKullanicilariEkle(PcOtomasyonContext db)
    {
        Kullanici Hesap(string ad, string adSoyad, string sifre, KullaniciRolu rol)
        {
            var (ozet, tuz) = SifreGuvenligi.Olustur(sifre);
            return new Kullanici { KullaniciAdi = ad, AdSoyad = adSoyad, SifreOzeti = ozet, Tuz = tuz, Rol = rol };
        }

        db.Kullanicilar.AddRange(
            Hesap("admin", "Enes Furkan Kaya", "admin123", KullaniciRolu.Yonetici),
            Hesap("satis", "Satış Personeli", "satis123", KullaniciRolu.Satici));
        db.SaveChanges();
    }

    private static void OrnekVerileriEkle(PcOtomasyonContext db)
    {
        // ---------- Kategoriler ----------
        var katIslemci = new Kategori { Ad = "İşlemci" };
        var katEkranKarti = new Kategori { Ad = "Ekran Kartı" };
        var katRam = new Kategori { Ad = "RAM" };
        var katAnakart = new Kategori { Ad = "Anakart" };
        var katDepolama = new Kategori { Ad = "Depolama" };
        var katGuc = new Kategori { Ad = "Güç Kaynağı" };
        var katKasa = new Kategori { Ad = "Kasa" };
        var katSogutucu = new Kategori { Ad = "Soğutucu" };
        var katMonitor = new Kategori { Ad = "Monitör" };
        var katKlavye = new Kategori { Ad = "Klavye" };
        var katFare = new Kategori { Ad = "Fare" };
        var katKulaklik = new Kategori { Ad = "Kulaklık" };
        db.Kategoriler.AddRange(katIslemci, katEkranKarti, katRam, katAnakart, katDepolama, katGuc,
                                katKasa, katSogutucu, katMonitor, katKlavye, katFare, katKulaklik);

        // ---------- Markalar ----------
        var markalar = new Dictionary<string, Marka>();
        Marka M(string ad)
        {
            if (!markalar.TryGetValue(ad, out var marka))
            {
                marka = new Marka { Ad = ad };
                markalar[ad] = marka;
                db.Markalar.Add(marka);
            }
            return marka;
        }

        // ---------- Kısa yardımcılar (her ürünü tek satırda tanımlamak için) ----------
        var urunler = new List<Urun>();

        void Cpu(string marka, string ad, int cekirdek, decimal ghz, string soket, decimal fiyat, int stok) =>
            urunler.Add(new Islemci { Ad = ad, Marka = M(marka), Kategori = katIslemci, CekirdekSayisi = cekirdek,
                                      SaatHiziGhz = ghz, Soket = soket, Fiyat = fiyat, StokMiktari = stok, KritikStok = 2 });

        void Gpu(string marka, string ad, int vram, int benchmark, decimal fiyat, int stok) =>
            urunler.Add(new EkranKarti { Ad = ad, Marka = M(marka), Kategori = katEkranKarti, VramGb = vram,
                                         BenchmarkPuani = benchmark, Fiyat = fiyat, StokMiktari = stok, KritikStok = 2 });

        void Bellek(string marka, string ad, int gb, int mhz, string tip, decimal fiyat, int stok) =>
            urunler.Add(new Ram { Ad = ad, Marka = M(marka), Kategori = katRam, KapasiteGb = gb, FrekansMhz = mhz,
                                  BellekTipi = tip, Fiyat = fiyat, StokMiktari = stok, KritikStok = 2 });

        void Genel(Kategori kategori, string marka, string ad, string aciklama, decimal fiyat, int stok) =>
            urunler.Add(new GenelUrun { Ad = ad, Aciklama = aciklama, Marka = M(marka), Kategori = kategori,
                                        Fiyat = fiyat, StokMiktari = stok, KritikStok = 2 });

        // ---------- İşlemciler ----------
        Cpu("Intel", "Core i3-12100F", 4, 4.3m, "LGA1700", 3200, 14);
        Cpu("Intel", "Core i5-12400F", 6, 4.4m, "LGA1700", 4300, 18);
        Cpu("Intel", "Core i5-14400F", 10, 4.7m, "LGA1700", 6500, 12);
        Cpu("Intel", "Core i5-14600K", 14, 5.3m, "LGA1700", 10500, 7);
        Cpu("Intel", "Core i7-14700K", 20, 5.6m, "LGA1700", 14500, 4);
        Cpu("Intel", "Core i9-14900K", 24, 6.0m, "LGA1700", 21500, 3);
        Cpu("Intel", "Core Ultra 5 245K", 14, 5.2m, "LGA1851", 11500, 6);
        Cpu("Intel", "Core Ultra 7 265K", 20, 5.5m, "LGA1851", 15500, 5);
        Cpu("Intel", "Core Ultra 9 285K", 24, 5.7m, "LGA1851", 24500, 2);
        Cpu("AMD", "Ryzen 5 5600", 6, 4.4m, "AM4", 3600, 16);
        Cpu("AMD", "Ryzen 7 5700X3D", 8, 4.1m, "AM4", 7500, 8);
        Cpu("AMD", "Ryzen 5 7600", 6, 5.1m, "AM5", 7000, 9);
        Cpu("AMD", "Ryzen 5 9600X", 6, 5.4m, "AM5", 9000, 10);
        Cpu("AMD", "Ryzen 7 9700X", 8, 5.5m, "AM5", 12500, 6);
        Cpu("AMD", "Ryzen 7 7800X3D", 8, 5.0m, "AM5", 16000, 3);
        Cpu("AMD", "Ryzen 7 9800X3D", 8, 5.2m, "AM5", 20500, 4);
        Cpu("AMD", "Ryzen 9 9900X", 12, 5.6m, "AM5", 17500, 5);
        Cpu("AMD", "Ryzen 9 9950X", 16, 5.7m, "AM5", 25500, 2);

        // ---------- Ekran kartları (benchmark: yaklaşık 3DMark Time Spy grafik puanı) ----------
        Gpu("Sapphire", "Pulse Radeon RX 7600", 8, 11000, 10500, 9);
        Gpu("ASUS", "Dual GeForce RTX 4060", 8, 10600, 12500, 8);
        Gpu("Gigabyte", "GeForce RTX 5060 Windforce", 8, 12500, 13500, 11);
        Gpu("Intel", "Arc B580 Limited Edition", 12, 14500, 12000, 6);
        Gpu("MSI", "GeForce RTX 4060 Ti Ventus", 8, 13500, 15500, 5);
        Gpu("MSI", "GeForce RTX 5060 Ti 16G Ventus", 16, 15000, 19000, 7);
        Gpu("XFX", "Speedster QICK Radeon RX 7700 XT", 12, 17500, 18500, 4);
        Gpu("Sapphire", "Pulse Radeon RX 7800 XT", 16, 19500, 22500, 3);
        Gpu("MSI", "GeForce RTX 4070 Super Gaming", 12, 20000, 26000, 4);
        Gpu("ASUS", "Prime GeForce RTX 5070", 12, 22500, 27500, 6);
        Gpu("PowerColor", "Hellhound Radeon RX 9070", 16, 26500, 30000, 5);
        Gpu("Gigabyte", "GeForce RTX 5070 Ti Gaming OC", 16, 28000, 38000, 4);
        Gpu("ASUS", "TUF GeForce RTX 4080 Super", 16, 28000, 45000, 1);
        Gpu("Sapphire", "Nitro+ Radeon RX 9070 XT", 16, 29500, 36000, 5);
        Gpu("Sapphire", "Nitro+ Radeon RX 7900 XTX", 24, 30500, 48000, 2);
        Gpu("MSI", "GeForce RTX 5080 Gaming Trio", 16, 32500, 58000, 3);
        Gpu("ASUS", "TUF GeForce RTX 4090", 24, 36000, 85000, 1);
        Gpu("ASUS", "ROG Astral GeForce RTX 5090", 32, 48000, 125000, 2);

        // ---------- RAM ----------
        Bellek("Kingston", "Fury Beast 8GB DDR4", 8, 3200, "DDR4", 850, 25);
        Bellek("Kingston", "Fury Beast 16GB DDR4", 16, 3200, "DDR4", 1500, 20);
        Bellek("Corsair", "Vengeance LPX 16GB (2x8) DDR4", 16, 3600, "DDR4", 1700, 15);
        Bellek("G.Skill", "Ripjaws V 32GB (2x16) DDR4", 32, 3600, "DDR4", 2900, 9);
        Bellek("Kingston", "Fury Beast 32GB (2x16) DDR5", 32, 5600, "DDR5", 3700, 12);
        Bellek("Corsair", "Vengeance RGB 32GB (2x16) DDR5", 32, 6000, "DDR5", 4200, 10);
        Bellek("TeamGroup", "T-Force Delta 32GB (2x16) DDR5", 32, 7200, "DDR5", 5200, 6);
        Bellek("Crucial", "Pro 48GB (2x24) DDR5", 48, 5600, "DDR5", 5600, 5);
        Bellek("G.Skill", "Trident Z5 RGB 64GB (2x32) DDR5", 64, 6400, "DDR5", 9500, 2);

        // ---------- Anakartlar ----------
        Genel(katAnakart, "MSI", "PRO B760M-A WiFi", "LGA1700, DDR5, mATX", 5800, 8);
        Genel(katAnakart, "ASUS", "ROG Strix Z790-E Gaming WiFi", "LGA1700, DDR5, ATX", 17500, 3);
        Genel(katAnakart, "Gigabyte", "Z890 Aorus Elite WiFi7", "LGA1851, DDR5, ATX", 13500, 4);
        Genel(katAnakart, "MSI", "MAG B550 Tomahawk", "AM4, DDR4, ATX", 5200, 7);
        Genel(katAnakart, "ASUS", "TUF Gaming B650-Plus WiFi", "AM5, DDR5, ATX", 7800, 9);
        Genel(katAnakart, "Gigabyte", "X870 Aorus Elite WiFi7", "AM5, DDR5, ATX", 12500, 4);

        // ---------- Depolama ----------
        Genel(katDepolama, "Kingston", "NV3 1TB NVMe SSD", "PCIe 4.0, 6000 MB/s okuma", 2300, 20);
        Genel(katDepolama, "Samsung", "990 Pro 1TB NVMe SSD", "PCIe 4.0, 7450 MB/s okuma", 4500, 15);
        Genel(katDepolama, "Samsung", "990 Pro 2TB NVMe SSD", "PCIe 4.0, 7450 MB/s okuma", 7800, 8);
        Genel(katDepolama, "WD", "Black SN850X 1TB NVMe SSD", "PCIe 4.0, 7300 MB/s okuma", 4200, 10);
        Genel(katDepolama, "Crucial", "P3 Plus 2TB NVMe SSD", "PCIe 4.0, 5000 MB/s okuma", 4800, 9);
        Genel(katDepolama, "Seagate", "Barracuda 2TB HDD", "7200 RPM, SATA", 2400, 12);

        // ---------- Güç kaynakları ----------
        Genel(katGuc, "MSI", "MAG A650BN 650W", "650 W, 80+ Bronze", 2100, 14);
        Genel(katGuc, "be quiet!", "Pure Power 12 M 750W", "750 W, 80+ Gold, modüler", 4100, 8);
        Genel(katGuc, "Corsair", "RM750e 750W", "750 W, 80+ Gold, tam modüler", 4000, 7);
        Genel(katGuc, "Corsair", "RM850x 850W", "850 W, 80+ Gold, ATX 3.1", 5600, 6);
        Genel(katGuc, "Seasonic", "Focus GX-1000 1000W", "1000 W, 80+ Gold, ATX 3.0", 7900, 3);

        // ---------- Kasalar ----------
        Genel(katKasa, "Cooler Master", "MasterBox Q300L", "mATX, mini kasa", 1800, 10);
        Genel(katKasa, "Corsair", "4000D Airflow", "ATX, cam yan panel", 3800, 4);
        Genel(katKasa, "NZXT", "H5 Flow", "ATX, cam yan panel", 4300, 6);
        Genel(katKasa, "Lian Li", "O11 Dynamic EVO", "ATX, çift cam panel", 7200, 3);

        // ---------- Soğutucular ----------
        Genel(katSogutucu, "Cooler Master", "Hyper 212 Black", "Hava soğutma, 120 mm", 1300, 15);
        Genel(katSogutucu, "be quiet!", "Pure Rock 2", "Hava soğutma, 120 mm", 1700, 9);
        Genel(katSogutucu, "Noctua", "NH-D15 chromax.black", "Hava soğutma, çift kule", 5200, 4);
        Genel(katSogutucu, "NZXT", "Kraken 240", "Sıvı soğutma, 240 mm", 4600, 5);
        Genel(katSogutucu, "Arctic", "Liquid Freezer III 360", "Sıvı soğutma, 360 mm", 4400, 6);

        // ---------- Monitörler ----------
        Genel(katMonitor, "LG", "UltraGear 24GN60R 24\"", "1080p, 144 Hz IPS", 4500, 9);
        Genel(katMonitor, "ASUS", "TUF Gaming VG27AQ 27\"", "1440p, 165 Hz IPS", 8500, 6);
        Genel(katMonitor, "Samsung", "Odyssey G5 27\"", "1440p, 165 Hz VA, kavisli", 7900, 5);
        Genel(katMonitor, "Dell", "S2722QC 27\"", "4K, 60 Hz IPS, USB-C", 10500, 3);
        Genel(katMonitor, "LG", "UltraGear OLED 27GS95QE 27\"", "1440p, 240 Hz OLED", 26000, 2);

        // ---------- Klavye ve fare ----------
        Genel(katKlavye, "HyperX", "Alloy Origins Core", "Mekanik, TKL, RGB", 2600, 8);
        Genel(katKlavye, "Logitech", "G Pro X TKL", "Mekanik, kablosuz, TKL", 6200, 4);
        Genel(katKlavye, "Razer", "BlackWidow V4", "Mekanik, tam boy, RGB", 5400, 5);
        Genel(katFare, "Logitech", "G305 Lightspeed", "Kablosuz, 12000 DPI", 1300, 18);
        Genel(katFare, "Logitech", "G502 X", "Kablolu, 25600 DPI", 2400, 10);
        Genel(katFare, "Razer", "DeathAdder V3", "Kablolu, 30000 DPI, 59 g", 2900, 7);

        // ---------- Ek ürünler (geniş katalog) ----------
        Cpu("Intel", "Core i5-13400F", 10, 4.6m, "LGA1700", 5600, 11);
        Cpu("Intel", "Core i5-14500", 14, 5.0m, "LGA1700", 8800, 7);
        Cpu("Intel", "Core i7-13700K", 16, 5.4m, "LGA1700", 12500, 5);
        Cpu("Intel", "Core i7-14700F", 20, 5.4m, "LGA1700", 13200, 6);
        Cpu("Intel", "Core i9-13900K", 24, 5.8m, "LGA1700", 18500, 3);
        Cpu("Intel", "Core Ultra 5 225F", 10, 4.9m, "LGA1851", 7600, 8);
        Cpu("AMD", "Ryzen 5 5600X", 6, 4.6m, "AM4", 4200, 12);
        Cpu("AMD", "Ryzen 7 5800X3D", 8, 4.5m, "AM4", 9500, 4);
        Cpu("AMD", "Ryzen 5 8600G", 6, 5.0m, "AM5", 7800, 9);
        Cpu("AMD", "Ryzen 7 8700G", 8, 5.1m, "AM5", 10800, 6);
        Cpu("AMD", "Ryzen 9 7900X3D", 12, 5.6m, "AM5", 19000, 3);
        Cpu("AMD", "Ryzen 9 9950X3D", 16, 5.7m, "AM5", 30500, 2);

        Gpu("MSI", "GeForce RTX 3060 Ventus 2X 12G", 12, 8800, 10000, 10);
        Gpu("Intel", "Arc A750 Limited Edition", 8, 13000, 8500, 6);
        Gpu("ASUS", "Dual Radeon RX 7600 XT OC", 16, 11500, 13500, 7);
        Gpu("Gigabyte", "GeForce RTX 5060 Ti 8G Eagle", 8, 14500, 16000, 8);
        Gpu("Sapphire", "Pulse Radeon RX 9060 XT 16GB", 16, 15500, 17500, 9);
        Gpu("Gigabyte", "GeForce RTX 4070 Windforce", 12, 17800, 23500, 5);
        Gpu("Sapphire", "Pulse Radeon RX 7900 GRE", 16, 21500, 26500, 4);
        Gpu("MSI", "GeForce RTX 4070 Ti Super Ventus", 16, 24000, 35000, 3);
        Gpu("XFX", "Speedster MERC Radeon RX 7900 XT", 20, 26500, 39000, 3);
        Gpu("ASUS", "TUF GeForce RTX 5070 Ti", 16, 28000, 41000, 3);

        Bellek("Crucial", "16GB DDR4 3200", 16, 3200, "DDR4", 1400, 18);
        Bellek("Kingston", "Fury Beast 16GB DDR5", 16, 5200, "DDR5", 2100, 15);
        Bellek("G.Skill", "Flare X5 32GB (2x16) DDR5", 32, 6000, "DDR5", 4300, 8);
        Bellek("Kingston", "Fury Renegade 32GB (2x16) DDR5", 32, 6400, "DDR5", 4900, 6);
        Bellek("Corsair", "Vengeance 64GB (2x32) DDR5", 64, 5600, "DDR5", 7900, 4);

        Genel(katAnakart, "ASUS", "Prime B760M-K D4", "LGA1700, DDR4, mATX", 3900, 10);
        Genel(katAnakart, "MSI", "MAG Z790 Tomahawk WiFi", "LGA1700, DDR5, ATX", 11500, 4);
        Genel(katAnakart, "ASUS", "TUF Gaming B860-Plus WiFi", "LGA1851, DDR5, ATX", 8900, 5);
        Genel(katAnakart, "ASRock", "B550M Pro4", "AM4, DDR4, mATX", 3600, 9);
        Genel(katAnakart, "Gigabyte", "B650M DS3H", "AM5, DDR5, mATX", 5200, 8);
        Genel(katAnakart, "MSI", "B650 Gaming Plus WiFi", "AM5, DDR5, ATX", 6400, 7);

        Genel(katDepolama, "Samsung", "870 EVO 1TB SATA SSD", "SATA, 560 MB/s okuma", 3300, 12);
        Genel(katDepolama, "WD", "Blue SN580 1TB NVMe SSD", "PCIe 4.0, 4150 MB/s okuma", 2600, 14);
        Genel(katDepolama, "Kingston", "KC3000 2TB NVMe SSD", "PCIe 4.0, 7000 MB/s okuma", 6900, 6);
        Genel(katDepolama, "Samsung", "990 EVO Plus 4TB NVMe SSD", "PCIe 4.0/5.0, 7250 MB/s okuma", 12500, 3);
        Genel(katDepolama, "WD", "Red Plus 4TB HDD", "5400 RPM, NAS", 5200, 5);

        Genel(katGuc, "Corsair", "CX650 650W", "650 W, 80+ Bronze", 2300, 12);
        Genel(katGuc, "MSI", "MPG A1000G 1000W", "1000 W, 80+ Gold, ATX 3.0", 7200, 4);
        Genel(katGuc, "be quiet!", "Dark Power 13 1000W", "1000 W, 80+ Titanium", 11500, 2);

        Genel(katKasa, "Fractal Design", "North", "ATX, ahşap ön panel", 6800, 4);
        Genel(katKasa, "Phanteks", "XT Pro", "ATX, cam yan panel", 3300, 7);
        Genel(katKasa, "Montech", "Air 903 Max", "E-ATX, yüksek hava akışı", 3600, 6);

        Genel(katSogutucu, "DeepCool", "AK620", "Hava soğutma, çift kule", 2700, 8);
        Genel(katSogutucu, "Thermalright", "Peerless Assassin 120 SE", "Hava soğutma, çift kule", 1900, 11);
        Genel(katSogutucu, "Corsair", "iCUE H150i Elite 360", "Sıvı soğutma, 360 mm", 7400, 3);

        Genel(katMonitor, "AOC", "24G4X 24\"", "1080p, 180 Hz IPS", 4200, 10);
        Genel(katMonitor, "MSI", "MAG 274QRF 27\"", "1440p, 180 Hz Rapid IPS", 9200, 5);
        Genel(katMonitor, "ASUS", "ROG Swift PG27AQDM 27\"", "1440p, 240 Hz OLED", 29500, 2);
        Genel(katMonitor, "Samsung", "Odyssey G9 49\"", "5120x1440, 240 Hz, süper geniş", 42000, 2);

        Genel(katKlavye, "Logitech", "G213 Prodigy", "Membran, RGB", 1500, 14);
        Genel(katKlavye, "Corsair", "K70 RGB Pro", "Mekanik, tam boy", 5800, 5);
        Genel(katKlavye, "Keychron", "K8 Pro", "Mekanik, kablosuz, TKL", 4300, 6);

        Genel(katFare, "Razer", "Viper V3 Pro", "Kablosuz, 35000 DPI, 54 g", 6500, 4);
        Genel(katFare, "SteelSeries", "Rival 3", "Kablolu, 8500 DPI", 1100, 15);
        Genel(katFare, "Corsair", "Harpoon RGB Wireless", "Kablosuz, 10000 DPI", 1600, 9);

        Genel(katKulaklik, "HyperX", "Cloud III", "Kablolu, 7.1 surround", 3400, 9);
        Genel(katKulaklik, "Logitech", "G Pro X 2 Lightspeed", "Kablosuz, 50 mm grafen sürücü", 9500, 3);
        Genel(katKulaklik, "SteelSeries", "Arctis Nova 7", "Kablosuz, Bluetooth", 7200, 5);
        Genel(katKulaklik, "Razer", "BlackShark V2 X", "Kablolu, hafif", 1700, 12);

        db.Urunler.AddRange(urunler);

        // ---------- Örnek müşteriler (kurgusal kişiler) ----------
        var musteriler = new[]
        {
            new Musteri { Ad = "Ahmet", Soyad = "Yılmaz", Telefon = "05551112233", Eposta = "ahmet@ornek.com" },
            new Musteri { Ad = "Ayşe", Soyad = "Demir", Telefon = "05552223344" },
            new Musteri { Ad = "Mehmet", Soyad = "Kaya", Telefon = "05553334455", Adres = "Ankara" },
            new Musteri { Ad = "Zeynep", Soyad = "Çelik", Telefon = "05554445566", Eposta = "zeynep@ornek.com" },
            new Musteri { Ad = "Can", Soyad = "Öztürk", Telefon = "05555556677", Adres = "İstanbul" },
            new Musteri { Ad = "Elif", Soyad = "Arslan", Telefon = "05556667788", Eposta = "elif@ornek.com" },
            new Musteri { Ad = "Burak", Soyad = "Şahin", Telefon = "05557778899", Adres = "İzmir" },
            new Musteri { Ad = "Selin", Soyad = "Aydın", Telefon = "05558889900" },
            new Musteri { Ad = "Emre", Soyad = "Koç", Telefon = "05559990011", Eposta = "emre@ornek.com" },
            new Musteri { Ad = "Deniz", Soyad = "Yıldız", Telefon = "05550001122", Adres = "Bursa" }
        };
        db.Musteriler.AddRange(musteriler);

        OrnekSatislariEkle(db, urunler, musteriler);

        db.SaveChanges();
    }

    /// <summary>
    /// Gösterge panelindeki grafikler boş görünmesin diye son 6 aya yayılmış örnek satışlar.
    /// Sabit tohum (42) kullanıldığı için her kurulumda aynı veriler oluşur.
    /// Bunlar geçmiş satış kaydıdır; stoklar zaten güncel değerlerle girildiği için stoktan düşülmez.
    /// </summary>
    private static void OrnekSatislariEkle(PcOtomasyonContext db, List<Urun> urunler, Musteri[] musteriler)
    {
        var rastgele = new Random(42);

        for (int i = 0; i < 120; i++)
        {
            // İlk 4 satış bugüne (şu andan önceki saatlere), diğerleri son 175 güne dağılır
            var tarih = i < 4
                ? DateTime.Now.AddMinutes(-rastgele.Next(15, 200))
                : DateTime.Today.AddDays(-rastgele.Next(1, 175))
                                .AddHours(rastgele.Next(10, 20))
                                .AddMinutes(rastgele.Next(0, 60));

            var satis = new Satis
            {
                Musteri = musteriler[rastgele.Next(musteriler.Length)],
                Tarih = tarih,
                OdemeTipi = (OdemeTipi)rastgele.Next(1, 4)
            };

            int kalemSayisi = rastgele.Next(1, 5);
            foreach (var urun in urunler.OrderBy(_ => rastgele.Next()).Take(kalemSayisi))
                satis.UrunEkle(urun, rastgele.Next(1, 3));

            db.Satislar.Add(satis);
        }
    }
}
