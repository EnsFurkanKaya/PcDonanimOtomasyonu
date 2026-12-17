using System.ComponentModel;
using DevExpress.Utils;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using DevExpress.XtraEditors.Repository;
using DevExpress.XtraGrid.Columns;
using DevExpress.XtraGrid.Views.Base;
using DevExpress.XtraGrid.Views.Grid;
using PcOtomasyon.Business;
using PcOtomasyon.Entities;

namespace PcOtomasyon.UI;

/// <summary>Sepetteki tek bir satır (sadece ekranda tutulur, satış tamamlanınca kaydedilir).</summary>
public class SepetSatiri
{
    public required Urun Urun { get; init; }
    public int UrunId => Urun.Id;
    public string UrunAdi => Urun.ToString();
    public decimal BirimFiyat => Urun.Fiyat;
    public int Adet { get; set; }
    public decimal AraToplam => Adet * BirimFiyat;
}

/// <summary>
/// Yeni satış ekranı. Ürünler "+" düğmesiyle ya da çift tıklayarak sepete eklenir.
/// Sepet değiştikçe parçaların uyumu (soket, DDR tipi, güç kaynağı) ve performans seviyesi gösterilir.
/// "Satışı Tamamla" denince SatisServis stokları düşer ve satışı tek bir işlemde kaydeder.
/// </summary>
public partial class SatisForm : XtraForm
{
    private static readonly string Gri = "150,150,150";

    private readonly UrunServis _urunServis = new();
    private readonly MusteriServis _musteriServis = new();
    private readonly SatisServis _satisServis = new();
    private readonly BindingList<SepetSatiri> _sepet = new();
    private readonly SimpleButton _btnSistemTopla = new() { Text = "🧩 Sistem Topla (parça parça)", Dock = DockStyle.Right };

    public SatisForm()
    {
        InitializeComponent();

        GridYardimci.Ayarla(viewUrunler);
        viewUrunler.OptionsView.ShowGroupPanel = false;
        viewUrunler.OptionsView.ShowAutoFilterRow = false;

        GridYardimci.Ayarla(viewSepet);
        viewSepet.OptionsView.ShowGroupPanel = false;
        viewSepet.OptionsView.ShowAutoFilterRow = false;
        viewSepet.OptionsFind.AlwaysVisible = false;
        gridSepet.DataSource = _sepet;

        GridGorunum.StokRozeti(viewUrunler, colUStok);
        GridGorunum.KritikSatirlariVurgula(viewUrunler);
        GridGorunum.BosMesaj(viewSepet, "Sepet boş\nÜrün eklemek için soldaki listede + düğmesine basın");

        EkleDugmesiniHazirla();
        SepetDugmeleriniHazirla();

        // Slot slot sistem toplama sihirbazını açan düğme (bilgi panelinin sağında)
        _btnSistemTopla.ImageOptions.SvgImage = Ikonlar.SistemAnalizi;
        _btnSistemTopla.ImageOptions.SvgImageSize = new Size(24, 24);
        _btnSistemTopla.Appearance.Font = new Font(AppearanceObject.DefaultFont, FontStyle.Bold);
        _btnSistemTopla.Appearance.Options.UseFont = true;
        _btnSistemTopla.Appearance.BackColor = Color.FromArgb(0, 120, 212);
        _btnSistemTopla.Appearance.ForeColor = Color.White;
        _btnSistemTopla.Appearance.Options.UseBackColor = true;
        _btnSistemTopla.Appearance.Options.UseForeColor = true;
        _btnSistemTopla.Click += (s, e) => SistemTopla();

        // Bilgi panelinin sağ kenarına yaslanır, öndeki kontrollerin arkasında kalmaz
        pnlBilgi.Padding = new Padding(0, 10, 14, 10);
        pnlBilgi.Controls.Add(_btnSistemTopla);
        _btnSistemTopla.BringToFront();

        lkpMusteri.Properties.DisplayMember = "AdSoyad";
        lkpMusteri.Properties.ValueMember = "Id";
        lkpMusteri.Properties.NullText = "Müşteri seçin...";
        lkpMusteri.Properties.SearchMode = SearchMode.AutoFilter;
        lkpMusteri.Properties.Columns.Add(new LookUpColumnInfo("AdSoyad", "Ad Soyad"));
        lkpMusteri.Properties.Columns.Add(new LookUpColumnInfo("Telefon", "Telefon"));

        spnAdet.Properties.MinValue = 1;
        spnAdet.Properties.MaxValue = 100;
        spnAdet.Properties.IsFloatValue = false;

        rgOdeme.EditValue = (int)OdemeTipi.Nakit;

        // Başka ekranda ürün, stok ya da müşteri değişince listeler yenilenir
        Olaylar.Abone(this, ListeleriYukle);
    }

