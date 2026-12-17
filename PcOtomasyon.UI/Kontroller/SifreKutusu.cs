using System.ComponentModel;
using System.Drawing.Drawing2D;
using System.Text;

namespace PcOtomasyon.UI;

/// <summary>
/// Animasyonlu şifre kutusu. Her karakter bir nokta olarak "pıt" diye belirir.
/// <list type="bullet">
/// <item>Şifre yanlışsa: noktalar ve alttaki çizgi kızarır, çizgi gerilmiş bir ip gibi titrer,
/// noktalar zıplayıp dağılır ve kutu temizlenir.</item>
/// <item>Şifre doğruysa: noktalar yeşerir, ortada bir çemberde toplanır, çemberin etrafı
/// çizilir ve içine onay işareti gelir.</item>
/// </list>
/// Tamamen kodla çizilir; animasyon yalnızca hareket varken çalışır.
/// </summary>
[ToolboxItem(false)]
public class SifreKutusu : Control
{
    private enum Durum { Normal, Titreme, Dagilma, Toplanma }

    private sealed class Nokta
    {
        public PointF Konum;
        public float Olcek;
        public float OlcekHizi;
        public float Alfa = 1f;
        public PointF Hiz;
    }

    public static readonly Color VurguRengi = Color.FromArgb(0, 120, 212);
    public static readonly Color HataRengi = Color.FromArgb(229, 57, 53);
    public static readonly Color BasariRengi = Color.FromArgb(46, 160, 67);

    private const float TitremeSuresi = 0.55f;
    private const float DagilmaSuresi = 0.75f;
    private const float ToplanmaSuresi = 1.35f;

    private readonly List<Nokta> _noktalar = new();
    private readonly StringBuilder _sifre = new();
    private readonly System.Windows.Forms.Timer _zamanlayici = new() { Interval = 15 };
    private readonly System.Windows.Forms.Timer _imlec = new() { Interval = 530 };
    private readonly Random _rastgele = new();

    private Durum _durum = Durum.Normal;
    private DateTime _sonKare;
    private float _sure;          // geçerli aşamada geçen süre (sn)
    private float _dalgaSuresi;   // titreme başından beri geçen süre (sn)
    private float _hataOrani;     // 0 = normal renk, 1 = tam kırmızı
    private float _basariOrani;   // 0 = normal renk, 1 = tam yeşil
    private float _donus;         // toplanırken çemberin dönüş açısı
    private bool _imlecGorunur = true;
    private bool _basariBildirildi;

