using DevExpress.Data;
using DevExpress.Utils;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Columns;
using DevExpress.XtraGrid.Views.Grid;
using PcOtomasyon.Business;
using PcOtomasyon.Entities;

namespace PcOtomasyon.UI;

/// <summary>
/// Toplu fiyat güncelleme (sadece yönetici). Kategori ve/veya marka seçilir, yüzde girilir;
/// eski ve yeni fiyatlar canlı önizlemede görünür, "Uygula" ile tek seferde kaydedilir.
/// Ekran kodla kurulur.
/// </summary>
public class TopluFiyatForm : XtraForm
{
    /// <summary>Önizleme tablosundaki bir satır.</summary>
    private sealed class FiyatSatiri
    {
        public required string Urun { get; init; }
        public required string Kategori { get; init; }
        public required string Marka { get; init; }
        public int Stok { get; init; }
        public decimal EskiFiyat { get; init; }
        public decimal YeniFiyat { get; init; }
        public decimal Fark => YeniFiyat - EskiFiyat;
    }

    private sealed record Secenek(int? Id, string Ad)
    {
        public override string ToString() => Ad;
    }

    private readonly UrunServis _servis = new();
    private readonly List<Urun> _urunler;

    private readonly ComboBoxEdit _cmbKategori = new() { Width = 200 };
    private readonly ComboBoxEdit _cmbMarka = new() { Width = 180 };
    private readonly SpinEdit _spnYuzde = new() { Width = 110 };
    private readonly CheckEdit _chkYuvarla = new() { Text = "En yakın 10 TL'ye yuvarla", Checked = true, Width = 210 };
    private readonly LabelControl _lblOzet = new()
    {
        AllowHtmlString = true, AutoSizeMode = LabelAutoSizeMode.Vertical, Dock = DockStyle.Top,
        Padding = new Padding(12, 10, 12, 10)
    };
    private readonly GridControl _grid = new() { Dock = DockStyle.Fill };
    private readonly GridView _view = new();
    private readonly SimpleButton _btnUygula = new() { Text = "Fiyatları Güncelle", Dock = DockStyle.Right, Width = 200 };
    private readonly SimpleButton _btnVazgec = new() { Text = "Vazgeç", Dock = DockStyle.Right, Width = 120, DialogResult = DialogResult.Cancel };

    public int GuncellenenSayi { get; private set; }
    public decimal Yuzde => _spnYuzde.Value;

    public TopluFiyatForm(List<Urun> urunler)
    {
        _urunler = urunler;
        Text = "Toplu Fiyat Güncelleme";
        Size = new Size(S(1120), S(720));
        MinimumSize = new Size(S(900), S(560));
        StartPosition = FormStartPosition.CenterParent;
        ShowInTaskbar = false;
        MinimizeBox = false;
        CancelButton = _btnVazgec;

        Kur();
        Onizle();
    }

    // ---------------------------------------------------------------- Arayüz

    private int S(int deger) => LogicalToDeviceUnits(deger);