    // ---------- "+" ve sepet düğmeleri ----------

    /// <summary>Ürün listesinin en başına her satır için bir "+" (sepete ekle) düğmesi ekler.</summary>
    private void EkleDugmesiniHazirla()
    {
        var dugme = DugmeOlustur(new EditorButton(ButtonPredefines.Plus) { ToolTip = "Sepete ekle" });
        dugme.ButtonClick += (s, e) => SeciliUrunuEkle();
        gridUrunler.RepositoryItems.Add(dugme);

        var sutun = DugmeSutunuEkle(viewUrunler, "SepeteEkle", dugme, 46);
        SadeceDugmeDuzenlenebilsin(viewUrunler, sutun);
    }

    /// <summary>Sepetin her satırına + (artır), − (azalt) ve sil düğmeleri ekler.</summary>
    private void SepetDugmeleriniHazirla()
    {
        var dugmeler = DugmeOlustur(
            new EditorButton(ButtonPredefines.Minus) { ToolTip = "Adedi azalt" },
            new EditorButton(ButtonPredefines.Plus) { ToolTip = "Adedi artır" },
            new EditorButton(ButtonPredefines.Delete) { ToolTip = "Sepetten çıkar" });
        dugmeler.ButtonClick += SepetDugmesi_Click;
        gridSepet.RepositoryItems.Add(dugmeler);

        var sutun = DugmeSutunuEkle(viewSepet, "Islem", dugmeler, 110);
        SadeceDugmeDuzenlenebilsin(viewSepet, sutun);
    }

    private static RepositoryItemButtonEdit DugmeOlustur(params EditorButton[] dugmeler)
    {
        var editor = new RepositoryItemButtonEdit { TextEditStyle = TextEditStyles.HideTextEditor };
        editor.Buttons.Clear();
        editor.Buttons.AddRange(dugmeler);
        return editor;
    }

    private static GridColumn DugmeSutunuEkle(GridView view, string ad, RepositoryItem editor, int genislik)
    {
        var sutun = view.Columns.AddVisible(ad, string.Empty);
        sutun.UnboundDataType = typeof(string);
        sutun.ColumnEdit = editor;
        sutun.VisibleIndex = 0;
        sutun.Width = genislik;
        sutun.OptionsColumn.FixedWidth = true;
        sutun.OptionsColumn.ShowCaption = false;
        sutun.OptionsColumn.AllowSort = DefaultBoolean.False;
        sutun.OptionsFilter.AllowFilter = false;
        return sutun;
    }

    /// <summary>Tabloda sadece düğme sütunu tıklanabilir, diğer sütunlar salt okunur kalır.</summary>
    private static void SadeceDugmeDuzenlenebilsin(GridView view, GridColumn dugmeSutunu)
    {
        view.OptionsBehavior.Editable = true;
        view.OptionsBehavior.ReadOnly = false;
        view.OptionsBehavior.EditorShowMode = EditorShowMode.MouseDown;
        view.OptionsView.ShowButtonMode = ShowButtonModeEnum.ShowAlways;
        foreach (GridColumn sutun in view.Columns)
            sutun.OptionsColumn.AllowEdit = sutun == dugmeSutunu;
    }

    private void SepetDugmesi_Click(object? sender, ButtonPressedEventArgs e)
    {
        if (viewSepet.GetFocusedRow() is not SepetSatiri satir)
            return;

        switch (e.Button.Kind)
        {
            case ButtonPredefines.Plus:
                if (satir.Adet + 1 > satir.Urun.StokMiktari)
                {
                    Mesaj.Uyari($"{satir.UrunAdi} için stokta sadece {satir.Urun.StokMiktari} adet var.");
                    return;
                }
                satir.Adet++;
                break;
            case ButtonPredefines.Minus when satir.Adet > 1:
                satir.Adet--;
                break;
            case ButtonPredefines.Minus:
            case ButtonPredefines.Delete:
                viewSepet.CloseEditor();
                _sepet.Remove(satir);
                ToplamiGuncelle();
                return;
        }
        _sepet.ResetItem(_sepet.IndexOf(satir));
        ToplamiGuncelle();
    }

    // ---------- Yükleme ----------

    private void SatisForm_Load(object? sender, EventArgs e)
    {
        _btnSistemTopla.Width = TextRenderer.MeasureText(_btnSistemTopla.Text, _btnSistemTopla.Appearance.Font).Width + 70;

        ListeleriYukle();
        ToplamiGuncelle();
    }

