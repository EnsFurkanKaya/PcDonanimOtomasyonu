namespace PcOtomasyon.UI;

/// <summary>
/// Açık ekranların birbirinden haberdar olması için uygulama genelindeki olaylar.
/// Örnek: satış yapılınca ürün listesi ve gösterge paneli kendini yeniler.
/// </summary>
internal static class Olaylar
{
    /// <summary>Stok, satış ya da ürün verisi değiştiğinde tetiklenir.</summary>
    public static event Action? VeriDegisti;

    public static void VeriDegistiBildir() => VeriDegisti?.Invoke();

    /// <summary>
    /// Ekranı veri değişikliklerine abone eder. Ekran o an görünüyorsa hemen yenilenir;
    /// görünmüyorsa (arka plandaysa) yenileme ekran tekrar açılana kadar bekletilir.
    /// Böylece bir kayıttan sonra tüm ekranlar aynı anda veritabanına gidip programı yavaşlatmaz.
    /// </summary>
    public static void Abone(Control ekran, Action yenile)
    {
        bool bekliyor = false;

        void Degisti()
        {
            if (ekran.IsDisposed)
                return;
            if (ekran.Visible)
                yenile();
            else
                bekliyor = true;
        }

        ekran.VisibleChanged += (s, e) =>
        {
            if (bekliyor && ekran.Visible)
            {
                bekliyor = false;
                yenile();
            }
        };
        VeriDegisti += Degisti;
        ekran.Disposed += (s, e) => VeriDegisti -= Degisti;
    }
}
