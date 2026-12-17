using System.Drawing.Drawing2D;
using System.Runtime.InteropServices;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using PcOtomasyon.Business;

namespace PcOtomasyon.UI;

/// <summary>
/// Giriş ekranı. Solda animasyonlu renkli tanıtım paneli, sağda kullanıcı adı ve
/// animasyonlu şifre kutusu. 3 hatalı denemede giriş 15 saniye kilitlenir.
/// Ekran tamamen kodla kurulur, temadan bağımsız sabit renkler kullanır.
/// </summary>
public class GirisForm : Form
{
    private static readonly Color Zemin = Color.White;
    private static readonly Color Koyu = Color.FromArgb(33, 37, 41);
    private static readonly Color Gri = Color.FromArgb(120, 126, 135);
    private static readonly Color Turuncu = Color.FromArgb(245, 124, 0);

    private const int HakSayisi = 3;
    private const int KilitSaniyesi = 15;

    private readonly KullaniciServis _servis = new();
    private readonly SolPanel _sol = new();
    private readonly Panel _sag = new() { Dock = DockStyle.Fill, BackColor = Zemin };
    private readonly CizgiliKutu _kutuKullanici = new();
    private readonly TextEdit _txtKullanici = new();
    private readonly SifreKutusu _sifre = new() { Dock = DockStyle.Top };
    private readonly LabelControl _lblCaps = Etiket(9.5f, Turuncu);
    private readonly LabelControl _lblDurum = Etiket(10.5f, Gri);
    private readonly ModernDugme _btnGiris = new() { Text = "Giriş Yap", Dock = DockStyle.Top };
    private readonly Label _btnKapat = new() { Text = "✕", AutoSize = false, TextAlign = ContentAlignment.MiddleCenter, Cursor = Cursors.Hand };
    private readonly System.Windows.Forms.Timer _solma = new() { Interval = 15 };
    private readonly System.Windows.Forms.Timer _kilit = new() { Interval = 250 };

    /// <summary>Giriş doğrulandı ve onay animasyonu bitti; ana ekran hazırlanabilir.</summary>
    public event EventHandler? GirisBasarili;

    public bool Basarili { get; private set; }

    private int _hataliDeneme;
    private DateTime _kilitBitis;
    private bool _kapaniyor;

    public GirisForm()
    {
        Text = "Giriş - PC Donanım Otomasyonu";
        FormBorderStyle = FormBorderStyle.None;
        StartPosition = FormStartPosition.CenterScreen;
        BackColor = Zemin;
        Size = new Size(S(920), S(560));
        Font = new Font("Segoe UI", 10f);
        KeyPreview = true;
        Opacity = 0;
        AcceptButton = _btnGiris;

        Kur();

        _solma.Tick += Solma_Tick;
        _kilit.Tick += (s, e) => KilidiGuncelle();
        _btnGiris.Click += (s, e) => GirisYap();
        _sifre.HataAnimasyonuBitti += (s, e) => _sifre.Focus();
        _sifre.BasariAnimasyonuBitti += (s, e) => AnaEkraniHazirla();
        _sifre.SifreDegisti += (s, e) => CapsLockKontrol();
        KeyUp += (s, e) => CapsLockKontrol();
        Shown += (s, e) =>
        {
            _solma.Start();
            _txtKullanici.Focus();
            CapsLockKontrol();
        };
    }

    private int S(int deger) => (int)Math.Round(deger * DeviceDpi / 96f);

    // ---------------------------------------------------------------- Arayüz

    private static LabelControl Etiket(float punto, Color renk, bool kalin = false)
    {
        var etiket = new LabelControl
        {
            AllowHtmlString = true,
            AutoSizeMode = LabelAutoSizeMode.Vertical,
            Dock = DockStyle.Top
        };
        etiket.Appearance.Font = new Font("Segoe UI", punto, kalin ? FontStyle.Bold : FontStyle.Regular);
        etiket.Appearance.ForeColor = renk;
        etiket.Appearance.TextOptions.WordWrap = DevExpress.Utils.WordWrap.Wrap;
        etiket.Appearance.Options.UseFont = true;
        etiket.Appearance.Options.UseForeColor = true;
        etiket.Appearance.Options.UseTextOptions = true;
        return etiket;
    }

