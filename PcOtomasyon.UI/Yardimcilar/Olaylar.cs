namespace PcOtomasyon.UI;

/// <summary>
/// Açık ekranların birbirinden haberdar olması için uygulama genelindeki olaylar.
/// Örnek: satış yapılınca açık olan ürün listesi ve gösterge paneli kendini yeniler.
/// </summary>
internal static class Olaylar
{
    /// <summary>Stok, satış ya da ürün verisi değiştiğinde tetiklenir.</summary>
    public static event Action? VeriDegisti;

    public static void VeriDegistiBildir() => VeriDegisti?.Invoke();
}
