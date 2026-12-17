using DevExpress.Utils;
using DevExpress.XtraCharts;
using DevExpress.XtraEditors;
using PcOtomasyon.Business;
using PcOtomasyon.Entities;

namespace PcOtomasyon.UI;

/// <summary>
/// Ürün listesinin altındaki yatay ürün kartı. Soldan sağa: ürün bilgileri (ad, fiyat, stok),
/// performans halkası, satış istatistikleri ve son 6 ayın satış grafiği.
/// PanelControl'den türediği için seçili temanın arka planını kullanır.
/// </summary>
public class UrunDetayPaneli : PanelControl
{
    private const string Gri = "150,150,150";

    private readonly OzetServis _ozetServis = new();
    private readonly LabelControl _lblBaslik = Etiket(14f);
    private readonly LabelControl _lblBilgi = Etiket(11f);
    private readonly PuanHalkasi _halka = new() { Dock = DockStyle.Fill, Baslik = "Performans" };
    private readonly LabelControl _lblIstatistik = Etiket(11f);
    private readonly ChartControl _grafik = new() { Dock = DockStyle.Fill };
    private readonly TableLayoutPanel _duzen = new() { Dock = DockStyle.Fill, ColumnCount = 4, RowCount = 1 };

    public UrunDetayPaneli()
    {
        BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
        Padding = new Padding(12, 8, 12, 8);

        _grafik.BorderOptions.Visibility = DefaultBoolean.False;
        _grafik.Legend.Visibility = DefaultBoolean.False;

        // Sütunlar: bilgiler | halka | istatistik | grafik
        _duzen.BackColor = Color.Transparent;
        _duzen.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 32));
        _duzen.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 220));
        _duzen.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25));
        _duzen.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 43));
        _duzen.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

        _duzen.Controls.Add(Sutun(_lblBaslik, _lblBilgi), 0, 0);
        _duzen.Controls.Add(_halka, 1, 0);
        _duzen.Controls.Add(Sutun(_lblIstatistik), 2, 0);
        _duzen.Controls.Add(_grafik, 3, 0);
        Controls.Add(_duzen);

        Goster(null);
    }

    /// <summary>Verilen etiketleri yukarıdan aşağıya dizen saydam bir sütun.</summary>
    private static Panel Sutun(params Control[] icerik)
    {
        var sutun = new Panel { Dock = DockStyle.Fill, BackColor = Color.Transparent, Padding = new Padding(4, 0, 12, 0) };
        // Dock=Top kontroller ters sırada eklenir (son eklenen en üstte durur)
        foreach (var kontrol in Enumerable.Reverse(icerik))
            sutun.Controls.Add(kontrol);
        return sutun;
    }

    private static LabelControl Etiket(float punto)
    {
        var etiket = new LabelControl
        {
            AllowHtmlString = true,
            AutoSizeMode = LabelAutoSizeMode.Vertical,
            Dock = DockStyle.Top,
            Padding = new Padding(0, 4, 0, 6)
        };
        etiket.Appearance.Font = new Font("Segoe UI", punto);
        etiket.Appearance.Options.UseFont = true;
        return etiket;
    }

    /// <summary>Seçili ürünü gösterir; null verilirse boş durum mesajı çıkar.</summary>
    public void Goster(Urun? urun)
    {
        if (urun is null)
        {
            _lblBaslik.Text = $"<color={Gri}>Ayrıntılarını görmek için listeden bir ürün seçin.</color>";
            _lblBilgi.Text = string.Empty;
            _lblIstatistik.Text = string.Empty;
            _halka.Visible = false;
            _grafik.Visible = false;
            return;
        }

        _lblBaslik.Text = $"<b>{urun.Ad}</b><br><size=-3><color={Gri}>{urun.Marka?.Ad}  •  {urun.Kategori?.Ad}</color></size>";

        // Performans halkası sadece puanı olan ürünlerde (işlemci, ekran kartı, RAM)
        bool puanli = urun is not GenelUrun;
        _halka.Visible = puanli;
        if (puanli)
        {
            _halka.AltYazi = urun.UrunTipiAdi;
            _halka.Deger = urun.PerformansPuani;
        }

        var stokRengi = GridGorunum.StokRengi(urun);
        string stokYazisi = urun.KritikStoktaMi
            ? $"Kritik stok: {urun.StokMiktari} adet"
            : $"Stokta {urun.StokMiktari} adet";
        _lblBilgi.Text =
            $"<size=+6><b>{urun.Fiyat:c2}</b></size><br>" +
            $"<color={stokRengi.R},{stokRengi.G},{stokRengi.B}><b>● {stokYazisi}</b></color><br>" +
            $"{urun.TeknikOzet()}<br>" +
            $"<color={Gri}>Stok değeri: {urun.Fiyat * urun.StokMiktari:c0}</color>";

        Mesaj.Calistir(() =>
        {
            var ist = _ozetServis.UrunIstatistigi(urun.Id);
            _lblIstatistik.Text = ist.SatilanAdet == 0
                ? $"<b>Satış bilgisi</b><br><color={Gri}>Bu ürün henüz satılmadı.</color>"
                : $"<b>Satış bilgisi</b><br>" +
                  $"Satılan: <b>{ist.SatilanAdet} adet</b><br>" +
                  $"Satış sayısı: <b>{ist.SatisSayisi}</b><br>" +
                  $"Ciro: <b>{ist.Ciro:c0}</b><br>" +
                  $"Alan müşteri: <b>{ist.MusteriSayisi}</b><br>" +
                  $"Son satış: <b>{ist.SonSatis:dd.MM.yyyy}</b>";
            GrafikCiz(ist);
        });
    }

    private void GrafikCiz(UrunIstatistigi ist)
    {
        var seri = new Series("Adet", ViewType.Bar)
        {
            DataSource = ist.Aylik,
            ArgumentDataMember = nameof(AylikSatisOzeti.AyAdi),
            LabelsVisibility = DefaultBoolean.True
        };
        seri.ValueDataMembers.AddRange(nameof(AylikSatisOzeti.SatisSayisi));
        seri.Label.TextPattern = "{V}";
        GrafikYardimci.RenkGecisi(seri, GridGorunum.Mavi);

        _grafik.Series.Clear();
        _grafik.Series.Add(seri);
        _grafik.Titles.Clear();
        _grafik.Titles.Add(new ChartTitle { Text = "Son 6 Ayda Satılan Adet" });
        _grafik.Visible = true;
    }
}