    private Panel Bosluk(int yukseklik) => new() { Dock = DockStyle.Top, Height = S(yukseklik), BackColor = Zemin };

    private void Kur()
    {
        _sol.Dock = DockStyle.Left;
        _sol.Width = S(400);
        _sag.Padding = new Padding(S(56), S(44), S(56), S(24));

        // Kullanıcı adı kutusu: kenarlıksız metin kutusu + altta çizgi
        _txtKullanici.Dock = DockStyle.Fill;
        _txtKullanici.Properties.BorderStyle = BorderStyles.NoBorder;
        _txtKullanici.Properties.AutoHeight = false;
        _txtKullanici.Properties.NullValuePrompt = "Kullanıcı adınızı girin";
        _txtKullanici.Properties.NullValuePromptShowForEmptyValue = true;
        _txtKullanici.Properties.Appearance.Font = new Font("Segoe UI", 12.5f);
        _txtKullanici.Properties.Appearance.BackColor = Zemin;
        _txtKullanici.Properties.Appearance.ForeColor = Koyu;
        _txtKullanici.Properties.Appearance.Options.UseFont = true;
        _txtKullanici.Properties.Appearance.Options.UseBackColor = true;
        _txtKullanici.Properties.Appearance.Options.UseForeColor = true;
        _txtKullanici.Properties.AppearanceFocused.BackColor = Zemin;
        _txtKullanici.Properties.AppearanceFocused.Options.UseBackColor = true;
        _txtKullanici.Enter += (s, e) => _kutuKullanici.Aktif = true;
        _txtKullanici.Leave += (s, e) => _kutuKullanici.Aktif = false;
        _kutuKullanici.Dock = DockStyle.Top;
        _kutuKullanici.Height = S(46);
        _kutuKullanici.Padding = new Padding(0, 0, 0, S(6));
        _kutuKullanici.Controls.Add(_txtKullanici);

        _sifre.Height = S(64);
        _sifre.Font = new Font("Segoe UI", 12.5f);

        _btnGiris.Height = S(48);
        _btnGiris.Font = new Font("Segoe UI", 12f, FontStyle.Bold);

        var lblBaslik = Etiket(22f, Koyu, kalin: true);
        lblBaslik.Text = "Hoş geldin 👋";
        var lblAciklama = Etiket(11f, Gri);
        lblAciklama.Text = "Devam etmek için hesabınla giriş yap.";
        var lblKullanici = Etiket(9.5f, Gri, kalin: true);
        lblKullanici.Text = "KULLANICI ADI";
        var lblSifre = Etiket(9.5f, Gri, kalin: true);
        lblSifre.Text = "ŞİFRE";
        _lblCaps.Text = " ";
        _lblDurum.Text = " ";

        var lblIpucu = Etiket(9f, Color.FromArgb(160, 165, 172));
        lblIpucu.Dock = DockStyle.Bottom;
        lblIpucu.Text = "Örnek hesaplar:  <b>admin</b> / admin123   •   <b>satis</b> / satis123";

        // Dock=Top olanlar ters sırada eklenir (son eklenen en üstte durur)
        var sira = new Control[]
        {
            lblBaslik, Bosluk(4), lblAciklama, Bosluk(34),
            lblKullanici, Bosluk(2), _kutuKullanici, Bosluk(22),
            lblSifre, _sifre, _lblCaps, Bosluk(14),
            _btnGiris, Bosluk(14), _lblDurum
        };
        _sag.Controls.Add(lblIpucu);
        foreach (var kontrol in Enumerable.Reverse(sira))
            _sag.Controls.Add(kontrol);

        // Sağ üstte kapatma düğmesi
        _btnKapat.Font = new Font("Segoe UI", 12f);
        _btnKapat.ForeColor = Gri;
        _btnKapat.BackColor = Zemin;
        _btnKapat.Size = new Size(S(44), S(36));
        _btnKapat.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        _btnKapat.MouseEnter += (s, e) => { _btnKapat.BackColor = SifreKutusu.HataRengi; _btnKapat.ForeColor = Color.White; };
        _btnKapat.MouseLeave += (s, e) => { _btnKapat.BackColor = Zemin; _btnKapat.ForeColor = Gri; };
        _btnKapat.Click += (s, e) => Close();

        // Sekme (Tab) sırası: kullanıcı adı → şifre → giriş düğmesi
        _kutuKullanici.TabIndex = 0;
        _sifre.TabIndex = 1;
        _btnGiris.TabIndex = 2;
        foreach (Control kontrol in _sag.Controls)
            if (kontrol is not (CizgiliKutu or SifreKutusu or ModernDugme))
                kontrol.TabStop = false;

        Controls.Add(_sag);
        Controls.Add(_sol);
        Controls.Add(_btnKapat);
        _btnKapat.Location = new Point(ClientSize.Width - _btnKapat.Width, 0);
        _btnKapat.BringToFront();

        // Kenarlıksız pencere sol panelden ve boş alanlardan sürüklenerek taşınabilir
        _sol.MouseDown += Surukle;
        _sag.MouseDown += Surukle;
    }

