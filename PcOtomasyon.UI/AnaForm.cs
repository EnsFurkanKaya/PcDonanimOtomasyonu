using DevExpress.XtraBars;
using DevExpress.XtraBars.FluentDesignSystem;
using DevExpress.XtraBars.Navigation;
using DevExpress.XtraEditors;
using PcOtomasyon.Business;

namespace PcOtomasyon.UI;

/// <summary>
/// Uygulamanın ana penceresi (Fluent tasarım). Solda ikonlu menü, sağda seçilen ekran,
/// üst başlık çubuğunda tarih ve tema seçiciler bulunur.
/// Açılışta sadece gösterge paneli hazırlanır; diğer ekranlar ana ekran göründükten sonra
/// arka planda tek tek oluşturulur ve tekrar kullanılır. Böylece hem açılış hızlı olur
/// hem de menüde gezinirken bekleme ve takılma olmaz.
/// </summary>
public partial class AnaForm : FluentDesignForm
{
    private const string UygulamaAdi = "PC Donanım Satış ve Performans Otomasyonu";

    private readonly Dictionary<Type, XtraForm> _ekranlar = new();

    // Açılışta önceden hazırlanan ekranlar
    private static readonly Type[] TumEkranlar =
    {
        typeof(PanoForm), typeof(UrunListeForm), typeof(KategoriMarkaForm), typeof(SatisForm),
        typeof(SatisGecmisiForm), typeof(MusteriListeForm), typeof(SistemAnalizForm), typeof(PcAsistaniForm),
        typeof(KullaniciListeForm)
    };

    // Sadece yöneticinin açabildiği ekranlar
    private static readonly Type[] YoneticiEkranlari = { typeof(KategoriMarkaForm), typeof(KullaniciListeForm) };

    private XtraForm? _aktifEkran;

    public AnaForm()
    {
        InitializeComponent();
        IkonlariAta();
        CiftTamponla(icerik);
        FormClosing += (s, e) => TemaAyarlari.Kaydet();
        OturumBilgisiniEkle();
        MenuyuYetkiyeGoreAyarla();
    }

    /// <summary>
    /// Yönetici menüde "Yönetim > Kullanıcılar"ı görür; satış personeli Kategori/Marka ekranını görmez.
    /// </summary>
    private void MenuyuYetkiyeGoreAyarla()
    {
        aceKategoriMarka.Visible = Yetki.Yonetici;
        if (!Yetki.Yonetici)
            return;

        var aceKullanicilar = new AccordionControlElement { Text = "Kullanıcılar", Style = ElementStyle.Item };
        aceKullanicilar.ImageOptions.SvgImage = Ikonlar.Kullanicilar;
        aceKullanicilar.ImageOptions.SvgImageSize = new Size(24, 24);
        aceKullanicilar.Click += (s, e) => EkranAc<KullaniciListeForm>();

        var aceYonetim = new AccordionControlElement { Text = "Yönetim", Expanded = true };
        aceYonetim.Elements.Add(aceKullanicilar);
        menu.Elements.Add(aceYonetim);
    }

    /// <summary>Başlık çubuğuna giriş yapan kullanıcıyı ve "Oturumu kapat" düğmesini ekler.</summary>
    private void OturumBilgisiniEkle()
    {
        if (Oturum.Aktif is not { } kullanici)
            return;

        var bsiKullanici = new BarStaticItem { Caption = $"👤 {kullanici.AdSoyad}  ({kullanici.RolAdi})" };
        var bbiCikis = new BarButtonItem { Caption = "Oturumu kapat", Hint = "Giriş ekranına dön" };
        bbiCikis.ItemClick += (s, e) =>
        {
            if (!Mesaj.Onay("Oturum kapatılıp giriş ekranına dönülsün mü?"))
                return;
            new KullaniciServis().OturumuKapat();
            TemaAyarlari.Kaydet();
            Application.Restart();
        };
        baslikCubugu.Items.AddRange(new BarItem[] { bsiKullanici, bbiCikis });
        baslikCubugu.TitleItemLinks.Add(bsiKullanici);
        baslikCubugu.TitleItemLinks.Add(bbiCikis);
    }

