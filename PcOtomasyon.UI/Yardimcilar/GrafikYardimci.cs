using DevExpress.XtraCharts;

namespace PcOtomasyon.UI;

/// <summary>Grafiklerin görünümünü ortak bir stile getirir.</summary>
internal static class GrafikYardimci
{
    /// <summary>Çubuk grafiğe açıktan koyuya renk geçişi (gradient) verir.</summary>
    public static void RenkGecisi(Series seri, Color renk, bool yatay = false)
    {
        try
        {
            if (seri.View is not BarSeriesView cubuk)
                return;

            cubuk.Color = renk;
            cubuk.FillStyle.FillMode = FillMode.Gradient;
            if (cubuk.FillStyle.Options is RectangleGradientFillOptions secenek)
            {
                secenek.Color2 = Color.FromArgb(renk.A,
                    renk.R + (255 - renk.R) / 2, renk.G + (255 - renk.G) / 2, renk.B + (255 - renk.B) / 2);
                secenek.GradientMode = yatay ? RectangleGradientMode.RightToLeft : RectangleGradientMode.TopToBottom;
            }
            cubuk.Border.Visibility = DevExpress.Utils.DefaultBoolean.False;
        }
        catch
        {
            // Görsel bir ayrıntı; uygulanamazsa grafik düz renkle çizilir
        }
    }
}
