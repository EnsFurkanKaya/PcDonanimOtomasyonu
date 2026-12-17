using System.Drawing.Drawing2D;
using System.Runtime.InteropServices;

namespace PcOtomasyon.UI;

public enum BildirimTuru
{
    Basari,
    Bilgi,
    Uyari,
    Silme
}

/// <summary>
/// İşlem sonrası ekranın sağ altında beliren modern bildirim kartı. Sağdan kayarak gelir,
/// alt çizgisi geri sayar, fare üstündeyken bekler, tıklayınca kapanır. Birden çok bildirim
/// üst üste dizilir. Odak çalmaz, kullanıcı yazmaya devam edebilir.
/// </summary>
internal static class Bildirim
{
    private static readonly List<BildirimKarti> Acik = new();

    /// <param name="tur">Verilmezse başlıktan tahmin edilir ("silindi", "iptal" → kırmızı).</param>
    public static void Goster(string baslik, string metin, BildirimTuru? tur = null)
    {
        try
        {
            var kart = new BildirimKarti(baslik, metin, tur ?? TurTahminEt(baslik));
            kart.FormClosed += (s, e) =>
            {
                Acik.Remove(kart);
                Diz();
            };
            Acik.Add(kart);
            Diz(yeni: kart);
            kart.Show();
        }
        catch
        {
            // Bildirim gösterilemezse işlem yine de tamamlanmıştır, sessizce geçilir
        }
    }

    private static BildirimTuru TurTahminEt(string baslik)
    {
        string b = baslik.ToLowerInvariant();
        if (b.Contains("silindi") || b.Contains("iptal"))
            return BildirimTuru.Silme;
        if (b.Contains("uyarı") || b.Contains("kritik"))
            return BildirimTuru.Uyari;
        return BildirimTuru.Basari;
    }

    /// <summary>Açık kartları ana pencerenin bulunduğu ekranın sağ altından yukarı doğru dizer.</summary>
    private static void Diz(BildirimKarti? yeni = null)
    {
        var sahip = Application.OpenForms.OfType<AnaForm>().FirstOrDefault() ?? Form.ActiveForm;
        var alan = sahip is not null ? Screen.FromControl(sahip).WorkingArea : Screen.PrimaryScreen!.WorkingArea;
        int bosluk = (int)(14 * (sahip?.DeviceDpi ?? 96) / 96f);

        int y = alan.Bottom - bosluk;
        for (int i = Acik.Count - 1; i >= 0; i--)
        {
            var kart = Acik[i];
            y -= kart.Height;
            kart.Hedefle(new Point(alan.Right - kart.Width - bosluk, y), kart == yeni);
            y -= bosluk / 2;
        }
    }

    // ================================================================ Kart

    private sealed class BildirimKarti : Form
    {
        private const float OmurSaniye = 4f;

        private readonly string _baslik;
        private readonly string _metin;
        private readonly Color _renk;
        private readonly BildirimTuru _tur;
        private readonly System.Windows.Forms.Timer _zamanlayici = new() { Interval = 15 };

        private PointF _konum;
        private Point _hedef;
        private float _gecen;          // ekranda kalınan süre (fare üstündeyken durur)
        private bool _kapaniyor;
        private bool _fareUstunde;
        private bool _kapatUstunde;
        private DateTime _sonKare = DateTime.Now;

        public BildirimKarti(string baslik, string metin, BildirimTuru tur)
        {
            _baslik = baslik;
            _metin = metin;
            _tur = tur;
            _renk = tur switch
            {
                BildirimTuru.Bilgi => Color.FromArgb(56, 139, 253),
                BildirimTuru.Uyari => Color.FromArgb(245, 159, 0),
                BildirimTuru.Silme => Color.FromArgb(240, 82, 82),
                _ => Color.FromArgb(46, 184, 92)
            };

            FormBorderStyle = FormBorderStyle.None;
            ShowInTaskbar = false;
            TopMost = true;
            StartPosition = FormStartPosition.Manual;
            BackColor = Color.FromArgb(30, 34, 42);
            Opacity = 0;
            Cursor = Cursors.Hand;
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer |
                     ControlStyles.ResizeRedraw | ControlStyles.UserPaint, true);

            using var olcum = Graphics.FromHwnd(IntPtr.Zero);
            float o = olcum.DpiX / 96f;
            int genislik = (int)(370 * o);
            int metinGenisligi = genislik - (int)(92 * o);
            using var metinYazi = new Font("Segoe UI", 9.5f);
            int metinYuksekligi = TextRenderer.MeasureText(_metin, metinYazi, new Size(metinGenisligi, 1000),
                                                           TextFormatFlags.WordBreak).Height;
            Size = new Size(genislik, (int)(46 * o) + Math.Min(metinYuksekligi, (int)(60 * o)) + (int)(16 * o));

