using PcOtomasyon.DataAccess;
using PcOtomasyon.Entities;

namespace PcOtomasyon.Business;

/// <summary>Programı kullanan personelin oturum bilgisi ve yetki kontrolü.</summary>
public static class Oturum
{
    public static Kullanici? Aktif { get; internal set; }

    /// <summary>Oturum yoksa (ör. ilk kurulum, örnek veri) kısıtlama uygulanmaz.</summary>
    public static bool YoneticiMi => Aktif is null || Aktif.Rol == KullaniciRolu.Yonetici;

    /// <summary>
    /// Yönetici olmayan kullanıcı bu işlemi yapmaya çalışırsa hata fırlatır.
    /// Arayüzde düğmeler gizlense de asıl koruma burada, iş katmanındadır.
    /// </summary>
    public static void YoneticiGerekli(string islem)
    {
        if (!YoneticiMi)
            throw new IsKuraliException($"{islem} için yönetici yetkisi gerekir.");
    }
}

public class KullaniciServis
{
    private const int EnKisaSifre = 6;

    // Kullanıcı bulunamasa da aynı sürede cevap verilsin diye kullanılan sahte özet
    private static readonly (string Ozet, string Tuz) SahteOzet = SifreGuvenligi.Olustur("sahte-sifre");

    // ---------------------------------------------------------------- Oturum

    /// <summary>
    /// Kullanıcı adı ve şifreyi doğrular, başarılıysa oturumu açar.
    /// Hangi bilginin yanlış olduğu bilerek söylenmez (güvenlik).
    /// </summary>
    public Kullanici GirisYap(string kullaniciAdi, string sifre)
    {
        string ad = (kullaniciAdi ?? string.Empty).Trim().ToLowerInvariant();
        using var db = new PcOtomasyonContext();
        var kullanici = db.Kullanicilar.FirstOrDefault(k => k.KullaniciAdi == ad);

        bool dogru = false;
        if (kullanici is null)
            SifreGuvenligi.Dogrula(sifre, SahteOzet.Ozet, SahteOzet.Tuz);   // sadece süreyi eşitlemek için
        else
            dogru = SifreGuvenligi.Dogrula(sifre, kullanici.SifreOzeti, kullanici.Tuz);

        if (kullanici is null || !dogru)
            throw new IsKuraliException("Kullanıcı adı veya şifre hatalı.");
        if (!kullanici.Aktif)
            throw new IsKuraliException(OnayBekliyor(kullanici)
                ? "Hesabınız henüz yönetici tarafından onaylanmadı."
                : "Bu hesap pasif durumda. Yöneticinize başvurun.");

        kullanici.SonGiris = DateTime.Now;
        db.SaveChanges();

        Oturum.Aktif = kullanici;
        return kullanici;
    }

    public void OturumuKapat() => Oturum.Aktif = null;

    /// <summary>Kendi kaydolup hiç giriş yapmamış ve henüz aktif edilmemiş hesap.</summary>
    public static bool OnayBekliyor(Kullanici kullanici) => !kullanici.Aktif && kullanici.SonGiris is null;

    /// <summary>
    /// Giriş ekranından kayıt. Hesap her zaman "Satış Personeli" rolüyle ve pasif açılır;
    /// yönetici Kullanıcılar ekranından onaylayınca giriş yapılabilir.
    /// </summary>
    public void KayitOl(string adSoyad, string kullaniciAdi, string sifre)
    {
        SifreKurali(sifre);
        var kullanici = new Kullanici
        {
            AdSoyad = adSoyad,
            KullaniciAdi = kullaniciAdi,
            Rol = KullaniciRolu.Satici,
            Aktif = false
        };

        using var db = new PcOtomasyonContext();
        if (db.Kullanicilar.Any(k => k.KullaniciAdi == kullanici.KullaniciAdi))
            throw new IsKuraliException($"'{kullanici.KullaniciAdi}' kullanıcı adı zaten alınmış.");

        (kullanici.SifreOzeti, kullanici.Tuz) = SifreGuvenligi.Olustur(sifre);
        db.Kullanicilar.Add(kullanici);
        db.SaveChanges();
    }

    /// <summary>Yönetici onayı bekleyen hesap sayısı (yönetici değilse 0).</summary>
    public int OnayBekleyenSayisi()
    {
        if (Oturum.Aktif is null || !Oturum.YoneticiMi)
            return 0;
        using var db = new PcOtomasyonContext();
        return db.Kullanicilar.Count(k => !k.Aktif && k.SonGiris == null);
    }

    // ---------------------------------------------------------------- Yönetim (sadece yönetici)

    public List<Kullanici> GetirHepsi()
    {
        Oturum.YoneticiGerekli("Kullanıcıları görüntülemek");
        using var db = new PcOtomasyonContext();
        return db.Kullanicilar
            .OrderByDescending(k => !k.Aktif && k.SonGiris == null)   // onay bekleyenler en üstte
            .ThenBy(k => k.Rol).ThenBy(k => k.AdSoyad).ToList();
    }

