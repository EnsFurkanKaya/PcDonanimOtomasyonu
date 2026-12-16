using DevExpress.Utils;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using DevExpress.XtraLayout.Utils;
using PcOtomasyon.Business;
using PcOtomasyon.Entities;

namespace PcOtomasyon.UI;

/// <summary>
/// Yeni ürün ekleme ve mevcut ürünü düzenleme penceresi.
/// Seçilen ürün türüne göre sadece o türün teknik alanları gösterilir.
/// </summary>
public partial class UrunDuzenleForm : XtraForm
{
    private const int TurIslemci = 0, TurEkranKarti = 1, TurRam = 2;

    private readonly UrunServis _urunServis = new();
    private readonly int? _urunId;
    private Urun? _urun;
    private List<Kategori> _kategoriler = new();

    /// <summary>Yeni ürün için.</summary>
    public UrunDuzenleForm()
    {
        InitializeComponent();
        EditorleriAyarla();
    }

    /// <summary>Mevcut ürünü düzenlemek için.</summary>
    public UrunDuzenleForm(int urunId) : this()
    {
        _urunId = urunId;
    }

    private void EditorleriAyarla()
    {
        SayiAyarla(spnFiyat, 0, 10_000_000, ondalikli: true, format: "n2", artis: 100);
        SayiAyarla(spnStok, 0, 100_000);
        SayiAyarla(spnKritikStok, 0, 10_000);
        spnKritikStok.Value = 5;
        SayiAyarla(spnCekirdek, 1, 128);
        SayiAyarla(spnSaatHizi, 0.5m, 7, ondalikli: true, format: "0.0", artis: 0.1m);
        spnSaatHizi.Value = 4;
        SayiAyarla(spnVram, 1, 64);
        spnVram.Value = 8;
        SayiAyarla(spnBenchmark, 0, 100_000, artis: 500);
        SayiAyarla(spnKapasite, 1, 256);
        spnKapasite.Value = 16;
        SayiAyarla(spnFrekans, 800, 10_000, artis: 100);
        spnFrekans.Value = 3200;

        cmbBellekTipi.Properties.Items.AddRange(new[] { "DDR4", "DDR5" });
        cmbBellekTipi.Properties.TextEditStyle = TextEditStyles.DisableTextEditor;

        txtAd.Properties.MaxLength = 150;
        txtSoket.Properties.MaxLength = 20;
        memoAciklama.Properties.MaxLength = 500;

        ListeAyarla(lkpKategori);
        ListeAyarla(lkpMarka);
    }

    private static void SayiAyarla(SpinEdit editor, decimal min, decimal max,
        bool ondalikli = false, string format = "n0", decimal artis = 1)
    {
        editor.Properties.MinValue = min;
        editor.Properties.MaxValue = max;
        editor.Properties.IsFloatValue = ondalikli;
        editor.Properties.Increment = artis;
        editor.Properties.DisplayFormat.FormatType = FormatType.Numeric;
        editor.Properties.DisplayFormat.FormatString = format;
        editor.Value = min;
    }

    private static void ListeAyarla(LookUpEdit editor)
    {
        editor.Properties.DisplayMember = "Ad";
        editor.Properties.ValueMember = "Id";
        editor.Properties.NullText = "Seçiniz...";
        editor.Properties.ShowHeader = false;
        editor.Properties.ShowFooter = false;
        editor.Properties.Columns.Add(new LookUpColumnInfo("Ad", "Ad"));
    }

    private void UrunDuzenleForm_Load(object? sender, EventArgs e)
    {
        if (!Mesaj.Calistir(VerileriYukle))
            BeginInvoke(new Action(Close));
    }

    private void VerileriYukle()
    {
        _kategoriler = new KategoriServis().GetirHepsi();
        lkpKategori.Properties.DataSource = _kategoriler;
        lkpMarka.Properties.DataSource = new MarkaServis().GetirHepsi();

        if (_urunId is null)
        {
            Text = "Yeni Ürün";
            rgTur.SelectedIndex = TurIslemci;
            TurAlanlariniGoster();
            return;
        }

        _urun = _urunServis.GetirId(_urunId.Value)
                ?? throw new IsKuraliException("Ürün bulunamadı. Silinmiş olabilir.");

        Text = "Ürün Düzenle: " + _urun.Ad;
        rgTur.SelectedIndex = _urun switch
        {
            Islemci => TurIslemci,
            EkranKarti => TurEkranKarti,
            Ram => TurRam,
            _ => 3
        };
        rgTur.Enabled = false;   // kayıtlı ürünün türü değiştirilemez

        txtAd.Text = _urun.Ad;
        lkpKategori.EditValue = _urun.KategoriId;
        lkpMarka.EditValue = _urun.MarkaId;
        spnFiyat.Value = _urun.Fiyat;
        spnStok.Value = _urun.StokMiktari;
        spnKritikStok.Value = _urun.KritikStok;
        memoAciklama.Text = _urun.Aciklama;

        switch (_urun)
        {
            case Islemci islemci:
                spnCekirdek.Value = islemci.CekirdekSayisi;
                spnSaatHizi.Value = islemci.SaatHiziGhz;
                txtSoket.Text = islemci.Soket;
                break;
            case EkranKarti ekranKarti:
                spnVram.Value = ekranKarti.VramGb;
                spnBenchmark.Value = ekranKarti.BenchmarkPuani;
                break;
            case Ram ram:
                spnKapasite.Value = ram.KapasiteGb;
                spnFrekans.Value = ram.FrekansMhz;
                cmbBellekTipi.EditValue = ram.BellekTipi;
                break;
        }

        TurAlanlariniGoster();
    }