    private void ListeleriYukle()
    {
        UrunleriYukle();
        MusterileriYukle();
    }

    private void UrunleriYukle()
        => Mesaj.Calistir(() =>
            gridUrunler.DataSource = _urunServis.GetirHepsi().Where(u => u.StokMiktari > 0).ToList());

    private void MusterileriYukle()
    {
        // Seçili müşteri yenilemeden sonra da seçili kalsın
        object? secili = lkpMusteri.EditValue;
        Mesaj.Calistir(() => lkpMusteri.Properties.DataSource = _musteriServis.GetirHepsi());
        lkpMusteri.EditValue = secili;
    }

    private void btnYeniMusteri_Click(object? sender, EventArgs e)
    {
        using var form = new MusteriDuzenleForm();
        if (form.ShowDialog(TopLevelControl ?? this) != DialogResult.OK)
            return;

        Olaylar.VeriDegistiBildir();          // müşteri listesi burada da yenilenir
        lkpMusteri.EditValue = form.KaydedilenId;
    }

    // ---------- Sistem toplama sihirbazı ----------

    /// <summary>
    /// Sihirbazı açar. Sepetteki parçalar yuvalara yerleşmiş olarak gelir; sihirbaz kapanınca
    /// yuvası olan parçalar (işlemci, anakart...) sihirbazdaki seçimle değiştirilir,
    /// diğer ürünler (monitör, klavye...) sepette kalır.
    /// </summary>
    private void SistemTopla()
    {
        if (gridUrunler.DataSource is not List<Urun> stok)
            return;

        using var sihirbaz = new SistemToplamaForm(stok, _sepet.Select(s => s.Urun));
        if (sihirbaz.ShowDialog(TopLevelControl ?? this) != DialogResult.OK)
            return;

        foreach (var satir in _sepet.Where(s => SistemToplamaServis.SlotunuBul(s.Urun) is not null).ToList())
            _sepet.Remove(satir);

        foreach (var urun in sihirbaz.Secilenler.Values)
            _sepet.Add(new SepetSatiri { Urun = urun, Adet = 1 });

        ToplamiGuncelle();
        Bildirim.Goster("Sistem sepete eklendi",
            $"{sihirbaz.Secilenler.Count} parça  •  {sihirbaz.Secilenler.Values.Sum(u => u.Fiyat):c0}");
    }

    // ---------- Sepete ekleme ----------

    private void viewUrunler_DoubleClick(object? sender, EventArgs e)
    {
        var bilgi = viewUrunler.CalcHitInfo(gridUrunler.PointToClient(MousePosition));
        if (bilgi.InRow && bilgi.Column?.FieldName != "SepeteEkle")
            SeciliUrunuEkle();
    }

    private void btnSepeteEkle_Click(object? sender, EventArgs e) => SeciliUrunuEkle();

    private void SeciliUrunuEkle()
    {
        if (viewUrunler.GetFocusedRow() is not Urun urun)
        {
            Mesaj.Uyari("Lütfen listeden bir ürün seçin.");
            return;
        }

        int adet = (int)spnAdet.Value;
        var satir = _sepet.FirstOrDefault(s => s.UrunId == urun.Id);
        int sepettekiAdet = satir?.Adet ?? 0;

        // Asıl stok kontrolü satış kaydedilirken yapılır; burada kullanıcı erken uyarılır
        if (sepettekiAdet + adet > urun.StokMiktari)
        {
            Mesaj.Uyari($"{urun} için yeterli stok yok.\nStok: {urun.StokMiktari}, sepette: {sepettekiAdet}");
            return;
        }

        if (satir is null)
        {
            _sepet.Add(new SepetSatiri { Urun = urun, Adet = adet });
        }
        else
        {
            satir.Adet += adet;
            _sepet.ResetItem(_sepet.IndexOf(satir));
        }

        spnAdet.Value = 1;
        ToplamiGuncelle();
    }

    private void btnCikar_Click(object? sender, EventArgs e)
    {
        if (viewSepet.GetFocusedRow() is SepetSatiri satir)
        {
            _sepet.Remove(satir);
            ToplamiGuncelle();
        }
    }

    private void btnTemizle_Click(object? sender, EventArgs e)
    {
        if (_sepet.Count > 0 && Mesaj.Onay("Sepet temizlensin mi?"))
        {
            _sepet.Clear();
            ToplamiGuncelle();
        }
    }