    // ---------------------------------------------------------------- Giriş

    private void GirisYap()
    {
        if (_sifre.Mesgul || _kapaniyor || DateTime.Now < _kilitBitis)
            return;

        string ad = _txtKullanici.Text.Trim();
        if (ad.Length == 0)
        {
            DurumYaz("Kullanıcı adını girin.", SifreKutusu.HataRengi);
            _txtKullanici.Focus();
            return;
        }
        if (_sifre.Sifre.Length == 0)
        {
            DurumYaz("Şifrenizi girin.", Gri);
            _sifre.Focus();
            return;
        }

        try
        {
            UseWaitCursor = true;
            var kullanici = _servis.GirisYap(ad, _sifre.Sifre);
            UseWaitCursor = false;

            DurumYaz($"<b>Giriş başarılı.</b> Hoş geldin, {kullanici.AdSoyad}!", SifreKutusu.BasariRengi);
            _txtKullanici.Enabled = false;
            _btnGiris.Enabled = false;
            _sifre.BasariGoster();
        }
        catch (IsKuraliException ex)
        {
            UseWaitCursor = false;
            _hataliDeneme++;
            int kalan = HakSayisi - _hataliDeneme;
            if (kalan > 0)
            {
                DurumYaz($"<b>{ex.Message}</b><br>Kalan deneme hakkı: {kalan}", SifreKutusu.HataRengi);
            }
            else
            {
                _kilitBitis = DateTime.Now.AddSeconds(KilitSaniyesi);
                _btnGiris.Enabled = false;
                _kilit.Start();
                KilidiGuncelle();
            }
            _sifre.HataGoster();
        }
        catch (Exception ex)
        {
            UseWaitCursor = false;
            Mesaj.Hata(ex);
        }
    }

    /// <summary>
    /// Onay işareti ekranda dururken ana ekran arka planda hazırlanır. Ana ekran açılınca
    /// bu pencere <see cref="SolarakKapat"/> ile kapanır (araya ikinci bir yükleme ekranı girmez).
    /// </summary>
    private void AnaEkraniHazirla()
    {
        Basarili = true;
        DurumYaz($"<b>Hoş geldin, {Oturum.Aktif?.AdSoyad}!</b><br>Ekranlar hazırlanıyor...", SifreKutusu.BasariRengi);
        UseWaitCursor = true;
        BeginInvoke(new Action(() =>
        {
            Update();   // yazı ekrana çizilsin, sonra hazırlık başlasın
            GirisBasarili?.Invoke(this, EventArgs.Empty);
        }));
    }

    public void SolarakKapat()
    {
        TopMost = false;
        _kapaniyor = true;
        _solma.Start();
    }

    private void KilidiGuncelle()
    {
        int kalan = (int)Math.Ceiling((_kilitBitis - DateTime.Now).TotalSeconds);
        if (kalan <= 0)
        {
            _kilit.Stop();
            _hataliDeneme = 0;
            _btnGiris.Enabled = true;
            DurumYaz("Tekrar deneyebilirsiniz.", Gri);
            return;
        }
        DurumYaz($"<b>Çok fazla hatalı deneme.</b><br>{kalan} saniye sonra tekrar deneyin.", SifreKutusu.HataRengi);
    }

