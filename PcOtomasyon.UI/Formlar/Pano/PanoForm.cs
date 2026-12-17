using DevExpress.Utils;
using DevExpress.XtraCharts;
using DevExpress.XtraEditors;
using PcOtomasyon.Business;

namespace PcOtomasyon.UI;

/// <summary>
/// Gösterge paneli: özet kartlar, aylık ciro, kategori dağılımı,
/// en çok satanlar ve kritik stok listesi. Satış yapılınca kendini yeniler.
/// </summary>
public partial class PanoForm : XtraForm
{
    private static readonly Color Mavi = Color.FromArgb(30, 136, 229);
    private static readonly Color Yesil = Color.FromArgb(67, 160, 71);
    private static readonly Color Mor = Color.FromArgb(142, 36, 170);
    private static readonly Color Kirmizi = Color.FromArgb(229, 57, 53);

    private readonly RaporServis _rapor = new();
    private readonly UrunServis _urunServis = new();

    public PanoForm()
    {
        InitializeComponent();

        kartBugun.Baslik = "Bugünkü Ciro";
        kartBugun.Renk = Mavi;
        kartAy.Baslik = "Bu Ayki Ciro";
        kartAy.Renk = Yesil;
        kartStok.Baslik = "Stok Değeri";
        kartStok.Renk = Mor;
        kartKritik.Baslik = "Kritik Stok";
        kartKritik.Renk = Kirmizi;

        GridYardimci.Ayarla(viewKritik);
        viewKritik.OptionsView.ShowGroupPanel = false;
        viewKritik.OptionsView.ShowAutoFilterRow = false;
        viewKritik.OptionsFind.AlwaysVisible = false;
        GridGorunum.StokRozeti(viewKritik, colKStok);
        GridGorunum.BosMesaj(viewKritik, "Kritik stokta ürün yok, tüm stoklar yeterli");

        Olaylar.Abone(this, Yukle);
    }

    private void PanoForm_Load(object? sender, EventArgs e) => Yukle();

    private void btnYenile_Click(object? sender, EventArgs e) => Yukle();

    private void Yukle()
    {
        Mesaj.Calistir(() =>
        {
            KartlariDoldur();
            AylikCiroCiz();
            KategoriCiz();
            EnCokSatanlariCiz();
            gridKritik.DataSource = _urunServis.KritikStoktakiler();
        });
    }

    private void KartlariDoldur()
    {
        var ozet = _rapor.PanoOzetiGetir();

        kartBugun.SayarakGoster(ozet.BugunkuCiro, d => d.ToString("c0"));
        kartBugun.AltBilgi = $"{ozet.BugunkuSatisSayisi} satış yapıldı";

        kartAy.SayarakGoster(ozet.BuAykiCiro, d => d.ToString("c0"));
        kartAy.AltBilgi = DateTime.Today.ToString("MMMM yyyy") + " toplamı";

        kartStok.SayarakGoster(ozet.ToplamStokDegeri, d => d.ToString("c0"));
        kartStok.AltBilgi = $"{ozet.UrunCesidi} çeşit, {ozet.ToplamStokAdedi} adet ürün";

        kartKritik.SayarakGoster(ozet.KritikStokSayisi, d => d.ToString("n0"));
        kartKritik.AltBilgi = ozet.KritikStokSayisi > 0 ? "ürünün stoğu azaldı" : "Tüm stoklar yeterli";

        lblAltBaslik.Text = $"{ozet.MusteriSayisi} kayıtlı müşteri  •  Son güncelleme: {DateTime.Now:HH:mm}";
    }

    private void AylikCiroCiz()
    {
        var seri = new Series("Ciro", ViewType.Bar)
        {
            DataSource = _rapor.AylikSatislar(6),
            ArgumentDataMember = nameof(AylikSatisOzeti.AyAdi),
            LabelsVisibility = DefaultBoolean.True
        };
        seri.ValueDataMembers.AddRange(nameof(AylikSatisOzeti.Ciro));
        seri.Label.TextPattern = "{V:c0}";
        GrafikYardimci.RenkGecisi(seri, Mavi);

        GrafikHazirla(chartAylik, seri);
        if (chartAylik.Diagram is XYDiagram diyagram)
            diyagram.AxisY.Label.TextPattern = "{V:c0}";
    }

    private void KategoriCiz()
    {
        var seri = new Series("Kategori", ViewType.Doughnut)
        {
            DataSource = _rapor.KategoriBazliSatislar(),
            ArgumentDataMember = nameof(KategoriSatisOzeti.Kategori),
            LabelsVisibility = DefaultBoolean.True
        };
        seri.ValueDataMembers.AddRange(nameof(KategoriSatisOzeti.Tutar));
        seri.Label.TextPattern = "{VP:p0}";
        seri.LegendTextPattern = "{A}";

        GrafikHazirla(chartKategori, seri);
        chartKategori.Legend.Visibility = DefaultBoolean.True;
    }

    private void EnCokSatanlariCiz()
    {
        // Yatay çubukta en çok satan en üstte görünsün diye ters sıralanır
        var veri = _rapor.EnCokSatanlar(5);
        veri.Reverse();

        var seri = new Series("Adet", ViewType.Bar)
        {
            DataSource = veri,
            ArgumentDataMember = nameof(UrunSatisOzeti.UrunAdi),
            LabelsVisibility = DefaultBoolean.True
        };
        seri.ValueDataMembers.AddRange(nameof(UrunSatisOzeti.ToplamAdet));
        seri.Label.TextPattern = "{V} adet";
        GrafikYardimci.RenkGecisi(seri, Yesil, yatay: true);

        GrafikHazirla(chartEnCok, seri);
        if (chartEnCok.Diagram is XYDiagram diyagram)
            diyagram.Rotated = true;
    }

    private static void GrafikHazirla(ChartControl grafik, Series seri)
    {
        grafik.Series.Clear();
        grafik.Series.Add(seri);
        grafik.Legend.Visibility = DefaultBoolean.False;
        grafik.BorderOptions.Visibility = DefaultBoolean.False;
    }
}
