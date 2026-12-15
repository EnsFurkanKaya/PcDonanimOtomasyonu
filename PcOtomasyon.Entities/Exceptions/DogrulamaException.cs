namespace PcOtomasyon.Entities;

/// <summary>
/// Kullanıcının girdiği bir değer kurallara uymadığında fırlatılır
/// (boş ad, negatif fiyat, geçersiz e-posta gibi).
/// Arayüz bu hatayı yakalayıp kullanıcıya anlamlı bir mesaj gösterir.
/// </summary>
public class DogrulamaException : Exception
{
    public DogrulamaException(string mesaj) : base(mesaj)
    {
    }
}