    public void Ekle(Kullanici kullanici, string sifre)
    {
        ArgumentNullException.ThrowIfNull(kullanici);
        Oturum.YoneticiGerekli("Kullanıcı eklemek");
        SifreKurali(sifre);

        using var db = new PcOtomasyonContext();
        if (db.Kullanicilar.Any(k => k.KullaniciAdi == kullanici.KullaniciAdi))
            throw new IsKuraliException($"'{kullanici.KullaniciAdi}' kullanıcı adı zaten alınmış.");

        (kullanici.SifreOzeti, kullanici.Tuz) = SifreGuvenligi.Olustur(sifre);
        kullanici.SonGiris = null;
        db.Kullanicilar.Add(kullanici);
        db.SaveChanges();
    }

    /// <param name="yeniSifre">Boş bırakılırsa şifre değişmez.</param>
    public void Guncelle(Kullanici kullanici, string? yeniSifre)
    {
        ArgumentNullException.ThrowIfNull(kullanici);
        Oturum.YoneticiGerekli("Kullanıcı düzenlemek");

        using var db = new PcOtomasyonContext();
        var kayit = db.Kullanicilar.FirstOrDefault(k => k.Id == kullanici.Id)
                    ?? throw new IsKuraliException("Düzenlenecek kullanıcı bulunamadı.");
        if (db.Kullanicilar.Any(k => k.KullaniciAdi == kullanici.KullaniciAdi && k.Id != kullanici.Id))
            throw new IsKuraliException($"'{kullanici.KullaniciAdi}' kullanıcı adı zaten alınmış.");

        bool yoneticilikBitiyor = kayit.Rol == KullaniciRolu.Yonetici && kayit.Aktif &&
                                  (kullanici.Rol != KullaniciRolu.Yonetici || !kullanici.Aktif);
        if (yoneticilikBitiyor)
        {
            if (kayit.Id == Oturum.Aktif?.Id)
                throw new IsKuraliException("Kendi yönetici yetkinizi kaldıramaz ya da kendinizi pasif yapamazsınız.");
            SonYoneticiKontrolu(db, kayit.Id);
        }

        kayit.KullaniciAdi = kullanici.KullaniciAdi;
        kayit.AdSoyad = kullanici.AdSoyad;
        kayit.Rol = kullanici.Rol;
        kayit.Aktif = kullanici.Aktif;
        if (!string.IsNullOrEmpty(yeniSifre))
        {
            SifreKurali(yeniSifre);
            (kayit.SifreOzeti, kayit.Tuz) = SifreGuvenligi.Olustur(yeniSifre);
        }
        db.SaveChanges();

        if (kayit.Id == Oturum.Aktif?.Id)
            Oturum.Aktif = kayit;
    }

    /// <summary>Hesabı pasif yapar ya da tekrar aktifleştirir. Pasif hesap giriş yapamaz.</summary>
    public bool AktiflikDegistir(int id)
    {
        Oturum.YoneticiGerekli("Kullanıcı durumunu değiştirmek");
        using var db = new PcOtomasyonContext();
        var kayit = db.Kullanicilar.FirstOrDefault(k => k.Id == id)
                    ?? throw new IsKuraliException("Kullanıcı bulunamadı.");
        if (kayit.Aktif)
        {
            if (kayit.Id == Oturum.Aktif?.Id)
                throw new IsKuraliException("Kendi hesabınızı pasif yapamazsınız.");
            if (kayit.Rol == KullaniciRolu.Yonetici)
                SonYoneticiKontrolu(db, kayit.Id);
        }
        kayit.Aktif = !kayit.Aktif;
        db.SaveChanges();
        return kayit.Aktif;
    }

    public void Sil(int id)
    {
        Oturum.YoneticiGerekli("Kullanıcı silmek");
        using var db = new PcOtomasyonContext();
        var kayit = db.Kullanicilar.FirstOrDefault(k => k.Id == id)
                    ?? throw new IsKuraliException("Silinecek kullanıcı bulunamadı.");
        if (kayit.Id == Oturum.Aktif?.Id)
            throw new IsKuraliException("Kendi hesabınızı silemezsiniz.");
        if (kayit.Rol == KullaniciRolu.Yonetici && kayit.Aktif)
            SonYoneticiKontrolu(db, kayit.Id);
        db.Kullanicilar.Remove(kayit);
        db.SaveChanges();
    }

    private static void SonYoneticiKontrolu(PcOtomasyonContext db, int ayrilanId)
    {
        if (!db.Kullanicilar.Any(k => k.Id != ayrilanId && k.Aktif && k.Rol == KullaniciRolu.Yonetici))
            throw new IsKuraliException("Sistemde en az bir aktif yönetici kalmalı.");
    }

    private static void SifreKurali(string? sifre)
    {
        if (string.IsNullOrEmpty(sifre) || sifre.Length < EnKisaSifre)
            throw new IsKuraliException($"Şifre en az {EnKisaSifre} karakter olmalı.");
        if (sifre.Contains(' '))
            throw new IsKuraliException("Şifre boşluk içeremez.");
    }
}
