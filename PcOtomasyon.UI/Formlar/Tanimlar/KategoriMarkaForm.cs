using DevExpress.Utils;
using DevExpress.XtraCharts;
using DevExpress.XtraEditors;
using DevExpress.XtraGrid.Views.Grid;
using PcOtomasyon.Business;
using PcOtomasyon.Entities;

namespace PcOtomasyon.UI;

/// <summary>
/// Kategori ve markaların tanımlandığı ekran. Her satırda o kategori/markadaki
/// ürün çeşidi, toplam stok ve stok değeri gösterilir; altta kategori bazlı stok değeri grafiği var.
/// </summary>
public partial class KategoriMarkaForm : XtraForm
{
    private readonly KategoriServis _kategoriServis = new();
    private readonly MarkaServis _markaServis = new();
    private readonly OzetServis _ozetServis = new();

    public KategoriMarkaForm()
    {
        InitializeComponent();
        foreach (var view in new[] { viewKategori, viewMarka })
        {
            GridYardimci.Ayarla(view);
            view.OptionsView.ShowGroupPanel = false;
            view.OptionsView.ShowAutoFilterRow = false;
        }

        // İki liste ekranı eşit paylaşsın
        Resize += (s, e) => grpKategori.Width = ClientSize.Width / 2;

        Olaylar.Abone(this, Yukle);
    }

    private void KategoriMarkaForm_Load(object? sender, EventArgs e)
    {
        grpKategori.Width = ClientSize.Width / 2;
        Yukle();
    }

    private void Yukle()
    {
        Mesaj.Calistir(() =>
        {
            var kategoriler = _ozetServis.KategoriOzetleri();
            gridKategori.DataSource = kategoriler;
            gridMarka.DataSource = _ozetServis.MarkaOzetleri();
            GrafikCiz(kategoriler);
        });
    }

    /// <summary>Kategorilere göre stok değeri (yatay çubuk grafik, en büyük en üstte).</summary>
    private void GrafikCiz(List<TanimOzeti> kategoriler)
    {
        var veri = kategoriler.Where(k => k.StokDegeri > 0).OrderBy(k => k.StokDegeri).ToList();
        var seri = new Series("Stok Değeri", ViewType.Bar)
        {
            DataSource = veri,
            ArgumentDataMember = nameof(TanimOzeti.Ad),
            LabelsVisibility = DefaultBoolean.True
        };
        seri.ValueDataMembers.AddRange(nameof(TanimOzeti.StokDegeri));
        seri.Label.TextPattern = "{V:c0}";
        GrafikYardimci.RenkGecisi(seri, GridGorunum.Mor, yatay: true);

        chartKategori.Series.Clear();
        chartKategori.Series.Add(seri);
        chartKategori.Legend.Visibility = DefaultBoolean.False;
        chartKategori.BorderOptions.Visibility = DefaultBoolean.False;
        chartKategori.Titles.Clear();
        chartKategori.Titles.Add(new ChartTitle { Text = "Kategorilere Göre Stok Değeri" });
        if (chartKategori.Diagram is XYDiagram diyagram)
        {
            diyagram.Rotated = true;
            diyagram.AxisY.Label.TextPattern = "{V:c0}";
        }
    }

    /// <summary>Kullanıcıdan ad ister. Vazgeçerse null döner.</summary>
    private static string? AdSor(string baslik, string mesaj, string varsayilan = "")
    {
        string? ad = XtraInputBox.Show(mesaj, baslik, varsayilan);
        return string.IsNullOrWhiteSpace(ad) ? null : ad.Trim();
    }

    private static TanimOzeti? Secili(GridView view) => view.GetFocusedRow() as TanimOzeti;

    // ---------- Kategoriler ----------

    private void btnKategoriEkle_Click(object? sender, EventArgs e)
    {
        string? ad = AdSor("Yeni Kategori", "Kategori adı:");
        if (ad is not null && Mesaj.Calistir(() => _kategoriServis.Ekle(new Kategori { Ad = ad })))
        {
            Olaylar.VeriDegistiBildir();
            Bildirim.Goster("Kategori eklendi", ad);
        }
    }

    private void btnKategoriDuzenle_Click(object? sender, EventArgs e)
    {
        var secili = Secili(viewKategori);
        if (secili is null)
        {
            Mesaj.Uyari("Lütfen bir kategori seçin.");
            return;
        }

        string? ad = AdSor("Kategori Düzenle", "Yeni kategori adı:", secili.Ad);
        if (ad is null || ad == secili.Ad)
            return;

        bool tamam = Mesaj.Calistir(() =>
        {
            var kategori = _kategoriServis.GetirId(secili.Id)
                           ?? throw new IsKuraliException("Kategori bulunamadı.");
            kategori.Ad = ad;
            _kategoriServis.Guncelle(kategori);
        });
        if (tamam)
            Olaylar.VeriDegistiBildir();
    }

    private void btnKategoriSil_Click(object? sender, EventArgs e)
    {
        var secili = Secili(viewKategori);
        if (secili is null)
        {
            Mesaj.Uyari("Lütfen bir kategori seçin.");
            return;
        }
        if (Mesaj.Onay($"'{secili.Ad}' kategorisini silmek istediğinize emin misiniz?")
            && Mesaj.Calistir(() => _kategoriServis.Sil(secili.Id)))
        {
            Olaylar.VeriDegistiBildir();
            Bildirim.Goster("Kategori silindi", secili.Ad);
        }
    }

    // ---------- Markalar ----------

    private void btnMarkaEkle_Click(object? sender, EventArgs e)
    {
        string? ad = AdSor("Yeni Marka", "Marka adı:");
        if (ad is not null && Mesaj.Calistir(() => _markaServis.Ekle(new Marka { Ad = ad })))
        {
            Olaylar.VeriDegistiBildir();
            Bildirim.Goster("Marka eklendi", ad);
        }
    }

    private void btnMarkaDuzenle_Click(object? sender, EventArgs e)
    {
        var secili = Secili(viewMarka);
        if (secili is null)
        {
            Mesaj.Uyari("Lütfen bir marka seçin.");
            return;
        }

        string? ad = AdSor("Marka Düzenle", "Yeni marka adı:", secili.Ad);
        if (ad is null || ad == secili.Ad)
            return;

        bool tamam = Mesaj.Calistir(() =>
        {
            var marka = _markaServis.GetirId(secili.Id)
                        ?? throw new IsKuraliException("Marka bulunamadı.");
            marka.Ad = ad;
            _markaServis.Guncelle(marka);
        });
        if (tamam)
            Olaylar.VeriDegistiBildir();
    }

    private void btnMarkaSil_Click(object? sender, EventArgs e)
    {
        var secili = Secili(viewMarka);
        if (secili is null)
        {
            Mesaj.Uyari("Lütfen bir marka seçin.");
            return;
        }
        if (Mesaj.Onay($"'{secili.Ad}' markasını silmek istediğinize emin misiniz?")
            && Mesaj.Calistir(() => _markaServis.Sil(secili.Id)))
        {
            Olaylar.VeriDegistiBildir();
            Bildirim.Goster("Marka silindi", secili.Ad);
        }
    }
}