    private void ToplamiGuncelle()
    {
        lblToplam.Text = $"Toplam: {_sepet.Sum(s => s.AraToplam):c2}";
        btnTamamla.Enabled = _sepet.Count > 0;
        UyumuGuncelle();
    }

    // ---------- Uyumluluk ve performans paneli ----------

    private List<UyumSonucu> _uyumSonuclari = new();

    private void UyumuGuncelle()
    {
        var urunler = _sepet.Select(s => s.Urun).ToList();
        if (urunler.Count == 0)
        {
            pnlUyum.Text = "Uyumluluk ve Değerlendirme";
            lblUyum.Text = $"<color={Gri}>Sepete parça ekledikçe soket, bellek tipi ve güç kaynağı uyumu " +
                           "burada kontrol edilir. İşlemci, ekran kartı ve RAM eklenince performans seviyesi de görünür.</color>";
            _uyumSonuclari.Clear();
            return;
        }

        _uyumSonuclari = UyumlulukServis.Kontrol(urunler);
        var satirlar = new List<string>();

        var performans = UyumlulukServis.PerformansDegerlendir(urunler);
        if (performans is not null)
        {
            var renk = PuanHalkasi.PuanRengi(performans.ToplamPuan);
            satirlar.Add($"<b><color={renk.R},{renk.G},{renk.B}>Performans: {performans.Seviye} " +
                         $"({performans.ToplamPuan}/100)</color></b>");
            satirlar.Add($"<color={Gri}>{performans.DarbogazNotu}</color>");
        }

        foreach (var sonuc in _uyumSonuclari)
        {
            satirlar.Add(sonuc.Durum switch
            {
                UyumDurumu.Uygun => $"<color=46,160,67>✔</color>  {sonuc.Mesaj}",
                UyumDurumu.Uyari => $"<color=245,124,0>⚠</color>  {sonuc.Mesaj}",
                _ => $"<color=229,57,53>✖  <b>{sonuc.Mesaj}</b></color>"
            });
        }

        if (satirlar.Count == 0)
            satirlar.Add($"<color={Gri}>Uyumluluk kontrolü için işlemci, anakart, RAM, ekran kartı ya da güç kaynağı ekleyin.</color>");

        lblUyum.Text = string.Join("<br>", satirlar);

        pnlUyum.Text = _uyumSonuclari.Any(s => s.Durum == UyumDurumu.Sorun) ? "Uyumluluk: ✖ uyumsuz parça var"
                     : _uyumSonuclari.Any(s => s.Durum == UyumDurumu.Uyari) ? "Uyumluluk: ⚠ dikkat edilecekler var"
                     : _uyumSonuclari.Count > 0 ? "Uyumluluk: ✔ parçalar uyumlu"
                     : "Uyumluluk ve Değerlendirme";
    }

    // ---------- Satışı tamamlama ----------

    private void btnTamamla_Click(object? sender, EventArgs e)
    {
        if (lkpMusteri.EditValue is not int musteriId)
        {
            Mesaj.Uyari("Lütfen bir müşteri seçin.");
            return;
        }

        // Uyumsuz parça varsa satıcı uyarılır (müşteri parçaları ayrı sistemler için alıyor olabilir)
        if (_uyumSonuclari.Any(s => s.Durum == UyumDurumu.Sorun) &&
            !Mesaj.Onay("Sepette birbiriyle uyumsuz parçalar var. Yine de satış yapılsın mı?"))
            return;

        decimal toplam = _sepet.Sum(s => s.AraToplam);
        var odemeTipi = (OdemeTipi)(int)rgOdeme.EditValue;
        if (!Mesaj.Onay($"Müşteri: {lkpMusteri.Text}\nÜrün adedi: {_sepet.Sum(s => s.Adet)}\n" +
                        $"Toplam: {toplam:c2}\n\nSatış tamamlansın mı?"))
            return;

        int satisId = 0;
        var kalemler = _sepet.Select(s => new SepetKalemi(s.UrunId, s.Adet)).ToList();
        if (!Mesaj.Calistir(() => satisId = _satisServis.SatisTamamla(musteriId, odemeTipi, kalemler)))
            return;

        Bildirim.Goster("Satış tamamlandı", $"Fiş no: {satisId}  •  Toplam: {toplam:c2}");
        _sepet.Clear();
        lkpMusteri.EditValue = null;
        rgOdeme.EditValue = (int)OdemeTipi.Nakit;
        ToplamiGuncelle();

        // Açık olan ürün listesi, satış geçmişi ve gösterge paneli yenilensin
        Olaylar.VeriDegistiBildir();
    }
}
