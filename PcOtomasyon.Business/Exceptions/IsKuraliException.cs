namespace PcOtomasyon.Business;

/// <summary>
/// Bir iş kuralı ihlal edildiğinde fırlatılır.
/// Örnek: ürünü olan bir kategoriyi silmeye çalışmak, stokta olmayan ürünü satmak.
/// Arayüz bu hatayı yakalayıp mesajını kullanıcıya gösterir.
/// </summary>
public class IsKuraliException : Exception
{
    public IsKuraliException(string mesaj) : base(mesaj)
    {
    }
}