    private void IkonlariAta()
    {
        var ikonlar = new (AccordionControlElement Eleman, DevExpress.Utils.Svg.SvgImage? Ikon)[]
        {
            (acePano, Ikonlar.AnaSayfa),
            (aceUrunler, Ikonlar.Urunler),
            (aceKritikStok, Ikonlar.KritikStok),
            (aceKategoriMarka, Ikonlar.KategoriMarka),
            (aceYeniSatis, Ikonlar.YeniSatis),
            (aceSatisGecmisi, Ikonlar.SatisGecmisi),
            (aceMusteriler, Ikonlar.Musteriler),
            (aceSistemAnalizi, Ikonlar.SistemAnalizi),
            (acePcAsistani, Ikonlar.YapayZeka)
        };
        foreach (var (eleman, ikon) in ikonlar)
        {
            eleman.ImageOptions.SvgImage = ikon;
            eleman.ImageOptions.SvgImageSize = new Size(24, 24);
        }
    }

    private void AnaForm_Load(object? sender, EventArgs e)
    {
        bsiTarih.Caption = DateTime.Now.ToString("dd MMMM yyyy, dddd");
        menu.SelectedElement = acePano;
        EkranAc<PanoForm>();
        Shown += (s, e) =>
        {
            ArkaPlandaHazirla();
            OnayBekleyenleriBildir();
        };
    }

    /// <summary>Yönetici girince, kayıt olup onay bekleyen hesap varsa bildirim gösterir.</summary>
    private void OnayBekleyenleriBildir()
    {
        try
        {
            int sayi = new KullaniciServis().OnayBekleyenSayisi();
            if (sayi > 0)
                Bildirim.Goster("Onay bekleyen hesap",
                    $"{sayi} yeni kayıt onayınızı bekliyor. Yönetim > Kullanıcılar ekranından onaylayabilirsiniz.",
                    BildirimTuru.Bilgi);
        }
        catch
        {
            // Bildirim gösterilemezse önemli değil
        }
    }

    /// <summary>
    /// Henüz açılmamış ekranları, ana ekran göründükten sonra kısa aralıklarla birer birer
    /// oluşturup gizler. Kullanıcı panoya bakarken hazırlık biter; ilk tıklamada bekleme olmaz.
    /// Hazırlanamayan ekran (ör. ayar eksikliği) ilk açıldığında hatasını gösterir.
    /// </summary>
    private void ArkaPlandaHazirla()
    {
        var bekleyenler = new Queue<Type>(TumEkranlar.Where(t =>
            !_ekranlar.ContainsKey(t) && (Yetki.Yonetici || !YoneticiEkranlari.Contains(t))));
        var zamanlayici = new System.Windows.Forms.Timer { Interval = 120 };
        zamanlayici.Tick += (s, e) =>
        {
            if (IsDisposed || bekleyenler.Count == 0)
            {
                zamanlayici.Stop();
                zamanlayici.Dispose();
                return;
            }
            var tip = bekleyenler.Dequeue();
            if (_ekranlar.ContainsKey(tip))
                return;   // kullanıcı bu arada kendisi açmış
            try
            {
                var ekran = EkranOlustur(tip);
                if (ekran != _aktifEkran)
                    ekran.Visible = false;
            }
            catch
            {
                // Ekran ilk açıldığında tekrar denenir ve hata o zaman gösterilir
            }
        };
        zamanlayici.Start();
    }

    private XtraForm EkranOlustur(Type tip)
    {
        var ekran = (XtraForm)Activator.CreateInstance(tip)!;
        ekran.TopLevel = false;
        ekran.FormBorderStyle = FormBorderStyle.None;
        ekran.Dock = DockStyle.Fill;
        icerik.Controls.Add(ekran);
        ekran.Show();
        _ekranlar[tip] = ekran;
        return ekran;
    }

