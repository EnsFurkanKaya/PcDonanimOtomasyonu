using DevExpress.XtraBars.FluentDesignSystem;
using DevExpress.XtraBars.Navigation;
using DevExpress.XtraEditors;

namespace PcOtomasyon.UI;

/// <summary>
/// Uygulamanın ana penceresi (Fluent tasarım). Solda ikonlu menü, sağda seçilen ekran,
/// üst başlık çubuğunda tarih ve tema seçiciler bulunur.
/// Ekranlar ilk açılışta oluşturulur, sonra tekrar kullanılır (açık kalırlar).
/// </summary>
public partial class AnaForm : FluentDesignForm
{
    private const string UygulamaAdi = "PC Donanım Satış ve Performans Otomasyonu";

    private readonly Dictionary<Type, XtraForm> _ekranlar = new();

    public AnaForm()
    {
        InitializeComponent();
        IkonlariAta();
        FormClosing += (s, e) => TemaAyarlari.Kaydet();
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
    }

    /// <summary>
    /// Ekranı sağdaki alanda gösterir. Ekran ilk kez açılıyorsa oluşturulur,
    /// daha önce açıldıysa aynı ekran tekrar öne getirilir.
    /// </summary>
    private T? EkranAc<T>() where T : XtraForm, new()
    {
        if (!_ekranlar.TryGetValue(typeof(T), out var ekran) || ekran.IsDisposed)
        {
            T? yeni = null;
            bool olustu = Mesaj.Calistir(() =>
            {
                yeni = new T
                {
                    TopLevel = false,
                    FormBorderStyle = FormBorderStyle.None,
                    Dock = DockStyle.Fill
                };
                icerik.Controls.Add(yeni);
                yeni.Show();
            });
            if (!olustu || yeni is null)
                return null;
            ekran = yeni;
            _ekranlar[typeof(T)] = ekran;
        }

        foreach (var diger in _ekranlar.Values.Where(f => f != ekran && !f.IsDisposed))
            diger.Visible = false;

        ekran.Visible = true;
        ekran.BringToFront();
        Text = $"{ekran.Text} - {UygulamaAdi}";
        return (T)ekran;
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
