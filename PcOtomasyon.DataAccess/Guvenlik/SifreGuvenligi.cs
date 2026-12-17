using System.Security.Cryptography;

namespace PcOtomasyon.DataAccess;

/// <summary>
/// Şifre özetleme (PBKDF2-SHA256, 100.000 tekrar, 16 bayt rastgele tuz).
/// Aynı şifre için her kullanıcıda farklı özet oluşur; doğrulama sabit sürede karşılaştırılır.
/// </summary>
public static class SifreGuvenligi
{
    private const int Tekrar = 100_000;
    private const int OzetUzunlugu = 32;

    public static (string Ozet, string Tuz) Olustur(string sifre)
    {
        byte[] tuz = RandomNumberGenerator.GetBytes(16);
        byte[] ozet = Rfc2898DeriveBytes.Pbkdf2(sifre, tuz, Tekrar, HashAlgorithmName.SHA256, OzetUzunlugu);
        return (Convert.ToBase64String(ozet), Convert.ToBase64String(tuz));
    }

    public static bool Dogrula(string sifre, string ozet, string tuz)
    {
        try
        {
            byte[] beklenen = Convert.FromBase64String(ozet);
            byte[] hesaplanan = Rfc2898DeriveBytes.Pbkdf2(sifre, Convert.FromBase64String(tuz), Tekrar,
                                                          HashAlgorithmName.SHA256, OzetUzunlugu);
            return CryptographicOperations.FixedTimeEquals(beklenen, hesaplanan);
        }
        catch (FormatException)
        {
            return false;
        }
    }
}