    /// <summary>
    /// Ekranı sağdaki alanda gösterir. Ekran ilk kez açılıyorsa oluşturulur,
    /// daha önce açıldıysa aynı ekran tekrar öne getirilir.
    /// </summary>
    private T? EkranAc<T>() where T : XtraForm, new()
    {
        if (!_ekranlar.TryGetValue(typeof(T), out var ekran) || ekran.IsDisposed)
        {
            XtraForm? yeni = null;
            bool olustu = Mesaj.Calistir(() => yeni = EkranOlustur(typeof(T)));
            if (!olustu || yeni is null)
                return null;
            ekran = yeni;
        }

        // Geçiş anında ekran donmuş gibi bekletilir, sonra tek seferde yeni ekran çizilir:
        // ara kareler, titreme ve "yükleniyor" hissi olmaz.
        if (_aktifEkran != ekran)
        {
            CizimiDurdur(icerik);
            try
            {
                ekran.Visible = true;
                ekran.BringToFront();
                foreach (var diger in _ekranlar.Values.Where(f => f != ekran && !f.IsDisposed))
                    diger.Visible = false;
            }
            finally
            {
                CizimiBaslat(icerik);
            }
        }
        _aktifEkran = ekran;
        Text = $"{ekran.Text} - {UygulamaAdi}";
        return (T)ekran;
    }

    // ---------------------------------------------------------------- Akıcı çizim

    [System.Runtime.InteropServices.DllImport("user32.dll")]
    private static extern IntPtr SendMessage(IntPtr hWnd, int msg, IntPtr wParam, IntPtr lParam);

    [System.Runtime.InteropServices.DllImport("user32.dll")]
    private static extern bool RedrawWindow(IntPtr hWnd, IntPtr rect, IntPtr region, uint flags);

    private const int WM_SETREDRAW = 0x000B;

    private static void CizimiDurdur(Control kontrol)
    {
        if (kontrol.IsHandleCreated)
            SendMessage(kontrol.Handle, WM_SETREDRAW, IntPtr.Zero, IntPtr.Zero);
    }

    private static void CizimiBaslat(Control kontrol)
    {
        if (!kontrol.IsHandleCreated)
            return;
        SendMessage(kontrol.Handle, WM_SETREDRAW, (IntPtr)1, IntPtr.Zero);
        // RDW_ERASE | RDW_FRAME | RDW_INVALIDATE | RDW_ALLCHILDREN | RDW_UPDATENOW
        RedrawWindow(kontrol.Handle, IntPtr.Zero, IntPtr.Zero, 0x4 | 0x400 | 0x1 | 0x80 | 0x100);
    }

    /// <summary>İçerik alanında çift tamponlu çizim (titremeyi azaltır).</summary>
    private static void CiftTamponla(Control kontrol)
    {
        try
        {
            typeof(Control).GetProperty("DoubleBuffered",
                    System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic)
                ?.SetValue(kontrol, true);
        }
        catch
        {
            // Desteklenmezse normal çizim kullanılır
        }
    }

    private void acePano_Click(object? sender, EventArgs e) => EkranAc<PanoForm>();

    private void aceUrunler_Click(object? sender, EventArgs e) => EkranAc<UrunListeForm>()?.TumunuGoster();

    private void aceKritikStok_Click(object? sender, EventArgs e) => EkranAc<UrunListeForm>()?.SadeceKritikStokGoster();

    private void aceKategoriMarka_Click(object? sender, EventArgs e) => EkranAc<KategoriMarkaForm>();

    private void aceYeniSatis_Click(object? sender, EventArgs e) => EkranAc<SatisForm>();

    private void aceSatisGecmisi_Click(object? sender, EventArgs e) => EkranAc<SatisGecmisiForm>();

    private void aceMusteriler_Click(object? sender, EventArgs e) => EkranAc<MusteriListeForm>();

    private void aceSistemAnalizi_Click(object? sender, EventArgs e) => EkranAc<SistemAnalizForm>();

    private void acePcAsistani_Click(object? sender, EventArgs e) => EkranAc<PcAsistaniForm>();
}
