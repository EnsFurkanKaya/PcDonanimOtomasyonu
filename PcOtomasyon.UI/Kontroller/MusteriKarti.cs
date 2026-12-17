using DevExpress.Utils;
using DevExpress.XtraCharts;
using DevExpress.XtraEditors;
using PcOtomasyon.Business;

namespace PcOtomasyon.UI;

/// <summary>
/// Müşteri listesinin altındaki yatay müşteri kartı. Soldan sağa: avatar, ad, segment ve
/// iletişim bilgileri | 4 özet kart | kategorilere göre harcama grafiği.
/// </summary>
public class MusteriKarti : PanelControl
{
    private const string Gri = "150,150,150";
    private static readonly Color Altin = Color.FromArgb(212, 160, 23);

    private readonly OzetServis _ozetServis = new();
    private readonly BasHarfAvatar _avatar = new() { Dock = DockStyle.Left, Width = 90 };
    private readonly LabelControl _lblAd = Etiket(14f);
    private readonly LabelControl _lblIletisim = Etiket(10f);
    private readonly TableLayoutPanel _kartlar = new() { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 2 };
    private readonly OzetKart _kartHarcama = new() { Dock = DockStyle.Fill, Baslik = "Toplam Harcama", Renk = GridGorunum.Mor };
    private readonly OzetKart _kartAlisveris = new() { Dock = DockStyle.Fill, Baslik = "Alışveriş", Renk = GridGorunum.Mavi };
    private readonly OzetKart _kartOrtalama = new() { Dock = DockStyle.Fill, Baslik = "Ortalama Sepet", Renk = GridGorunum.Camgobegi };
    private readonly OzetKart _kartSon = new() { Dock = DockStyle.Fill, Baslik = "Son Alışveriş", Renk = GridGorunum.Turuncu };
    private readonly ChartControl _grafik = new() { Dock = DockStyle.Fill };
    private readonly TableLayoutPanel _duzen = new() { Dock = DockStyle.Fill, ColumnCount = 3, RowCount = 1 };

