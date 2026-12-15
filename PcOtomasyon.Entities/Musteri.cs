using System.ComponentModel.DataAnnotations.Schema;
using System.Text.RegularExpressions;

namespace PcOtomasyon.Entities;

public class Musteri : BaseEntity
{
    private string _ad = string.Empty;
    private string _soyad = string.Empty;
    private string _telefon = string.Empty;
    private string? _eposta;

    public string Ad
    {
        get => _ad;
        set
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new DogrulamaException("Müşteri adı boş olamaz.");
            _ad = value.Trim();
        }
    }

    public string Soyad
    {
        get => _soyad;
        set
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new DogrulamaException("Müşteri soyadı boş olamaz.");
            _soyad = value.Trim();
        }
    }

    /// <summary>Sadece rakamlardan oluşan 10 veya 11 haneli telefon (5321234567 / 05321234567).</summary>
    public string Telefon
    {
        get => _telefon;
        set
        {
            string temiz = Regex.Replace(value ?? string.Empty, @"[\s\-\(\)]", "");
            if (!Regex.IsMatch(temiz, @"^\d{10,11}$"))
                throw new DogrulamaException("Telefon 10 veya 11 haneli olmalı ve sadece rakam içermelidir.");
            _telefon = temiz;
        }
    }

    /// <summary>İsteğe bağlı. Girildiyse geçerli bir e-posta olmalıdır.</summary>
    public string? Eposta
    {
        get => _eposta;
        set
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                _eposta = null;
                return;
            }
            if (!Regex.IsMatch(value.Trim(), @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
                throw new DogrulamaException("Geçerli bir e-posta adresi giriniz.");
            _eposta = value.Trim();
        }
    }

    public string? Adres { get; set; }

    public ICollection<Satis> Satislar { get; set; } = new List<Satis>();

    [NotMapped]
    public string AdSoyad => $"{Ad} {Soyad}";

    public override string ToString() => AdSoyad;
}
