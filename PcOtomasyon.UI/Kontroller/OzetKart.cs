using System.ComponentModel;
using System.Drawing.Drawing2D;

namespace PcOtomasyon.UI;

/// <summary>
/// Gösterge panelindeki modern özet kartı: yuvarlak köşeli, renk geçişli (gradient) zemin,
/// fareyle üzerine gelince parlama ve sayarak yükselen değer animasyonu.
/// </summary>
public partial class OzetKart : UserControl
{
    private Color _renk = Color.FromArgb(30, 136, 229);
    private bool _fareUstunde;

    // Sayaç animasyonu
    private readonly System.Windows.Forms.Timer _sayac = new() { Interval = 16 };
    private decimal _hedef, _gosterilen;
    private Func<decimal, string> _bicim = d => d.ToString("n0");

    public OzetKart()
    {
        // Saydam zemin desteği, tasarım kodu çalışmadan önce açılmalı
        SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer |
                 ControlStyles.ResizeRedraw | ControlStyles.UserPaint |
                 ControlStyles.SupportsTransparentBackColor, true);
        InitializeComponent();
        BackColor = Color.Transparent;

        _sayac.Tick += Sayac_Tick;

        // Etiketlerin üzerine gelince de kart parlasın
        foreach (Control c in new Control[] { this, lblBaslik, lblDeger, lblAlt })
        {
            c.MouseEnter += (s, e) => FareDurumu(true);
            c.MouseLeave += (s, e) => FareDurumu(ClientRectangle.Contains(PointToClient(MousePosition)));
        }
    }

    [Category("Kart"), DesignerSerializationVisibility(DesignerSerializationVisibility.Visible), Description("Kartın üstündeki küçük başlık.")]
    public string Baslik
    {
        get => lblBaslik.Text;
        set => lblBaslik.Text = value;
    }

    [Category("Kart"), DesignerSerializationVisibility(DesignerSerializationVisibility.Visible), Description("Kartta büyük yazılan değer.")]
    public string Deger
    {
        get => lblDeger.Text;
        set
        {
            _sayac.Stop();
            lblDeger.Text = value;
        }
    }

    [Category("Kart"), DesignerSerializationVisibility(DesignerSerializationVisibility.Visible), Description("Değerin altındaki açıklama.")]
    public string AltBilgi
    {
        get => lblAlt.Text;
        set => lblAlt.Text = value;
    }

    [Category("Kart"), DesignerSerializationVisibility(DesignerSerializationVisibility.Visible), Description("Kartın ana rengi.")]
    public Color Renk
    {
        get => _renk;
        set { _renk = value; Invalidate(); }
    }

    /// <summary>
    /// Değeri 0'dan (ya da mevcut değerden) hedefe doğru sayarak yükseltir.
    /// bicim, ara değerlerin nasıl yazılacağını belirler (ör. para birimi).
    /// </summary>
    public void SayarakGoster(decimal hedef, Func<decimal, string> bicim)
    {
        _bicim = bicim;
        _hedef = hedef;
        if (DesignMode)
        {
            lblDeger.Text = bicim(hedef);
            return;
        }
        _sayac.Start();
    }

    private void Sayac_Tick(object? sender, EventArgs e)
    {
        decimal fark = _hedef - _gosterilen;
        if (Math.Abs(fark) < Math.Max(1m, Math.Abs(_hedef) * 0.002m))
        {
            _gosterilen = _hedef;
            _sayac.Stop();
        }
        else
        {
            _gosterilen += fark * 0.14m;   // hedefe yaklaştıkça yavaşlayan yumuşak sayım
        }
        lblDeger.Text = _bicim(Math.Round(_gosterilen));
    }

    protected override void OnLayout(LayoutEventArgs e)
    {
        base.OnLayout(e);
        // Kart alçaksa alt bilgi satırı gizlenir; yazı yarım kesik görünmez
        int gereken = Padding.Vertical + lblBaslik.Height + lblDeger.Height + lblAlt.Height;
        bool sigar = ClientSize.Height >= gereken;
        if (lblAlt.Visible != sigar)
            lblAlt.Visible = sigar;
    }

    private void FareDurumu(bool ustunde)
    {
        if (_fareUstunde == ustunde)
            return;
        _fareUstunde = ustunde;
        Invalidate();
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        var g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;

        var alan = new Rectangle(0, 0, Width - 1, Height - 1);
        if (alan.Width < 10 || alan.Height < 10)
            return;
        int yaricap = Math.Min(14, Math.Min(alan.Width, alan.Height) / 3);

        using var yol = YuvarlakDikdortgen(alan, yaricap);

        // Üzerine gelince renk bir ton açılır
        Color koyu = _fareUstunde ? Ac(_renk, 0.12f) : _renk;
        Color acik = Ac(koyu, 0.28f);
        using (var firca = new LinearGradientBrush(alan, acik, koyu, LinearGradientMode.ForwardDiagonal))
            g.FillPath(firca, yol);

        // Sağ üstte yarı saydam dekoratif daireler
        using (var daire = new SolidBrush(Color.FromArgb(_fareUstunde ? 45 : 28, Color.White)))
        {
            var eski = g.Clip;
            g.SetClip(yol);
            g.FillEllipse(daire, Width - Height * 0.9f, -Height * 0.45f, Height * 1.2f, Height * 1.2f);
            g.FillEllipse(daire, Width - Height * 0.45f, Height * 0.35f, Height * 0.8f, Height * 0.8f);
            g.Clip = eski;
        }

        // Fare üstündeyken ince parlak kenar
        if (_fareUstunde)
        {
            using var kenar = new Pen(Color.FromArgb(120, Color.White), 1.5f);
            g.DrawPath(kenar, yol);
        }
    }

    private static Color Ac(Color renk, float oran) => Color.FromArgb(renk.A,
        (int)(renk.R + (255 - renk.R) * oran),
        (int)(renk.G + (255 - renk.G) * oran),
        (int)(renk.B + (255 - renk.B) * oran));

    private static GraphicsPath YuvarlakDikdortgen(Rectangle r, int yaricap)
    {
        int cap = yaricap * 2;
        var yol = new GraphicsPath();
        yol.AddArc(r.X, r.Y, cap, cap, 180, 90);
        yol.AddArc(r.Right - cap, r.Y, cap, cap, 270, 90);
        yol.AddArc(r.Right - cap, r.Bottom - cap, cap, cap, 0, 90);
        yol.AddArc(r.X, r.Bottom - cap, cap, cap, 90, 90);
        yol.CloseFigure();
        return yol;
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            _sayac.Dispose();
            components?.Dispose();
        }
        base.Dispose(disposing);
    }
}