    private void rgTur_SelectedIndexChanged(object? sender, EventArgs e)
    {
        TurAlanlariniGoster();

        // Yeni üründe kategori seçilmemişse türe uyan kategoriyi otomatik seç
        if (_urun is null && lkpKategori.EditValue is null)
        {
            string? aranan = rgTur.SelectedIndex switch
            {
                TurIslemci => "İşlemci",
                TurEkranKarti => "Ekran Kartı",
                TurRam => "RAM",
                _ => null
            };
            var kategori = _kategoriler.FirstOrDefault(k => k.Ad == aranan);
            if (kategori is not null)
                lkpKategori.EditValue = kategori.Id;
        }
    }

    private void TurAlanlariniGoster()
    {
        grpIslemci.Visibility = Goster(rgTur.SelectedIndex == TurIslemci);
        grpEkranKarti.Visibility = Goster(rgTur.SelectedIndex == TurEkranKarti);
        grpRam.Visibility = Goster(rgTur.SelectedIndex == TurRam);
        BoyutuAyarla();
    }

    /// <summary>Gizlenen alanlardan boşluk kalmasın diye pencere yüksekliğini içeriğe göre ayarlar.</summary>
    private void BoyutuAyarla()
    {
        int icerik = lciMemoAciklama.Bounds.Bottom;
        foreach (var grup in new[] { grpIslemci, grpEkranKarti, grpRam })
        {
            if (grup.Visibility == LayoutVisibility.Always)
                icerik += grup.Height;
        }
        int bosluk = (int)(30 * DeviceDpi / 96f);
        ClientSize = new Size(ClientSize.Width, icerik + bosluk + pnlAlt.Height);
    }

    private static LayoutVisibility Goster(bool goster) => goster ? LayoutVisibility.Always : LayoutVisibility.Never;

    private void btnKaydet_Click(object? sender, EventArgs e)
    {
        if (Mesaj.Calistir(Kaydet))
            DialogResult = DialogResult.OK;
    }

    private void Kaydet()
    {
        bool yeniKayit = _urun is null;

        Urun urun = _urun ?? rgTur.SelectedIndex switch
        {
            TurIslemci => new Islemci(),
            TurEkranKarti => new EkranKarti(),
            TurRam => new Ram(),
            _ => new GenelUrun()
        };

        // Kurallara uymayan değerde entity sınıfı DogrulamaException fırlatır
        urun.Ad = txtAd.Text;
        urun.KategoriId = lkpKategori.EditValue is int kategoriId ? kategoriId : 0;
        urun.MarkaId = lkpMarka.EditValue is int markaId ? markaId : 0;
        urun.Fiyat = spnFiyat.Value;
        urun.StokMiktari = (int)spnStok.Value;
        urun.KritikStok = (int)spnKritikStok.Value;
        urun.Aciklama = string.IsNullOrWhiteSpace(memoAciklama.Text) ? null : memoAciklama.Text.Trim();

        switch (urun)
        {
            case Islemci islemci:
                islemci.CekirdekSayisi = (int)spnCekirdek.Value;
                islemci.SaatHiziGhz = spnSaatHizi.Value;
                islemci.Soket = string.IsNullOrWhiteSpace(txtSoket.Text) ? null : txtSoket.Text.Trim();
                break;
            case EkranKarti ekranKarti:
                ekranKarti.VramGb = (int)spnVram.Value;
                ekranKarti.BenchmarkPuani = (int)spnBenchmark.Value;
                break;
            case Ram ram:
                ram.KapasiteGb = (int)spnKapasite.Value;
                ram.FrekansMhz = (int)spnFrekans.Value;
                ram.BellekTipi = cmbBellekTipi.EditValue as string;
                break;
        }

        if (yeniKayit)
            _urunServis.Ekle(urun);
        else
            _urunServis.Guncelle(urun);
    }
}