            _zamanlayici.Tick += (s, e) => Ilerle();
            MouseEnter += (s, e) => _fareUstunde = true;
            MouseLeave += (s, e) => { _fareUstunde = false; _kapatUstunde = false; Invalidate(); };
            MouseMove += (s, e) =>
            {
                bool ustunde = KapatAlani().Contains(e.Location);
                if (ustunde != _kapatUstunde)
                {
                    _kapatUstunde = ustunde;
                    Invalidate();
                }
            };
            Click += (s, e) => Kapat();
        }

        private float O => DeviceDpi / 96f;

        private Rectangle KapatAlani() => new(Width - (int)(34 * O), (int)(6 * O), (int)(26 * O), (int)(26 * O));

        /// <summary>Kartı yeni konumuna kaydırır; yeni kartsa sağ dışarıdan girer.</summary>
        public void Hedefle(Point hedef, bool ilkKez)
        {
            _hedef = hedef;
            if (ilkKez)
            {
                _konum = new PointF(hedef.X + Width * 0.6f, hedef.Y);
                Location = Point.Round(_konum);
            }
            if (!_zamanlayici.Enabled)
            {
                _sonKare = DateTime.Now;
                _zamanlayici.Start();
            }
        }

        public void Kapat()
        {
            if (_kapaniyor)
                return;
            _kapaniyor = true;
            _hedef = new Point(_hedef.X + Width / 2, _hedef.Y);
        }

        private void Ilerle()
        {
            var simdi = DateTime.Now;
            float dt = Math.Clamp((float)(simdi - _sonKare).TotalSeconds, 0.001f, 0.05f);
            _sonKare = simdi;

            float hiz = 1 - MathF.Exp(-(_kapaniyor ? 14f : 16f) * dt);
            _konum = new PointF(_konum.X + (_hedef.X - _konum.X) * hiz, _konum.Y + (_hedef.Y - _konum.Y) * hiz);
            Location = Point.Round(_konum);

            if (_kapaniyor)
            {
                Opacity = Math.Max(0, Opacity - dt * 5);
                if (Opacity <= 0)
                {
                    _zamanlayici.Stop();
                    Close();
                    return;
                }
            }
            else
            {
                Opacity = Math.Min(0.97, Opacity + dt * 6);
                if (!_fareUstunde)
                    _gecen += dt;
                if (_gecen >= OmurSaniye)
                    Kapat();
            }
            Invalidate();
        }

        // ---------------------------------------------------------------- Çizim