    private void Kur()
    {
        // Üst satır: filtreler ve oran
        var ust = new PanelControl { Dock = DockStyle.Top, Height = S(66) };
        _cmbKategori.Width = S(200);
        _cmbMarka.Width = S(180);
        _spnYuzde.Width = S(100);
        _cmbKategori.Properties.TextEditStyle = TextEditStyles.DisableTextEditor;
        _cmbMarka.Properties.TextEditStyle = TextEditStyles.DisableTextEditor;
        _cmbKategori.Properties.Items.Add(new Secenek(null, "Tüm kategoriler"));
        foreach (var k in _urunler.Where(u => u.Kategori is not null).Select(u => u.Kategori!).DistinctBy(k => k.Id).OrderBy(k => k.Ad))
            _cmbKategori.Properties.Items.Add(new Secenek(k.Id, k.Ad));
        _cmbKategori.SelectedIndex = 0;
        MarkalariDoldur();

        _spnYuzde.Properties.MinValue = UrunServis.EnDusukOran;
        _spnYuzde.Properties.MaxValue = UrunServis.EnYuksekOran;
        _spnYuzde.Properties.Increment = 1;
        _spnYuzde.Properties.IsFloatValue = true;
        _spnYuzde.Value = 10;

        int x = S(12);
        void Ekle(Control kontrol, int y = 20)
        {
            if (kontrol is LabelControl etiket)
            {
                etiket.AutoSizeMode = LabelAutoSizeMode.None;
                etiket.Width = TextRenderer.MeasureText(etiket.Text, AppearanceObject.DefaultFont).Width + 4;
                y += 3;
            }
            kontrol.Location = new Point(x, S(y));
            ust.Controls.Add(kontrol);
            x += kontrol.Width + S(8);
        }
        Ekle(new LabelControl { Text = "Kategori:" });
        Ekle(_cmbKategori);
        x += S(8);
        Ekle(new LabelControl { Text = "Marka:" });
        Ekle(_cmbMarka);
        x += S(8);
        Ekle(new LabelControl { Text = "Değişim (%):" });
        Ekle(_spnYuzde);

        // Hızlı oran düğmeleri
        foreach (var oran in new[] { -10, -5, 5, 10, 20 })
        {
            var dugme = new SimpleButton { Text = oran > 0 ? $"+%{oran}" : $"-%{-oran}", Width = S(58), Height = S(30) };
            dugme.Click += (s, e) => _spnYuzde.Value = oran;
            Ekle(dugme, 17);
        }
        x += S(8);
        _chkYuvarla.Width = TextRenderer.MeasureText(_chkYuvarla.Text, AppearanceObject.DefaultFont).Width + S(30);
        Ekle(_chkYuvarla);

        _cmbKategori.SelectedIndexChanged += (s, e) => { MarkalariDoldur(); Onizle(); };
        _cmbMarka.SelectedIndexChanged += (s, e) => Onizle();
        _spnYuzde.EditValueChanged += (s, e) => Onizle();
        _chkYuvarla.CheckedChanged += (s, e) => Onizle();

        _lblOzet.Appearance.Font = new Font(AppearanceObject.DefaultFont.FontFamily, 11.5f);
        _lblOzet.Appearance.Options.UseFont = true;

        TabloyuKur();

        // Alt: düğmeler
        var alt = new PanelControl { Dock = DockStyle.Bottom, Height = S(58), Padding = new Padding(S(12), S(10), S(12), S(10)) };
        _btnUygula.Width = S(200);
        _btnVazgec.Width = S(120);
        _btnUygula.Appearance.Font = new Font(AppearanceObject.DefaultFont, FontStyle.Bold);
        _btnUygula.Appearance.Options.UseFont = true;
        _btnUygula.ImageOptions.ImageUri.Uri = "Apply";
        _btnUygula.Click += (s, e) => Uygula();
        var aciklama = new LabelControl
        {
            Text = "Fiyatlar önce burada önizlenir, \"Fiyatları Güncelle\" deyince kaydedilir. Geçmiş satışların fiyatı değişmez.",
            Dock = DockStyle.Fill,
            AutoSizeMode = LabelAutoSizeMode.None
        };
        aciklama.Appearance.ForeColor = Color.FromArgb(140, 140, 140);
        aciklama.Appearance.TextOptions.VAlignment = VertAlignment.Center;
        aciklama.Appearance.Options.UseForeColor = true;
        aciklama.Appearance.Options.UseTextOptions = true;
        alt.Controls.Add(aciklama);
        alt.Controls.Add(_btnVazgec);
        alt.Controls.Add(new Panel { Dock = DockStyle.Right, Width = S(8), BackColor = Color.Transparent });
        alt.Controls.Add(_btnUygula);

        Controls.Add(_grid);
        Controls.Add(_lblOzet);
        Controls.Add(ust);
        Controls.Add(alt);
    }

    private void MarkalariDoldur()
    {
        int? kategoriId = (_cmbKategori.SelectedItem as Secenek)?.Id;
        int? seciliMarka = (_cmbMarka.SelectedItem as Secenek)?.Id;

        _cmbMarka.Properties.Items.BeginUpdate();
        _cmbMarka.Properties.Items.Clear();
        _cmbMarka.Properties.Items.Add(new Secenek(null, "Tüm markalar"));
        foreach (var m in _urunler.Where(u => u.Marka is not null && (kategoriId is null || u.KategoriId == kategoriId))
                                  .Select(u => u.Marka!).DistinctBy(m => m.Id).OrderBy(m => m.Ad))
            _cmbMarka.Properties.Items.Add(new Secenek(m.Id, m.Ad));
        _cmbMarka.Properties.Items.EndUpdate();

        int sira = _cmbMarka.Properties.Items.Cast<Secenek>().ToList().FindIndex(m => m.Id == seciliMarka && m.Id is not null);
        _cmbMarka.SelectedIndex = Math.Max(0, sira);
    }

