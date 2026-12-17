using PcOtomasyon.Business;

namespace PcOtomasyon.UI;

/// <summary>
/// Arayüzde rol ayrımı: yönetici olmayan kullanıcıya bazı düğmeler gösterilmez.
/// (Asıl koruma iş katmanındadır; burası sadece kullanıcının görmemesi gereken düğmeleri gizler.)
/// </summary>
internal static class Yetki
{
    public static bool Yonetici => Oturum.YoneticiMi;

    /// <summary>
    /// Yönetici değilse verilen düğmeleri gizler ve aynı satırda sağlarında kalan
    /// düğmeleri sola kaydırır, araya boşluk kalmaz.
    /// </summary>
    public static void SadeceYonetici(params Control[] kontroller)
    {
        if (Yonetici)
            return;

        // Sağdan sola gidilir, böylece her kaydırma doğru ölçülür
        foreach (var kontrol in kontroller.OrderByDescending(k => k.Left))
        {
            kontrol.Visible = false;
            if (kontrol.Parent is not { } ebeveyn || kontrol.Dock != DockStyle.None)
                continue;

            var sagdakiler = ebeveyn.Controls.Cast<Control>()
                .Where(c => c != kontrol && c.Dock == DockStyle.None && c.Left > kontrol.Left &&
                            Math.Abs(c.Top - kontrol.Top) < kontrol.Height)
                .ToList();
            if (sagdakiler.Count == 0)
                continue;

            int kayma = sagdakiler.Min(c => c.Left) - kontrol.Left;
            foreach (var c in sagdakiler)
                c.Left -= kayma;
        }
    }
}
