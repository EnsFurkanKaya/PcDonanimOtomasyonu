using System.Drawing.Drawing2D;
using System.Runtime.InteropServices;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using PcOtomasyon.Business;
using PcOtomasyon.Entities;

namespace PcOtomasyon.UI;

/// <summary>
/// Giriş ekranı. Solda animasyonlu renkli tanıtım paneli, sağda giriş paneli ve kayarak
/// gelen kayıt paneli. 3 hatalı denemede giriş 15 saniye kilitlenir.
/// Kayıt olan hesap "Satış Personeli" olarak açılır ve yönetici onayını bekler.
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
    private readonly Panel _pnlGiris = new() { BackColor = Zemin };
    private readonly Panel _pnlKayit = new() { BackColor = Zemin, Visible = false };

    // Giriş paneli
    private readonly TextEdit _txtKullanici = new();
    private readonly SifreKutusu _sifre = new() { Dock = DockStyle.Top };
    private readonly LabelControl _lblCaps = Etiket(9.5f, Turuncu);
    private readonly LabelControl _lblDurum = Etiket(10.5f, Gri);
    private readonly ModernDugme _btnGiris = new() { Text = "Giriş Yap", Dock = DockStyle.Top };
    private readonly LabelControl _lnkKayit = Etiket(10f, Gri);

    // Kayıt paneli
    private readonly TextEdit _txtAdSoyad = new();
    private readonly TextEdit _txtYeniKullanici = new();
    private readonly SifreKutusu _yeniSifre = new() { Dock = DockStyle.Top };
    private readonly SifreKutusu _yeniSifreTekrar = new() { Dock = DockStyle.Top, IpucuMetni = "Şifrenizi tekrar girin" };
    private readonly LabelControl _lblKayitDurum = Etiket(10.5f, Gri);
    private readonly ModernDugme _btnKayit = new() { Text = "Kayıt Ol", Dock = DockStyle.Top };
    private readonly LabelControl _lnkGiris = Etiket(10f, Gri);

    private readonly Label _btnKapat = new() { Text = "✕", AutoSize = false, TextAlign = ContentAlignment.MiddleCenter, Cursor = Cursors.Hand };
    private readonly System.Windows.Forms.Timer _solma = new() { Interval = 15 };
    private readonly System.Windows.Forms.Timer _kilit = new() { Interval = 250 };
    private readonly System.Windows.Forms.Timer _kaydir = new() { Interval = 15 };

    private int _hataliDeneme;
    private DateTime _kilitBitis;
    private bool _kapaniyor;
    private float _kayma;          // 0 = giriş paneli, 1 = kayıt paneli
    private float _kaymaHedefi;
    private DateTime _sonKare;

    /// <summary>Giriş doğrulandı ve onay animasyonu bitti; ana ekran hazırlanabilir.</summary>
    public event EventHandler? GirisBasarili;

    public bool Basarili { get; private set; }

    public GirisForm()
    {
        Text = "Giriş - PC Donanım Otomasyonu";
        FormBorderStyle = FormBorderStyle.None;
        StartPosition = FormStartPosition.CenterScreen;
        BackColor = Zemin;
        Size = new Size(S(920), S(650));
        Font = new Font("Segoe UI", 10f);
        KeyPreview = true;
        Opacity = 0;
        AcceptButton = _btnGiris;

        Kur();

        _solma.Tick += Solma_Tick;
        _kilit.Tick += (s, e) => KilidiGuncelle();
        _kaydir.Tick += (s, e) => KaydirmaIlerle();
        _btnGiris.Click += (s, e) => GirisYap();
        _btnKayit.Click += (s, e) => KayitOl();
        _sifre.HataAnimasyonuBitti += (s, e) => _sifre.Focus();
        _sifre.BasariAnimasyonuBitti += (s, e) => AnaEkraniHazirla();
        _sifre.SifreDegisti += (s, e) => CapsLockKontrol();
        _yeniSifreTekrar.HataAnimasyonuBitti += (s, e) => _yeniSifreTekrar.Focus();
        _yeniSifreTekrar.BasariAnimasyonuBitti += (s, e) => KayittanGirise();
        KeyUp += (s, e) => CapsLockKontrol();
        _sag.Resize += (s, e) => PanelleriYerlestir();
        Load += (s, e) => PanelleriYerlestir();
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

    private static LabelControl Etiket(string metin, float punto, Color renk, bool kalin = false)
    {
        var etiket = Etiket(punto, renk, kalin);
        etiket.Text = metin;
        return etiket;
    }

    private Panel Bosluk(int yukseklik) => new() { Dock = DockStyle.Top, Height = S(yukseklik), BackColor = Zemin };

    /// <summary>Kenarlıksız metin kutusu + altında odakla renklenen çizgi.</summary>
    private CizgiliKutu CizgiliMetin(TextEdit metin, string ipucu)
    {
        metin.Dock = DockStyle.Fill;
        metin.Properties.BorderStyle = BorderStyles.NoBorder;
        metin.Properties.AutoHeight = false;
        metin.Properties.NullValuePrompt = ipucu;
        metin.Properties.NullValuePromptShowForEmptyValue = true;
        metin.Properties.Appearance.Font = new Font("Segoe UI", 12.5f);
        metin.Properties.Appearance.BackColor = Zemin;
        metin.Properties.Appearance.ForeColor = Koyu;
        metin.Properties.Appearance.Options.UseFont = true;
        metin.Properties.Appearance.Options.UseBackColor = true;
        metin.Properties.Appearance.Options.UseForeColor = true;
        metin.Properties.AppearanceFocused.BackColor = Zemin;
        metin.Properties.AppearanceFocused.Options.UseBackColor = true;

        var kutu = new CizgiliKutu { Dock = DockStyle.Top, Height = S(46), Padding = new Padding(0, 0, 0, S(6)) };
        kutu.Controls.Add(metin);
        metin.Enter += (s, e) => kutu.Aktif = true;
        metin.Leave += (s, e) => kutu.Aktif = false;
        return kutu;
    }

    /// <summary>Dock=Top kontrolleri yukarıdan aşağı verilen sırayla dizer.</summary>
    private static void Diz(Panel panel, params Control[] sira)
    {
        foreach (var kontrol in Enumerable.Reverse(sira))
            panel.Controls.Add(kontrol);
        for (int i = 0; i < sira.Length; i++)
            sira[i].TabIndex = i;
    }

    private static void Baglanti(LabelControl etiket, Action tiklama)
    {
        etiket.Cursor = Cursors.Hand;
        etiket.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
        etiket.Click += (s, e) => tiklama();
    }

    private void Kur()
    {
        _sol.Dock = DockStyle.Left;
        _sol.Width = S(400);
        foreach (var panel in new[] { _pnlGiris, _pnlKayit })
        {
            panel.Padding = new Padding(S(56), S(40), S(56), S(20));
            panel.MouseDown += Surukle;
            _sag.Controls.Add(panel);
        }

        // ---- Giriş paneli
        _sifre.Height = S(64);
        _sifre.Font = new Font("Segoe UI", 12.5f);
        _btnGiris.Height = S(48);
        _btnGiris.Font = new Font("Segoe UI", 12f, FontStyle.Bold);
        _lblCaps.Text = " ";
        _lblDurum.Text = " ";
        _lnkKayit.Text = "Hesabın yok mu?  <b><color=0,120,212>Kayıt ol</color></b>";
        Baglanti(_lnkKayit, () => PanelGoster(kayit: true));

        var lblIpucu = Etiket("Örnek hesaplar:  <b>admin</b> / admin123   •   <b>satis</b> / satis123", 9f, Color.FromArgb(160, 165, 172));
        lblIpucu.Dock = DockStyle.Bottom;
        _pnlGiris.Controls.Add(lblIpucu);
        Diz(_pnlGiris,
            Etiket("Hoş geldin 👋", 22f, Koyu, kalin: true), Bosluk(4),
            Etiket("Devam etmek için hesabınla giriş yap.", 11f, Gri), Bosluk(34),
            Etiket("KULLANICI ADI", 9.5f, Gri, kalin: true), Bosluk(2),
            CizgiliMetin(_txtKullanici, "Kullanıcı adınızı girin"), Bosluk(22),
            Etiket("ŞİFRE", 9.5f, Gri, kalin: true), _sifre, _lblCaps, Bosluk(14),
            _btnGiris, Bosluk(16), _lnkKayit, Bosluk(14), _lblDurum);

        // ---- Kayıt paneli
        foreach (var kutu in new[] { _yeniSifre, _yeniSifreTekrar })
        {
            kutu.Height = S(60);
            kutu.Font = new Font("Segoe UI", 12.5f);
        }
        _yeniSifre.IpucuMetni = "En az 6 karakter";
        _btnKayit.Height = S(48);
        _btnKayit.Font = new Font("Segoe UI", 12f, FontStyle.Bold);
        _lblKayitDurum.Text = " ";
        _lnkGiris.Text = "Zaten hesabın var mı?  <b><color=0,120,212>Giriş yap</color></b>";
        Baglanti(_lnkGiris, () => PanelGoster(kayit: false));

        Diz(_pnlKayit,
            Etiket("Hesap oluştur ✨", 20f, Koyu, kalin: true), Bosluk(2),
            Etiket("Satış personeli hesabı açılır. Yönetici onayladıktan sonra giriş yapabilirsin.", 10f, Gri), Bosluk(16),
            Etiket("AD SOYAD", 9.5f, Gri, kalin: true),
            CizgiliMetin(_txtAdSoyad, "Adınız ve soyadınız"), Bosluk(10),
            Etiket("KULLANICI ADI", 9.5f, Gri, kalin: true),
            CizgiliMetin(_txtYeniKullanici, "ör. ayse.yilmaz"), Bosluk(10),
            Etiket("ŞİFRE", 9.5f, Gri, kalin: true), _yeniSifre,
            Etiket("ŞİFRE (TEKRAR)", 9.5f, Gri, kalin: true), _yeniSifreTekrar, Bosluk(12),
            _btnKayit, Bosluk(12), _lnkGiris, Bosluk(8), _lblKayitDurum);

        // Sağ üstte kapatma düğmesi
        _btnKapat.Font = new Font("Segoe UI", 12f);
        _btnKapat.ForeColor = Gri;
        _btnKapat.BackColor = Zemin;
        _btnKapat.Size = new Size(S(44), S(36));
        _btnKapat.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        _btnKapat.MouseEnter += (s, e) => { _btnKapat.BackColor = SifreKutusu.HataRengi; _btnKapat.ForeColor = Color.White; };
        _btnKapat.MouseLeave += (s, e) => { _btnKapat.BackColor = Zemin; _btnKapat.ForeColor = Gri; };
        _btnKapat.Click += (s, e) => Close();

        Controls.Add(_sag);
        Controls.Add(_sol);
        Controls.Add(_btnKapat);
        _btnKapat.Location = new Point(ClientSize.Width - _btnKapat.Width, 0);
        _btnKapat.BringToFront();

        // Kenarlıksız pencere sol panelden ve boş alanlardan sürüklenerek taşınabilir
        _sol.MouseDown += Surukle;
        _sag.MouseDown += Surukle;
        PanelleriYerlestir();
    }

    // ---------------------------------------------------------------- Panel geçişi

    private void PanelleriYerlestir()
    {
        int w = _sag.ClientSize.Width;
        int h = _sag.ClientSize.Height;
        _pnlGiris.Bounds = new Rectangle((int)(-_kayma * w), 0, w, h);
        _pnlKayit.Bounds = new Rectangle((int)((1 - _kayma) * w), 0, w, h);
    }

    /// <summary>Giriş ve kayıt panelleri arasında yatay kayarak geçiş.</summary>
    private void PanelGoster(bool kayit)
    {
        if (_sifre.Mesgul || _yeniSifreTekrar.Mesgul || _kapaniyor)
            return;
        _kaymaHedefi = kayit ? 1 : 0;
        _pnlGiris.Visible = true;
        _pnlKayit.Visible = true;
        AcceptButton = kayit ? _btnKayit : _btnGiris;
        _sonKare = DateTime.Now;
        _kaydir.Start();
    }

    private void KaydirmaIlerle()
    {
        var simdi = DateTime.Now;
        float dt = Math.Clamp((float)(simdi - _sonKare).TotalSeconds, 0.001f, 0.05f);
        _sonKare = simdi;

        _kayma += (_kaymaHedefi - _kayma) * (1 - MathF.Exp(-14f * dt));
        if (Math.Abs(_kaymaHedefi - _kayma) < 0.002f)
        {
            _kayma = _kaymaHedefi;
            _kaydir.Stop();
            bool kayit = _kayma > 0.5f;
            _pnlGiris.Visible = !kayit;
            _pnlKayit.Visible = kayit;
            if (kayit)
                _txtAdSoyad.Focus();
            else if (_txtKullanici.Text.Length > 0)
                _sifre.Focus();
            else
                _txtKullanici.Focus();
        }
        PanelleriYerlestir();
        _sag.Update();
    }

    // ---------------------------------------------------------------- Giriş

    private void GirisYap()
    {
        if (_sifre.Mesgul || _kapaniyor || DateTime.Now < _kilitBitis)
            return;

        string ad = _txtKullanici.Text.Trim();
        if (ad.Length == 0)
        {
            DurumYaz(_lblDurum, "Kullanıcı adını girin.", SifreKutusu.HataRengi);
            _txtKullanici.Focus();
            return;
        }
        if (_sifre.Sifre.Length == 0)
        {
            DurumYaz(_lblDurum, "Şifrenizi girin.", Gri);
            _sifre.Focus();
            return;
        }

        try
        {
            UseWaitCursor = true;
            _servis.GirisYap(ad, _sifre.Sifre);
            UseWaitCursor = false;

            DurumYaz(_lblDurum, "<b>Giriş başarılı.</b>", SifreKutusu.BasariRengi);
            _txtKullanici.Enabled = false;
            _btnGiris.Enabled = false;
            _lnkKayit.Enabled = false;
            _sifre.BasariGoster();
        }
        catch (IsKuraliException ex)
        {
            UseWaitCursor = false;
            _hataliDeneme++;
            int kalan = HakSayisi - _hataliDeneme;
            if (kalan > 0)
            {
                DurumYaz(_lblDurum, $"<b>{ex.Message}</b><br>Kalan deneme hakkı: {kalan}", SifreKutusu.HataRengi);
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
    /// Onay işareti ekranda dururken ana ekran hazırlanır. Ana ekran açılınca
    /// bu pencere <see cref="SolarakKapat"/> ile kapanır (araya ikinci bir yükleme ekranı girmez).
    /// </summary>
    private void AnaEkraniHazirla()
    {
        Basarili = true;
        DurumYaz(_lblDurum, $"<b>Hoş geldin, {Oturum.Aktif?.AdSoyad}!</b><br>Ana ekran açılıyor...", SifreKutusu.BasariRengi);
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

    // ---------------------------------------------------------------- Kayıt

    private void KayitOl()
    {
        if (_yeniSifreTekrar.Mesgul || _yeniSifre.Mesgul)
            return;

        if (string.IsNullOrWhiteSpace(_txtAdSoyad.Text))
        {
            DurumYaz(_lblKayitDurum, "Ad soyad girin.", SifreKutusu.HataRengi);
            _txtAdSoyad.Focus();
            return;
        }
        if (string.IsNullOrWhiteSpace(_txtYeniKullanici.Text))
        {
            DurumYaz(_lblKayitDurum, "Bir kullanıcı adı seçin.", SifreKutusu.HataRengi);
            _txtYeniKullanici.Focus();
            return;
        }
        if (_yeniSifre.Sifre.Length < 6)
        {
            DurumYaz(_lblKayitDurum, "<b>Şifre en az 6 karakter olmalı.</b>", SifreKutusu.HataRengi);
            _yeniSifre.HataGoster();
            return;
        }
        if (_yeniSifre.Sifre != _yeniSifreTekrar.Sifre)
        {
            DurumYaz(_lblKayitDurum, "<b>Şifreler birbiriyle aynı değil.</b> Tekrar girin.", SifreKutusu.HataRengi);
            _yeniSifreTekrar.HataGoster();
            return;
        }

        try
        {
            _servis.KayitOl(_txtAdSoyad.Text, _txtYeniKullanici.Text, _yeniSifre.Sifre);
            DurumYaz(_lblKayitDurum, "<b>Hesabın oluşturuldu!</b><br>Yönetici onayladıktan sonra giriş yapabilirsin.", SifreKutusu.BasariRengi);
            _btnKayit.Enabled = false;
            _yeniSifre.BasariGoster();
            _yeniSifreTekrar.BasariGoster();
        }
        catch (Exception ex) when (ex is IsKuraliException or DogrulamaException)
        {
            DurumYaz(_lblKayitDurum, $"<b>{ex.Message}</b>", SifreKutusu.HataRengi);
        }
        catch (Exception ex)
        {
            Mesaj.Hata(ex);
        }
    }

    /// <summary>Kayıt başarılı: kısa bir bekleyişten sonra girişe dön, kullanıcı adını hazır yaz.</summary>
    private void KayittanGirise()
    {
        var bekle = new System.Windows.Forms.Timer { Interval = 1400 };
        bekle.Tick += (s, e) =>
        {
            bekle.Stop();
            bekle.Dispose();
            _txtKullanici.Text = _txtYeniKullanici.Text.Trim().ToLowerInvariant();
            DurumYaz(_lblDurum, "Hesabın oluşturuldu, yönetici onayından sonra giriş yapabilirsin.", SifreKutusu.BasariRengi);

            _txtAdSoyad.Text = _txtYeniKullanici.Text = string.Empty;
            _yeniSifre.Temizle();
            _yeniSifreTekrar.Temizle();
            _btnKayit.Enabled = true;
            DurumYaz(_lblKayitDurum, " ", Gri);
            PanelGoster(kayit: false);
        };
        bekle.Start();
    }

    // ---------------------------------------------------------------- Yardımcılar

    private void KilidiGuncelle()
    {
        int kalan = (int)Math.Ceiling((_kilitBitis - DateTime.Now).TotalSeconds);
        if (kalan <= 0)
        {
            _kilit.Stop();
            _hataliDeneme = 0;
            _btnGiris.Enabled = true;
            DurumYaz(_lblDurum, "Tekrar deneyebilirsiniz.", Gri);
            return;
        }
        DurumYaz(_lblDurum, $"<b>Çok fazla hatalı deneme.</b><br>{kalan} saniye sonra tekrar deneyin.", SifreKutusu.HataRengi);
    }

    private static void DurumYaz(LabelControl etiket, string metin, Color renk)
    {
        etiket.Appearance.ForeColor = renk;
        etiket.Text = metin;
    }

    private void CapsLockKontrol()
        => _lblCaps.Text = IsKeyLocked(Keys.CapsLock) ? "⇪ Caps Lock açık" : " ";

    /// <summary>Açılışta belirme, başarılı girişten sonra solarak kapanma.</summary>
    private void Solma_Tick(object? sender, EventArgs e)
    {
        if (_kapaniyor)
        {
            Opacity = Math.Max(0, Opacity - 0.12);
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
            _kaydir.Dispose();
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