    private void TabloyuKur()
    {
        _grid.MainView = _view;
        _grid.ViewCollection.Add(_view);
        GridYardimci.Ayarla(_view);
        _view.OptionsView.ShowGroupPanel = false;
        _view.OptionsView.ShowAutoFilterRow = false;
        _view.OptionsView.ShowFooter = true;

        GridColumn Sutun(string alan, string baslik, int genislik, bool para = false)
        {
            var sutun = _view.Columns.AddVisible(alan, baslik);
            sutun.Width = genislik;
            if (para)
            {
                sutun.DisplayFormat.FormatType = FormatType.Numeric;
                sutun.DisplayFormat.FormatString = "c0";
            }
            return sutun;
        }

        var colUrun = Sutun(nameof(FiyatSatiri.Urun), "Ürün", 300);
        Sutun(nameof(FiyatSatiri.Kategori), "Kategori", 130);
        Sutun(nameof(FiyatSatiri.Marka), "Marka", 120);
        Sutun(nameof(FiyatSatiri.Stok), "Stok", 70);
        var colEski = Sutun(nameof(FiyatSatiri.EskiFiyat), "Eski Fiyat", 120, para: true);
        var colYeni = Sutun(nameof(FiyatSatiri.YeniFiyat), "Yeni Fiyat", 120, para: true);
        var colFark = Sutun(nameof(FiyatSatiri.Fark), "Fark", 120, para: true);

        colUrun.Summary.Add(SummaryItemType.Count, nameof(FiyatSatiri.Urun), "{0} ürün");
        colEski.Summary.Add(SummaryItemType.Average, nameof(FiyatSatiri.EskiFiyat), "Ort. {0:c0}");
        colYeni.Summary.Add(SummaryItemType.Average, nameof(FiyatSatiri.YeniFiyat), "Ort. {0:c0}");

        colYeni.AppearanceCell.Font = new Font(AppearanceObject.DefaultFont, FontStyle.Bold);
        colYeni.AppearanceCell.Options.UseFont = true;

        // Fark sütunu: zam yeşil değil turuncu (müşteri için pahalanma), indirim yeşil rozet
        GridGorunum.Rozet(_view, colFark, satir => satir is FiyatSatiri f
            ? (f.Fark >= 0 ? $"+{f.Fark:c0}" : f.Fark.ToString("c0"), f.Fark >= 0 ? GridGorunum.Turuncu : GridGorunum.Yesil)
            : null);
        GridGorunum.BosMesaj(_view, "Seçilen kategori ve markada ürün yok");
    }

    // ---------------------------------------------------------------- Önizleme ve uygulama

    private List<Urun> Filtrelenmis()
    {
        int? kategoriId = (_cmbKategori.SelectedItem as Secenek)?.Id;
        int? markaId = (_cmbMarka.SelectedItem as Secenek)?.Id;
        return _urunler.Where(u => (kategoriId is null || u.KategoriId == kategoriId) &&
                                   (markaId is null || u.MarkaId == markaId)).ToList();
    }

    private void Onizle()
    {
        decimal yuzde = _spnYuzde.Value;
        bool yuvarla = _chkYuvarla.Checked;
        var satirlar = Filtrelenmis()
            .Select(u => new FiyatSatiri
            {
                Urun = u.ToString(),
                Kategori = u.Kategori?.Ad ?? "-",
                Marka = u.Marka?.Ad ?? "-",
                Stok = u.StokMiktari,
                EskiFiyat = u.Fiyat,
                YeniFiyat = UrunServis.YeniFiyatHesapla(u.Fiyat, yuzde, yuvarla)
            })
            .OrderBy(f => f.Kategori).ThenBy(f => f.Urun)
            .ToList();
        _grid.DataSource = satirlar;

        decimal eskiStok = satirlar.Sum(f => f.EskiFiyat * f.Stok);
        decimal yeniStok = satirlar.Sum(f => f.YeniFiyat * f.Stok);
        string renk = yuzde >= 0 ? "245,124,0" : "46,160,67";
        string islem = yuzde >= 0 ? "zam" : "indirim";
        _lblOzet.Text = satirlar.Count == 0
            ? "<color=150,150,150>Seçilen kategori ve markada ürün yok.</color>"
            : yuzde == 0
                ? "<color=150,150,150>Değişim oranını girin (ör. 10 = %10 zam, -5 = %5 indirim).</color>"
                : $"<b>{satirlar.Count} ürüne</b> <b><color={renk}>%{Math.Abs(yuzde):0.#} {islem}</color></b> uygulanacak.   " +
                  $"Stok değeri: {eskiStok:c0}  →  <b>{yeniStok:c0}</b>  " +
                  $"<color={renk}>({(yeniStok - eskiStok >= 0 ? "+" : "")}{yeniStok - eskiStok:c0})</color>";
        _btnUygula.Enabled = satirlar.Count > 0 && yuzde != 0;
    }

    private void Uygula()
    {
        decimal yuzde = _spnYuzde.Value;
        var secilenler = Filtrelenmis();
        string kapsam = $"{_cmbKategori.Text} / {_cmbMarka.Text}";
        string islem = yuzde >= 0 ? "zam" : "indirim";
        if (!Mesaj.Onay($"{kapsam}\n\n{secilenler.Count} ürünün fiyatına %{Math.Abs(yuzde):0.#} {islem} uygulansın mı?\n\nBu işlem geri alınamaz (tersi oranla düzeltilebilir)."))
            return;

        int? kategoriId = (_cmbKategori.SelectedItem as Secenek)?.Id;
        int? markaId = (_cmbMarka.SelectedItem as Secenek)?.Id;
        if (Mesaj.Calistir(() => GuncellenenSayi = _servis.TopluFiyatGuncelle(kategoriId, markaId, yuzde, _chkYuvarla.Checked)))
            DialogResult = DialogResult.OK;
    }
}