    private void DurumYaz(string metin, Color renk)
    {
        _lblDurum.Appearance.ForeColor = renk;
        _lblDurum.Text = metin;
    }

    private void CapsLockKontrol()
        => _lblCaps.Text = IsKeyLocked(Keys.CapsLock) ? "⇪ Caps Lock açık" : " ";

    /// <summary>Açılışta belirme, başarılı girişten sonra solarak kapanma.</summary>
    private void Solma_Tick(object? sender, EventArgs e)
    {
        if (_kapaniyor)
        {
            Opacity = Math.Max(0, Opacity - 0.09);
            if (Opacity <= 0)
            {
                _solma.Stop();
                Close();
            }
        }
        else
        {
            Opacity = Math.Min(1, Opacity + 0.08);
            if (Opacity >= 1)
                _solma.Stop();
        }
    }

    // ---------------------------------------------------------------- Pencere

    [DllImport("user32.dll")] private static extern bool ReleaseCapture();
    [DllImport("user32.dll")] private static extern IntPtr SendMessage(IntPtr hWnd, int msg, IntPtr wParam, IntPtr lParam);
    [DllImport("dwmapi.dll")] private static extern int DwmSetWindowAttribute(IntPtr hwnd, int attr, ref int value, int size);

    private void Surukle(object? sender, MouseEventArgs e)
    {
        if (e.Button != MouseButtons.Left)
            return;
        ReleaseCapture();
        SendMessage(Handle, 0xA1 /* WM_NCLBUTTONDOWN */, (IntPtr)2 /* HTCAPTION */, IntPtr.Zero);
    }

    protected override CreateParams CreateParams
    {
        get
        {
            var cp = base.CreateParams;
            cp.ClassStyle |= 0x20000;   // CS_DROPSHADOW: pencere gölgesi
            return cp;
        }
    }