    public MusteriKarti()
    {
        BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
        Padding = new Padding(12, 8, 12, 8);

        // 2x2 renkli özet kartlar
        _kartlar.BackColor = Color.Transparent;
        _kartlar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
        _kartlar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
        _kartlar.RowStyles.Add(new RowStyle(SizeType.Percent, 50));
        _kartlar.RowStyles.Add(new RowStyle(SizeType.Percent, 50));
        foreach (var kart in new[] { _kartHarcama, _kartAlisveris, _kartOrtalama, _kartSon })
            kart.Margin = new Padding(4);
        _kartlar.Controls.Add(_kartHarcama, 0, 0);
        _kartlar.Controls.Add(_kartAlisveris, 1, 0);
        _kartlar.Controls.Add(_kartOrtalama, 0, 1);
        _kartlar.Controls.Add(_kartSon, 1, 1);

        _grafik.BorderOptions.Visibility = DefaultBoolean.False;

        // Sol sütun: avatar solda, ad ve iletişim bilgileri yanında
        var bilgi = new Panel { Dock = DockStyle.Fill, BackColor = Color.Transparent, Padding = new Padding(12, 0, 8, 0) };
        bilgi.Controls.Add(_lblIletisim);
        bilgi.Controls.Add(_lblAd);
        var solSutun = new Panel { Dock = DockStyle.Fill, BackColor = Color.Transparent };
        solSutun.Controls.Add(bilgi);
        solSutun.Controls.Add(_avatar);

        // Sütunlar: kişi bilgileri | özet kartlar | grafik
        _duzen.BackColor = Color.Transparent;
        _duzen.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 34));
        _duzen.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 36));
        _duzen.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 30));
        _duzen.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        _duzen.Controls.Add(solSutun, 0, 0);
        _duzen.Controls.Add(_kartlar, 1, 0);
        _duzen.Controls.Add(_grafik, 2, 0);
        Controls.Add(_duzen);

        Goster(null);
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

    /// <summary>Harcama ve alışveriş sayısına göre müşteri segmenti.</summary>
    public static (string Ad, Color Renk) Segment(MusteriOzeti m) => m switch
    {
        { SatisSayisi: 0 } => ("Yeni müşteri", GridGorunum.Gri),
        { ToplamHarcama: >= 500_000 } => ("★ VIP müşteri", Altin),
        { SatisSayisi: >= 10 } => ("Sadık müşteri", GridGorunum.Yesil),
        _ => ("Standart müşteri", GridGorunum.Mavi)
    };

    public void Goster(MusteriOzeti? m)
    {
        bool secili = m is not null;
        _avatar.Visible = secili;
        _kartlar.Visible = secili;
        _grafik.Visible = secili;

        if (m is null)
        {
            _lblAd.Text = $"<color={Gri}>Ayrıntılarını görmek için bir müşteri seçin.</color>";
            _lblIletisim.Text = string.Empty;
            return;
        }

        _avatar.AdSoyad = m.AdSoyad;
        var (segment, renk) = Segment(m);
        _lblAd.Text = $"<b>{m.AdSoyad}</b><br><size=-3><b><color={renk.R},{renk.G},{renk.B}>{segment}</color></b></size>";

        _lblIletisim.Text =
            $"<color={Gri}>Telefon:</color>  {m.Telefon}<br>" +
            $"<color={Gri}>E-posta:</color>  {(string.IsNullOrWhiteSpace(m.Eposta) ? "-" : m.Eposta)}<br>" +
            $"<color={Gri}>Adres:</color>  {(string.IsNullOrWhiteSpace(m.Adres) ? "-" : m.Adres)}<br>" +
            $"<color={Gri}>Müşteri olduğu tarih:</color>  {m.KayitTarihi:dd.MM.yyyy}";

        _kartHarcama.SayarakGoster(m.ToplamHarcama, d => d.ToString("c0"));
        _kartHarcama.AltBilgi = "tüm alışverişler";
        _kartAlisveris.SayarakGoster(m.SatisSayisi, d => d.ToString("n0"));
        _kartAlisveris.AltBilgi = "satış";
        if (m.SatisSayisi == 0)
            _kartOrtalama.Deger = "-";
        else
            _kartOrtalama.SayarakGoster(m.ToplamHarcama / m.SatisSayisi, d => d.ToString("c0"));
        _kartOrtalama.AltBilgi = "alışveriş başına";
        _kartSon.Deger = m.SonAlisveris?.ToString("dd.MM.yyyy") ?? "-";
        _kartSon.AltBilgi = m.SonAlisveris is { } son ? $"{(DateTime.Today - son.Date).Days} gün önce" : "henüz yok";

        Mesaj.Calistir(() => GrafikCiz(_ozetServis.MusteriKategoriHarcamalari(m.Id)));
    }

    private void GrafikCiz(List<KategoriHarcamasi> veri)
    {
        _grafik.Series.Clear();
        _grafik.Titles.Clear();
        if (veri.Count == 0)
        {
            _grafik.Visible = false;
            return;
        }

        var seri = new Series("Harcama", ViewType.Doughnut)
        {
            DataSource = veri,
            ArgumentDataMember = nameof(KategoriHarcamasi.Kategori),
            LabelsVisibility = DefaultBoolean.True
        };
        seri.ValueDataMembers.AddRange(nameof(KategoriHarcamasi.Tutar));
        seri.Label.TextPattern = "{VP:p0}";
        seri.Label.ResolveOverlappingMode = ResolveOverlappingMode.Default;
        if (seri.Label is PieSeriesLabel etiket)
            etiket.Position = PieSeriesLabelPosition.TwoColumns;
        seri.TopNOptions.Enabled = true;
        seri.TopNOptions.Mode = TopNMode.Count;
        seri.TopNOptions.Count = 5;
        seri.TopNOptions.ShowOthers = true;
        seri.TopNOptions.OthersArgument = "Diğer";
        seri.LegendTextPattern = "{A}";

        _grafik.Series.Add(seri);
        _grafik.Legend.Visibility = DefaultBoolean.True;
        _grafik.Titles.Add(new ChartTitle { Text = "Kategorilere Göre Harcama" });
        _grafik.Visible = true;
    }
}