        protected override void OnPaint(PaintEventArgs e)
        {
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;
            float o = O;

            // Solda renkli ince şerit ve hafif renk parıltısı
            using (var parilti = new LinearGradientBrush(new Rectangle(0, 0, Width, Height),
                       Color.FromArgb(38, _renk), Color.FromArgb(0, _renk), LinearGradientMode.Horizontal))
                g.FillRectangle(parilti, 0, 0, Width * 0.6f, Height);
            using (var serit = new SolidBrush(_renk))
                g.FillRectangle(serit, 0, 0, 4 * o, Height);

            // Simge: renkli daire içinde işaret
            float r = 17 * o;
            var merkez = new PointF(20 * o + r, Height / 2f - 2 * o);
            using (var halo = new SolidBrush(Color.FromArgb(45, _renk)))
                g.FillEllipse(halo, merkez.X - r - 5 * o, merkez.Y - r - 5 * o, 2 * r + 10 * o, 2 * r + 10 * o);
            using (var daire = new SolidBrush(_renk))
                g.FillEllipse(daire, merkez.X - r, merkez.Y - r, 2 * r, 2 * r);
            Simge(g, merkez, r, o);

            // Başlık ve metin
            float metinX = 2 * r + 38 * o;
            var metinAlani = new Rectangle((int)metinX, (int)(12 * o), Width - (int)metinX - (int)(38 * o), Height - (int)(22 * o));
            using var baslikYazi = new Font("Segoe UI", 10.5f, FontStyle.Bold);
            using var metinYazi = new Font("Segoe UI", 9.5f);
            int baslikYuksekligi = TextRenderer.MeasureText(_baslik, baslikYazi).Height;
            TextRenderer.DrawText(g, _baslik, baslikYazi, metinAlani, Color.White,
                                  TextFormatFlags.Left | TextFormatFlags.Top | TextFormatFlags.EndEllipsis);
            var altAlan = new Rectangle(metinAlani.X, metinAlani.Y + baslikYuksekligi + (int)(2 * o),
                                        metinAlani.Width, metinAlani.Height - baslikYuksekligi);
            TextRenderer.DrawText(g, _metin, metinYazi, altAlan, Color.FromArgb(190, 197, 208),
                                  TextFormatFlags.Left | TextFormatFlags.Top | TextFormatFlags.WordBreak | TextFormatFlags.EndEllipsis);

            // Kapatma çarpısı (fare kartın üstündeyken)
            if (_fareUstunde || _kapatUstunde)
            {
                var k = KapatAlani();
                if (_kapatUstunde)
                {
                    using var zemin = new SolidBrush(Color.FromArgb(40, Color.White));
                    g.FillEllipse(zemin, k);
                }
                using var kalem = new Pen(Color.FromArgb(200, 255, 255, 255), 1.5f * o);
                float m = 8.5f * o;
                g.DrawLine(kalem, k.Left + m, k.Top + m, k.Right - m, k.Bottom - m);
                g.DrawLine(kalem, k.Right - m, k.Top + m, k.Left + m, k.Bottom - m);
            }

            // Altta geri sayan çizgi
            float kalan = Math.Clamp(1 - _gecen / OmurSaniye, 0, 1);
            using (var iz = new SolidBrush(Color.FromArgb(30, Color.White)))
                g.FillRectangle(iz, 0, Height - 3 * o, Width, 3 * o);
            using (var cubuk = new SolidBrush(_renk))
                g.FillRectangle(cubuk, 0, Height - 3 * o, Width * kalan, 3 * o);
        }

        private void Simge(Graphics g, PointF m, float r, float o)
        {
            using var kalem = new Pen(Color.White, 2.6f * o)
            {
                StartCap = LineCap.Round, EndCap = LineCap.Round, LineJoin = LineJoin.Round
            };
            float s = r * 0.42f;
            switch (_tur)
            {
                case BildirimTuru.Basari:
                    g.DrawLines(kalem, new[]
                    {
                        new PointF(m.X - s, m.Y + s * 0.05f), new PointF(m.X - s * 0.25f, m.Y + s * 0.75f),
                        new PointF(m.X + s, m.Y - s * 0.65f)
                    });
                    break;
                case BildirimTuru.Silme:
                    g.DrawLine(kalem, m.X - s * 0.75f, m.Y - s * 0.75f, m.X + s * 0.75f, m.Y + s * 0.75f);
                    g.DrawLine(kalem, m.X + s * 0.75f, m.Y - s * 0.75f, m.X - s * 0.75f, m.Y + s * 0.75f);
                    break;
                case BildirimTuru.Uyari:
                    g.DrawLine(kalem, m.X, m.Y - s, m.X, m.Y + s * 0.25f);
                    g.FillEllipse(Brushes.White, m.X - 1.7f * o, m.Y + s * 0.7f, 3.4f * o, 3.4f * o);
                    break;
                default:
                    g.FillEllipse(Brushes.White, m.X - 1.7f * o, m.Y - s - 1.7f * o, 3.4f * o, 3.4f * o);
                    g.DrawLine(kalem, m.X, m.Y - s * 0.2f, m.X, m.Y + s);
                    break;
            }
        }

        // ---------------------------------------------------------------- Pencere ayarları

        protected override bool ShowWithoutActivation => true;   // odak çalmaz

        protected override CreateParams CreateParams
        {
            get
            {
                var cp = base.CreateParams;
                cp.ExStyle |= 0x80 | 0x08000000;   // WS_EX_TOOLWINDOW | WS_EX_NOACTIVATE
                cp.ClassStyle |= 0x20000;          // CS_DROPSHADOW
                return cp;
            }
        }

        [DllImport("dwmapi.dll")] private static extern int DwmSetWindowAttribute(IntPtr hwnd, int attr, ref int value, int size);

        protected override void OnHandleCreated(EventArgs e)
        {
            base.OnHandleCreated(e);
            try
            {
                int yuvarlak = 2;   // Windows 11 yuvarlak köşe
                DwmSetWindowAttribute(Handle, 33, ref yuvarlak, sizeof(int));
            }
            catch
            {
                // Windows 10'da köşeler düz kalır
            }
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
                _zamanlayici.Dispose();
            base.Dispose(disposing);
        }
    }
}