    protected override void OnHandleCreated(EventArgs e)
    {
        base.OnHandleCreated(e);
        try
        {
            int yuvarlak = 2;   // Windows 11: yuvarlak köşeler (DWMWA_WINDOW_CORNER_PREFERENCE = 33)
            DwmSetWindowAttribute(Handle, 33, ref yuvarlak, sizeof(int));
        }
        catch
        {
            // Windows 10'da desteklenmez, köşeler düz kalır
        }
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            _solma.Dispose();
            _kilit.Dispose();
        }
        base.Dispose(disposing);
    }

    // ================================================================ Yardımcı kontroller

    /// <summary>Altında ince çizgi olan, odaklanınca çizgisi mavi ve kalın olan kutu.</summary>
    private sealed class CizgiliKutu : Panel
    {
        private bool _aktif;

        public CizgiliKutu()
        {
            BackColor = Zemin;
            SetStyle(ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw | ControlStyles.AllPaintingInWmPaint, true);
        }

        public bool Aktif
        {
            get => _aktif;
            set { _aktif = value; Invalidate(); }
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            float o = DeviceDpi / 96f;
            float kalinlik = (_aktif ? 2f : 1.2f) * o;
            using var kalem = new Pen(_aktif ? SifreKutusu.VurguRengi : Color.FromArgb(206, 212, 218), kalinlik);
            float y = Height - 4 * o;
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            e.Graphics.DrawLine(kalem, 4 * o, y, Width - 4 * o, y);
        }
    }

    /// <summary>Yuvarlak köşeli, renk geçişli, fareyle parlayan giriş düğmesi.</summary>
    private sealed class ModernDugme : Control, IButtonControl
    {
        private bool _ustunde, _basili;

        public ModernDugme()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw |
                     ControlStyles.UserPaint | ControlStyles.Selectable | ControlStyles.SupportsTransparentBackColor, true);
            BackColor = Zemin;
            ForeColor = Color.White;
            Cursor = Cursors.Hand;
            TabStop = true;
        }

        public DialogResult DialogResult { get; set; }

        public void NotifyDefault(bool value) { }

        public void PerformClick()
        {
            if (Enabled)
                OnClick(EventArgs.Empty);
        }

        protected override void OnMouseEnter(EventArgs e) { base.OnMouseEnter(e); _ustunde = true; Invalidate(); }
        protected override void OnMouseLeave(EventArgs e) { base.OnMouseLeave(e); _ustunde = false; _basili = false; Invalidate(); }
        protected override void OnMouseDown(MouseEventArgs e) { base.OnMouseDown(e); _basili = true; Invalidate(); }
        protected override void OnMouseUp(MouseEventArgs e) { base.OnMouseUp(e); _basili = false; Invalidate(); }
        protected override void OnEnabledChanged(EventArgs e) { base.OnEnabledChanged(e); Invalidate(); }
        protected override void OnTextChanged(EventArgs e) { base.OnTextChanged(e); Invalidate(); }
        protected override void OnGotFocus(EventArgs e) { base.OnGotFocus(e); Invalidate(); }
        protected override void OnLostFocus(EventArgs e) { base.OnLostFocus(e); Invalidate(); }

        protected override void OnKeyDown(KeyEventArgs e)
        {
            base.OnKeyDown(e);
            if (e.KeyCode == Keys.Space)
                PerformClick();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            float o = DeviceDpi / 96f;
            var alan = new RectangleF(0.5f, 0.5f, Width - 1.5f, Height - 1.5f);

            Color ana = !Enabled ? Color.FromArgb(173, 181, 189)
                      : _basili ? Color.FromArgb(0, 90, 170)
                      : _ustunde ? Color.FromArgb(24, 140, 230)
                      : SifreKutusu.VurguRengi;
            Color ikinci = Enabled ? Color.FromArgb(Math.Min(255, ana.R + 70), Math.Min(255, ana.G + 30), Math.Min(255, ana.B + 20)) : ana;

            using var yol = YuvarlakYol(alan, 10 * o);
            using (var firca = new LinearGradientBrush(alan, ikinci, ana, LinearGradientMode.Horizontal))
                g.FillPath(firca, yol);
            if (Focused && Enabled)
            {
                using var kenar = new Pen(Color.FromArgb(140, Color.White), 1.5f * o);
                using var ic = YuvarlakYol(RectangleF.Inflate(alan, -3 * o, -3 * o), 8 * o);
                g.DrawPath(kenar, ic);
            }
            TextRenderer.DrawText(g, Text + "  →", Font, Rectangle.Round(alan), ForeColor,
                                  TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
        }
    }

    /// <summary>
    /// Sol tanıtım paneli: mavi-mor renk geçişi, yavaşça süzülen yarı saydam daireler,
    /// işlemci logosu, uygulama adı ve özellik listesi.
    /// </summary>
    private sealed class SolPanel : Panel
    {
        private readonly System.Windows.Forms.Timer _animasyon = new() { Interval = 33 };
        private float _zaman;

        public SolPanel()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer |
                     ControlStyles.ResizeRedraw | ControlStyles.UserPaint, true);
            _animasyon.Tick += (s, e) => { _zaman += 0.033f; Invalidate(); };
            _animasyon.Start();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;
            float o = DeviceDpi / 96f;
            var alan = ClientRectangle;
            if (alan.Width <= 0 || alan.Height <= 0)
                return;

            using (var zemin = new LinearGradientBrush(alan, Color.FromArgb(0, 104, 201), Color.FromArgb(111, 66, 193), 55f))
                g.FillRectangle(zemin, alan);

            // Süzülen daireler
            void Daire(float x, float y, float r, int alfa, float hiz, float faz)
            {
                float dx = MathF.Sin(_zaman * hiz + faz) * 18 * o;
                float dy = MathF.Cos(_zaman * hiz * 0.8f + faz) * 14 * o;
                using var firca = new SolidBrush(Color.FromArgb(alfa, Color.White));
                g.FillEllipse(firca, x + dx - r, y + dy - r, 2 * r, 2 * r);
            }
            Daire(Width * 0.95f, Height * 0.05f, 150 * o, 26, 0.35f, 0f);
            Daire(Width * 0.05f, Height * 0.92f, 120 * o, 22, 0.45f, 1.7f);
            Daire(Width * 0.80f, Height * 0.78f, 55 * o, 30, 0.6f, 3.1f);
            Daire(Width * 0.18f, Height * 0.30f, 26 * o, 34, 0.8f, 4.4f);

            float sol = 44 * o;
            float y0 = 70 * o;
            IslemciLogosu(g, new RectangleF(sol, y0, 64 * o, 64 * o), o);

            using var baslik = new Font("Segoe UI", 21f, FontStyle.Bold);
            using var alt = new Font("Segoe UI", 11f);
            using var madde = new Font("Segoe UI", 11f);
            using var kucuk = new Font("Segoe UI", 9f);
            using var beyaz = new SolidBrush(Color.White);
            using var soluk = new SolidBrush(Color.FromArgb(215, 255, 255, 255));

            float y = y0 + 92 * o;
            var genislik = Width - sol - 30 * o;
            g.DrawString("PC Donanım\nOtomasyonu", baslik, beyaz, new RectangleF(sol, y, genislik, 100 * o));
            y += 92 * o;
            g.DrawString("Yapay zeka destekli satış ve performans yönetimi", alt, soluk, new RectangleF(sol, y, genislik, 50 * o));
            y += 64 * o;

            foreach (var ozellik in new[] { "Parça uyumluluk kontrolü", "Yapay zeka ile sistem önerisi", "Satış, stok ve müşteri takibi" })
            {
                using var daire = new SolidBrush(Color.FromArgb(60, Color.White));
                g.FillEllipse(daire, sol, y + 1 * o, 22 * o, 22 * o);
                using var tik = new Pen(Color.White, 2f * o) { StartCap = LineCap.Round, EndCap = LineCap.Round };
                g.DrawLines(tik, new[]
                {
                    new PointF(sol + 6 * o, y + 12 * o), new PointF(sol + 10 * o, y + 16 * o), new PointF(sol + 16.5f * o, y + 8 * o)
                });
                g.DrawString(ozellik, madde, beyaz, sol + 32 * o, y);
                y += 34 * o;
            }

            g.DrawString($"Dönem Projesi  •  {DateTime.Now.Year}", kucuk, soluk, sol, Height - 40 * o);
        }

        /// <summary>Basit işlemci çipi çizimi (yuvarlak kare + bacaklar + iç çekirdek).</summary>
        private static void IslemciLogosu(Graphics g, RectangleF r, float o)
        {
            using var dolgu = new SolidBrush(Color.FromArgb(50, Color.White));
            using var kalem = new Pen(Color.White, 2.4f * o) { LineJoin = LineJoin.Round, StartCap = LineCap.Round, EndCap = LineCap.Round };
            var govde = RectangleF.Inflate(r, -12 * o, -12 * o);
            using (var yol = YuvarlakYol(govde, 7 * o))
            {
                g.FillPath(dolgu, yol);
                g.DrawPath(kalem, yol);
            }
            var cekirdek = RectangleF.Inflate(govde, -10 * o, -10 * o);
            using (var yol = YuvarlakYol(cekirdek, 3 * o))
            using (var beyaz = new SolidBrush(Color.White))
                g.FillPath(beyaz, yol);

            for (int i = 0; i < 3; i++)
            {
                float t = govde.Left + govde.Width * (0.25f + i * 0.25f);
                float k = govde.Top + govde.Height * (0.25f + i * 0.25f);
                g.DrawLine(kalem, t, r.Top + 2 * o, t, govde.Top);
                g.DrawLine(kalem, t, govde.Bottom, t, r.Bottom - 2 * o);
                g.DrawLine(kalem, r.Left + 2 * o, k, govde.Left, k);
                g.DrawLine(kalem, govde.Right, k, r.Right - 2 * o, k);
            }
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
                _animasyon.Dispose();
            base.Dispose(disposing);
        }
    }

    private static GraphicsPath YuvarlakYol(RectangleF r, float yaricap)
    {
        float cap = Math.Max(1, Math.Min(yaricap * 2, Math.Min(r.Width, r.Height)));
        var yol = new GraphicsPath();
        yol.AddArc(r.X, r.Y, cap, cap, 180, 90);
        yol.AddArc(r.Right - cap, r.Y, cap, cap, 270, 90);
        yol.AddArc(r.Right - cap, r.Bottom - cap, cap, cap, 0, 90);
        yol.AddArc(r.X, r.Bottom - cap, cap, cap, 90, 90);
        yol.CloseFigure();
        return yol;
    }
}
