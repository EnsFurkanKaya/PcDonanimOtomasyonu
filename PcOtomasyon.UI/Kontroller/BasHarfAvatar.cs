using System.Drawing.Drawing2D;

namespace PcOtomasyon.UI;

/// <summary>
/// Kişinin baş harflerini renkli bir daire içinde gösteren avatar ("AY" gibi).
/// Renk isimden türetilir; aynı kişi her zaman aynı rengi alır.
/// </summary>
public class BasHarfAvatar : Control
{
    private static readonly Color[] Renkler =
    {
        GridGorunum.Mavi, GridGorunum.Mor, GridGorunum.Camgobegi,
        GridGorunum.Turuncu, GridGorunum.Yesil, Color.FromArgb(216, 27, 96)
    };

    private string _ad = string.Empty;

    public BasHarfAvatar()
    {
        SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer |
                 ControlStyles.ResizeRedraw | ControlStyles.UserPaint |
                 ControlStyles.SupportsTransparentBackColor, true);
        BackColor = Color.Transparent;
    }

    /// <summary>Baş harfleri gösterilecek ad soyad.</summary>
    public string AdSoyad
    {
        get => _ad;
        set { _ad = value ?? string.Empty; Invalidate(); }
    }

    private string BasHarfler()
    {
        var parcalar = _ad.Split(' ', StringSplitOptions.RemoveEmptyEntries);
        var tr = new System.Globalization.CultureInfo("tr-TR");
        return string.Concat(parcalar.Take(2).Select(p => char.ToUpper(p[0], tr)));
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        if (string.IsNullOrWhiteSpace(_ad))
            return;

        var g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.AntiAliasGridFit;

        int cap = Math.Min(Width, Height) - 4;
        var daire = new Rectangle((Width - cap) / 2, (Height - cap) / 2, cap, cap);
        // Sabit bir karma (hash) ile renk seçilir; string.GetHashCode her çalıştırmada değiştiği için kullanılmaz
        int karma = _ad.Aggregate(17, (h, c) => unchecked(h * 31 + c));
        var renk = Renkler[Math.Abs(karma % Renkler.Length)];

        using (var firca = new SolidBrush(renk))
            g.FillEllipse(firca, daire);

        using var yazi = new Font("Segoe UI", Math.Max(8f, cap * 0.36f), FontStyle.Bold, GraphicsUnit.Pixel);
        using var ortala = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
        g.DrawString(BasHarfler(), yazi, Brushes.White, daire, ortala);
    }
}
