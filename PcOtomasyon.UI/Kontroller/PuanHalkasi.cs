using System.ComponentModel;
using System.Drawing.Drawing2D;
using DevExpress.LookAndFeel;

namespace PcOtomasyon.UI;

/// <summary>
/// 0-100 arası puanı modern bir halka gösterge olarak çizen kontrol.
/// Halka değere göre renk değiştirir (kırmızı → turuncu → mavi → yeşil) ve
/// yeni değere animasyonla dolar. Açık ve koyu temada aynı şekilde okunur.
/// </summary>
public class PuanHalkasi : UserControl
{
    private const float BaslangicAcisi = 135f;   // halka alttan açık, saat 7 yönünden başlar
    private const float TaramaAcisi = 270f;

    private readonly System.Windows.Forms.Timer _animasyon = new() { Interval = 15 };
    private float _gosterilen;
    private int _deger;
    private string _baslik = "Puan";
    private string _altYazi = string.Empty;

    public PuanHalkasi()
    {
        SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer |
                 ControlStyles.ResizeRedraw | ControlStyles.UserPaint |
                 ControlStyles.SupportsTransparentBackColor, true);
        BackColor = Color.Transparent;
        _animasyon.Tick += Animasyon_Tick;
    }

    [Category("Halka"), DefaultValue(0), Description("Gösterilecek puan (0-100).")]
    public int Deger
    {
        get => _deger;
        set
        {
            _deger = Math.Clamp(value, 0, 100);
            if (DesignMode)
            {
                _gosterilen = _deger;
                Invalidate();
            }
            else
            {
                _animasyon.Start();
            }
        }
    }

    [Category("Halka"), DefaultValue("Puan"), Description("Halkanın altındaki başlık.")]
    public string Baslik
    {
        get => _baslik;
        set { _baslik = value; Invalidate(); }
    }

    [Category("Halka"), DefaultValue(""), Description("Başlığın altındaki açıklama (ör. ürün adı).")]
    public string AltYazi
    {
        get => _altYazi;
        set { _altYazi = value; Invalidate(); }
    }

    /// <summary>Puana göre halka rengi.</summary>
    public static Color PuanRengi(float puan) => puan switch
    {
        < 40 => GridGorunum.Kirmizi,
        < 60 => GridGorunum.Turuncu,
        < 80 => GridGorunum.Mavi,
        _ => GridGorunum.Yesil
    };

    private void Animasyon_Tick(object? sender, EventArgs e)
    {
        float fark = _deger - _gosterilen;
        if (Math.Abs(fark) < 0.4f)
        {
            _gosterilen = _deger;
            _animasyon.Stop();
        }
        else
        {
            _gosterilen += fark * 0.12f;   // hedefe yaklaştıkça yavaşlayan yumuşak dolum
        }
        Invalidate();
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        var g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;

        Color yaziRengi = TemaYaziRengi();
        Color soluk = Color.FromArgb(150, yaziRengi);

        // Alt kısımda başlık ve açıklama için yer bırakılır
        int yaziAlani = (int)(Font.Height * 3.2f);
        int cap = Math.Min(Width - 20, Height - yaziAlani - 10);
        if (cap < 40)
            return;
        float kalinlik = Math.Max(8f, cap * 0.09f);
        var halka = new RectangleF((Width - cap) / 2f + kalinlik / 2, 8 + kalinlik / 2,
                                   cap - kalinlik, cap - kalinlik);

        // Arka iz (her temada görünen yarı saydam gri)
        using (var iz = new Pen(Color.FromArgb(55, 128, 128, 128), kalinlik) { StartCap = LineCap.Round, EndCap = LineCap.Round })
            g.DrawArc(iz, halka, BaslangicAcisi, TaramaAcisi);

        // Değer yayı: önce arkasına yumuşak bir parlama, sonra asıl yay
        if (_gosterilen > 0.5f)
        {
            float tarama = TaramaAcisi * _gosterilen / 100f;
            var renk = PuanRengi(_gosterilen);
            for (int i = 3; i >= 1; i--)
            {
                using var parlama = new Pen(Color.FromArgb(18 * (4 - i), renk), kalinlik + i * kalinlik * 0.35f)
                    { StartCap = LineCap.Round, EndCap = LineCap.Round };
                g.DrawArc(parlama, halka, BaslangicAcisi, tarama);
            }
            using var yay = new Pen(PuanRengi(_gosterilen), kalinlik) { StartCap = LineCap.Round, EndCap = LineCap.Round };
            g.DrawArc(yay, halka, BaslangicAcisi, TaramaAcisi * _gosterilen / 100f);
        }

        // Ortada büyük puan ve "/100"
        using var buyukYazi = new Font(Font.FontFamily, Math.Max(10f, cap * 0.2f), FontStyle.Bold, GraphicsUnit.Pixel);
        using var kucukYazi = new Font(Font.FontFamily, Math.Max(8f, cap * 0.075f), FontStyle.Regular, GraphicsUnit.Pixel);
        using var ortala = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
        using var yaziFircasi = new SolidBrush(yaziRengi);
        using var solukFirca = new SolidBrush(soluk);

        var merkez = new RectangleF(halka.X, halka.Y, halka.Width, halka.Height * 0.92f);
        g.DrawString(((int)Math.Round(_gosterilen)).ToString(), buyukYazi, yaziFircasi, merkez, ortala);
        var yuzAlani = new RectangleF(halka.X, halka.Y + halka.Height * 0.62f, halka.Width, halka.Height * 0.2f);
        g.DrawString("/ 100", kucukYazi, solukFirca, yuzAlani, ortala);

        // Halkanın altında başlık ve ürün adı
        float y = 8 + cap + 4;
        using var baslikYazi = new Font(Font.FontFamily, Font.Size * 1.25f, FontStyle.Bold);
        var baslikAlani = new RectangleF(4, y, Width - 8, baslikYazi.GetHeight(g) + 2);
        g.DrawString(_baslik, baslikYazi, yaziFircasi, baslikAlani, ortala);

        if (!string.IsNullOrEmpty(_altYazi))
        {
            using var altFormat = new StringFormat(ortala) { Trimming = StringTrimming.EllipsisCharacter, FormatFlags = StringFormatFlags.NoWrap };
            var altAlan = new RectangleF(4, baslikAlani.Bottom, Width - 8, Font.GetHeight(g) + 2);
            g.DrawString(_altYazi, Font, solukFirca, altAlan, altFormat);
        }
    }

    /// <summary>Seçili temanın yazı rengi (koyu temada açık, açık temada koyu).</summary>
    private static Color TemaYaziRengi()
    {
        try
        {
            var renk = DXSkinColors.ForeColors.ControlText;
            if (!renk.IsEmpty)
                return renk;
        }
        catch
        {
            // Tema rengi okunamazsa sistem rengi kullanılır
        }
        return SystemColors.ControlText;
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
            _animasyon.Dispose();
        base.Dispose(disposing);
    }
}