    public SifreKutusu()
    {
        SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer |
                 ControlStyles.ResizeRedraw | ControlStyles.UserPaint | ControlStyles.Selectable |
                 ControlStyles.SupportsTransparentBackColor, true);
        TabStop = true;
        Cursor = Cursors.IBeam;
        BackColor = Color.White;
        _zamanlayici.Tick += (s, e) => Ilerle();
        _imlec.Tick += (s, e) => { _imlecGorunur = !_imlecGorunur; Invalidate(); };
    }

    // ---------------------------------------------------------------- Dış kullanım

    [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public string Sifre => _sifre.ToString();

    /// <summary>Animasyon sürerken yazı yazılamaz.</summary>
    [Browsable(false)]
    public bool Mesgul => _durum != Durum.Normal;

    public Color NoktaRengi { get; set; } = Color.FromArgb(33, 37, 41);
    public Color CizgiRengi { get; set; } = Color.FromArgb(206, 212, 218);
    public string IpucuMetni { get; set; } = "Şifrenizi girin";

    public event EventHandler? SifreDegisti;
    public event EventHandler? HataAnimasyonuBitti;
    public event EventHandler? BasariAnimasyonuBitti;

    /// <summary>Yanlış şifre: titret, dağıt, temizle.</summary>
    public void HataGoster()
    {
        _durum = Durum.Titreme;
        _sure = 0;
        _dalgaSuresi = 0;
        Baslat();
    }

    /// <summary>Doğru şifre: noktaları çemberde topla, onay işareti çiz.</summary>
    public void BasariGoster()
    {
        _durum = Durum.Toplanma;
        _sure = 0;
        _donus = 0;
        _basariBildirildi = false;
        _imlec.Stop();
        Baslat();
    }

    public void Temizle()
    {
        _sifre.Clear();
        _noktalar.Clear();
        _durum = Durum.Normal;
        _basariOrani = 0;
        Invalidate();
        SifreDegisti?.Invoke(this, EventArgs.Empty);
    }

    // ---------------------------------------------------------------- Ölçüler

    private float O => DeviceDpi / 96f;
    private float Kenar => 4 * O;
    private float Aralik => 18 * O;
    private float Yaricap => 5 * O;
    private float CizgiY => Height - 4 * O;
    private float NoktaY => Height - 20 * O;
    private PointF Merkez => new(Width / 2f, Height / 2f - 4 * O);

    private int MaksUzunluk => Math.Clamp((int)((Width - 2 * Kenar - 12 * O) / Aralik), 1, 32);

    private float CemberYaricapi
    {
        get
        {
            int n = Math.Max(_noktalar.Count, 1);
            float gereken = n * Yaricap * 2.6f / (2 * MathF.PI);
            float enAz = 15 * O;
            float enCok = Math.Max(enAz, Height / 2f - 15 * O);   // dış çember kutuya sığsın
            return Math.Clamp(gereken, enAz, enCok);
        }
    }

    private PointF Hedef(int sira)
    {
        if (_durum == Durum.Toplanma)
        {
            int n = _noktalar.Count;
            float aci = -MathF.PI / 2 + 2 * MathF.PI * sira / Math.Max(n, 1) + _donus;
            var m = Merkez;
            float r = CemberYaricapi;
            return new PointF(m.X + r * MathF.Cos(aci), m.Y + r * MathF.Sin(aci));
        }
        return new PointF(Kenar + Yaricap + sira * Aralik, NoktaY);
    }

    /// <summary>Titreyen ipin x noktasındaki dikey sapması.</summary>
    private float Dalga(float x)
    {
        if (_durum is not (Durum.Titreme or Durum.Dagilma))
            return 0;
        float t = _dalgaSuresi;
        float u = Math.Clamp((x - Kenar) / Math.Max(1, Width - 2 * Kenar), 0, 1);
        float uclar = MathF.Min(1, MathF.Min(u, 1 - u) * 10);        // iki uç sabit, ip gibi
        float genlik = 11 * O * MathF.Exp(-3.2f * t);
        float dalgaBoyu = 70 * O;
        return genlik * uclar *
               (MathF.Sin(2 * MathF.PI * x / dalgaBoyu - 2 * MathF.PI * 6.5f * t) * 0.7f +
                MathF.Sin(MathF.PI * u) * MathF.Cos(2 * MathF.PI * 9f * t) * 0.5f);
    }

    /// <summary>Titreme anında tüm kutunun yatay sarsıntısı.</summary>
    private float Sarsinti => _durum == Durum.Titreme
        ? 7 * O * MathF.Exp(-6f * _dalgaSuresi) * MathF.Sin(2 * MathF.PI * 11f * _dalgaSuresi)
        : 0;

    // ---------------------------------------------------------------- Klavye ve fare

    protected override void OnKeyPress(KeyPressEventArgs e)
    {
        base.OnKeyPress(e);
        e.Handled = true;
        if (Mesgul)
            return;
        if (e.KeyChar == '\b')
            SonuSil();
        else if (!char.IsControl(e.KeyChar))
            Ekle(e.KeyChar.ToString());
    }

    protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
    {
        if (keyData == (Keys.Control | Keys.V))
        {
            if (!Mesgul && Clipboard.ContainsText())
                Ekle(new string(Clipboard.GetText().Where(c => !char.IsControl(c)).ToArray()));
            return true;
        }
        if (keyData == (Keys.Control | Keys.Back) && !Mesgul)
        {
            Temizle();
            return true;
        }
        return base.ProcessCmdKey(ref msg, keyData);
    }

    private void Ekle(string metin)
    {
        foreach (char c in metin)
        {
            if (_sifre.Length >= MaksUzunluk)
                break;
            _sifre.Append(c);
            var hedef = Hedef(_noktalar.Count);
            _noktalar.Add(new Nokta { Konum = new PointF(hedef.X, hedef.Y + 8 * O), Olcek = 0 });
        }
        _imlecGorunur = true;
        Baslat();
        SifreDegisti?.Invoke(this, EventArgs.Empty);
    }

    private void SonuSil()
    {
        if (_sifre.Length == 0)
            return;
        _sifre.Length--;
        _noktalar.RemoveAt(_noktalar.Count - 1);
        _imlecGorunur = true;
        Invalidate();
        SifreDegisti?.Invoke(this, EventArgs.Empty);
    }

    protected override void OnMouseDown(MouseEventArgs e)
    {
        base.OnMouseDown(e);
        Focus();
    }

    protected override void OnGotFocus(EventArgs e)
    {
        base.OnGotFocus(e);
        _imlecGorunur = true;
        if (!Mesgul)
            _imlec.Start();
        Invalidate();
    }

    protected override void OnLostFocus(EventArgs e)
    {
        base.OnLostFocus(e);
        _imlec.Stop();
        Invalidate();
    }

    // ---------------------------------------------------------------- Animasyon

    private void Baslat()
    {
        _sonKare = DateTime.Now;
        if (!_zamanlayici.Enabled)
            _zamanlayici.Start();
        Invalidate();
    }

    private static float Yaklas(float mevcut, float hedef, float hiz, float dt)
        => mevcut + (hedef - mevcut) * (1 - MathF.Exp(-hiz * dt));

    private void Ilerle()
    {
        var simdi = DateTime.Now;
        float dt = Math.Clamp((float)(simdi - _sonKare).TotalSeconds, 0.001f, 0.05f);
        _sonKare = simdi;
        _sure += dt;
        bool hareketVar = true;

        switch (_durum)
        {
            case Durum.Normal:
                hareketVar = NoktalariYerlestir(dt, konumHizi: 22);
                _hataOrani = Yaklas(_hataOrani, 0, 2.2f, dt);
                hareketVar |= _hataOrani > 0.01f;
                break;

            case Durum.Titreme:
                _dalgaSuresi += dt;
                _hataOrani = Yaklas(_hataOrani, 1, 25, dt);
                for (int i = 0; i < _noktalar.Count; i++)
                {
                    var n = _noktalar[i];
                    float x = Hedef(i).X;
                    n.Konum = new PointF(x, NoktaY + Dalga(x) * 1.25f);
                }
                if (_sure >= TitremeSuresi)
                    DagilmayaGec();
                break;

            case Durum.Dagilma:
                _dalgaSuresi += dt;
                foreach (var n in _noktalar)
                {
                    n.Hiz = new PointF(n.Hiz.X * (1 - 0.8f * dt), n.Hiz.Y + 1300 * O * dt);   // yerçekimi
                    n.Konum = new PointF(n.Konum.X + n.Hiz.X * dt, n.Konum.Y + n.Hiz.Y * dt);
                    n.Alfa = Math.Max(0, n.Alfa - dt * 1.6f);
                    n.Olcek = Math.Max(0.2f, n.Olcek - dt * 0.6f);
                }
                if (_sure >= DagilmaSuresi)
                {
                    _sifre.Clear();
                    _noktalar.Clear();
                    _durum = Durum.Normal;
                    _sure = 0;
                    if (Focused)
                        _imlec.Start();
                    SifreDegisti?.Invoke(this, EventArgs.Empty);
                    HataAnimasyonuBitti?.Invoke(this, EventArgs.Empty);
                }
                break;

            case Durum.Toplanma:
                _donus += dt * 4.5f * MathF.Max(0, 1 - _sure / 0.9f);
                _basariOrani = Yaklas(_basariOrani, 1, 7, dt);
                _hataOrani = Yaklas(_hataOrani, 0, 8, dt);
                NoktalariYerlestir(dt, konumHizi: 9);
                if (_sure >= ToplanmaSuresi && !_basariBildirildi)
                {
                    _basariBildirildi = true;
                    _zamanlayici.Stop();
                    Invalidate();
                    BasariAnimasyonuBitti?.Invoke(this, EventArgs.Empty);
                    return;
                }
                break;
        }

        if (!hareketVar)
            _zamanlayici.Stop();
        Invalidate();
    }

    /// <summary>Noktaları hedeflerine yaklaştırır, ölçeği yaylı (hafif taşan) şekilde 1'e getirir.</summary>
    private bool NoktalariYerlestir(float dt, float konumHizi)
    {
        bool hareket = false;
        for (int i = 0; i < _noktalar.Count; i++)
        {
            var n = _noktalar[i];
            var h = Hedef(i);
            n.Konum = new PointF(Yaklas(n.Konum.X, h.X, konumHizi, dt), Yaklas(n.Konum.Y, h.Y, konumHizi, dt));

            n.OlcekHizi += ((1 - n.Olcek) * 420 - n.OlcekHizi * 16) * dt;
            n.Olcek += n.OlcekHizi * dt;
            n.Alfa = 1;

            if (Math.Abs(n.Konum.X - h.X) > 0.3f || Math.Abs(n.Konum.Y - h.Y) > 0.3f ||
                Math.Abs(1 - n.Olcek) > 0.01f || Math.Abs(n.OlcekHizi) > 0.05f)
                hareket = true;
            else
            {
                n.Olcek = 1;
                n.OlcekHizi = 0;
            }
        }
        return hareket;
    }

    private void DagilmayaGec()
    {
        _durum = Durum.Dagilma;
        _sure = 0;
        foreach (var n in _noktalar)
        {
            float yatay = (float)(_rastgele.NextDouble() * 2 - 1) * 260 * O;
            float dikey = -(float)(_rastgele.NextDouble() * 280 + 160) * O;   // önce yukarı zıpla
            n.Hiz = new PointF(yatay, dikey);
        }
        if (_noktalar.Count == 0)
            _sure = DagilmaSuresi - 0.25f;
    }

    // ---------------------------------------------------------------- Çizim

    private static Color Karistir(Color a, Color b, float oran)
    {
        oran = Math.Clamp(oran, 0, 1);
        return Color.FromArgb(
            (int)(a.A + (b.A - a.A) * oran),
            (int)(a.R + (b.R - a.R) * oran),
            (int)(a.G + (b.G - a.G) * oran),
            (int)(a.B + (b.B - a.B) * oran));
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        var g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.TranslateTransform(Sarsinti, 0);

        Color cizgi = Karistir(Focused ? VurguRengi : CizgiRengi, HataRengi, _hataOrani);
        cizgi = Karistir(cizgi, BasariRengi, _basariOrani);
        Color nokta = Karistir(Karistir(NoktaRengi, HataRengi, _hataOrani), BasariRengi, _basariOrani);

        CizgiyiCiz(g, cizgi);

        // Boşken ipucu yazısı
        if (_noktalar.Count == 0 && _durum == Durum.Normal && !Focused)
        {
            TextRenderer.DrawText(g, IpucuMetni, Font,
                new Rectangle((int)Kenar, (int)(NoktaY - 14 * O), Width, (int)(28 * O)),
                Color.FromArgb(150, 156, 164), TextFormatFlags.VerticalCenter | TextFormatFlags.Left);
        }

        foreach (var n in _noktalar)
        {
            float r = Yaricap * Math.Max(0, n.Olcek);
            if (r <= 0.1f || n.Alfa <= 0)
                continue;
            using var firca = new SolidBrush(Color.FromArgb((int)(255 * n.Alfa), nokta));
            g.FillEllipse(firca, n.Konum.X - r, n.Konum.Y - r, 2 * r, 2 * r);
        }

        // Yanıp sönen imleç
        if (Focused && _durum == Durum.Normal && _imlecGorunur)
        {
            float x = _noktalar.Count == 0 ? Kenar + 1 : Hedef(_noktalar.Count - 1).X + Yaricap + 5 * O;
            using var kalem = new Pen(VurguRengi, 1.6f * O);
            g.DrawLine(kalem, x, NoktaY - 11 * O, x, NoktaY + 11 * O);
        }

        if (_durum == Durum.Toplanma)
            BasariIsaretiniCiz(g);
    }

    private void CizgiyiCiz(Graphics g, Color renk)
    {
        float kalinlik = (Focused || _hataOrani > 0.05f || _basariOrani > 0.05f ? 2f : 1.2f) * O;
        int alfa = (int)(255 * (1 - 0.75f * _basariOrani));     // başarıda çizgi silikleşir
        using var kalem = new Pen(Color.FromArgb(alfa, renk), kalinlik) { LineJoin = LineJoin.Round };

        if (_durum is Durum.Titreme or Durum.Dagilma)
        {
            var noktalar = new List<PointF>();
            for (float x = Kenar; x <= Width - Kenar; x += 3 * O)
                noktalar.Add(new PointF(x, CizgiY + Dalga(x)));
            noktalar.Add(new PointF(Width - Kenar, CizgiY));
            if (noktalar.Count > 1)
                g.DrawCurve(kalem, noktalar.ToArray(), 0.4f);
        }
        else
        {
            g.DrawLine(kalem, Kenar, CizgiY, Width - Kenar, CizgiY);
        }
    }

    private void BasariIsaretiniCiz(Graphics g)
    {
        var m = Merkez;
        float r = CemberYaricapi;

        // Noktaların etrafına çember çizilir
        float cember = Math.Clamp((_sure - 0.35f) / 0.45f, 0, 1);
        if (cember > 0)
        {
            float R = r + Yaricap + 5 * O;
            using var kalem = new Pen(BasariRengi, 2.4f * O) { StartCap = LineCap.Round, EndCap = LineCap.Round };
            g.DrawArc(kalem, m.X - R, m.Y - R, 2 * R, 2 * R, -90, 360 * cember);
        }

        // İçine onay işareti
        float onay = Math.Clamp((_sure - 0.7f) / 0.3f, 0, 1);
        if (onay > 0)
        {
            float s = (r - Yaricap) * 0.95f;
            var p1 = new PointF(m.X - s * 0.55f, m.Y + s * 0.02f);
            var p2 = new PointF(m.X - s * 0.12f, m.Y + s * 0.45f);
            var p3 = new PointF(m.X + s * 0.6f, m.Y - s * 0.42f);
            using var kalem = new Pen(BasariRengi, 2.6f * O) { StartCap = LineCap.Round, EndCap = LineCap.Round, LineJoin = LineJoin.Round };
            if (onay < 0.4f)
            {
                float k = onay / 0.4f;
                g.DrawLine(kalem, p1, new PointF(p1.X + (p2.X - p1.X) * k, p1.Y + (p2.Y - p1.Y) * k));
            }
            else
            {
                float k = (onay - 0.4f) / 0.6f;
                g.DrawLines(kalem, new[] { p1, p2, new PointF(p2.X + (p3.X - p2.X) * k, p2.Y + (p3.Y - p2.Y) * k) });
            }
        }
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            _zamanlayici.Dispose();
            _imlec.Dispose();
        }
        base.Dispose(disposing);
    }
}
