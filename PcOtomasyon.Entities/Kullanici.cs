using System.ComponentModel.DataAnnotations.Schema;
using System.Text.RegularExpressions;

namespace PcOtomasyon.Entities;

/// <summary>
/// Programa giriş yapan personel. Şifre açık olarak tutulmaz; sadece tuzlanmış
/// PBKDF2 özeti (hash) saklanır, böylece veritabanını gören biri şifreyi okuyamaz.
/// </summary>
public class Kullanici : BaseEntity
{
    private string _kullaniciAdi = string.Empty;
    private string _adSoyad = string.Empty;

    /// <summary>3-30 karakter; harf, rakam, nokta ve alt çizgi. Küçük harfe çevrilerek saklanır.</summary>
    public string KullaniciAdi
    {
        get => _kullaniciAdi;
        set
        {
            string temiz = (value ?? string.Empty).Trim().ToLowerInvariant();
            if (!Regex.IsMatch(temiz, @"^[a-z0-9._]{3,30}$"))
                throw new DogrulamaException("Kullanıcı adı 3-30 karakter olmalı; harf, rakam, nokta ve alt çizgi içerebilir.");
            _kullaniciAdi = temiz;
        }
    }

    public string AdSoyad
    {
        get => _adSoyad;
        set
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new DogrulamaException("Ad soyad boş olamaz.");
            _adSoyad = value.Trim();
        }
    }

    /// <summary>Şifrenin PBKDF2-SHA256 özeti (Base64).</summary>
    public string SifreOzeti { get; set; } = string.Empty;

    /// <summary>Özet hesaplanırken kullanılan rastgele tuz (Base64).</summary>
    public string Tuz { get; set; } = string.Empty;

    public KullaniciRolu Rol { get; set; } = KullaniciRolu.Satici;

    public bool Aktif { get; set; } = true;

    public DateTime? SonGiris { get; set; }

    [NotMapped]
    public string RolAdi => Rol == KullaniciRolu.Yonetici ? "Yönetici" : "Satış Personeli";

    public override string ToString() => AdSoyad;
}
