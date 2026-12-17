using DevExpress.Utils;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using DevExpress.XtraEditors.Repository;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Columns;
using DevExpress.XtraGrid.Views.Base;
using DevExpress.XtraGrid.Views.Grid;
using PcOtomasyon.Business;
using PcOtomasyon.Entities;

namespace PcOtomasyon.UI;

/// <summary>
/// Sistem Toplama Sihirbazı. Solda parça yuvaları (işlemci, anakart, RAM...), sağda seçili yuvanın
/// adayları: diğer parçalarla uyumlu olanlar üstte, öneri puanına göre sıralı. Yapay zeka seçili yuva
/// için öneri yapabilir. "Sepete Aktar" ile seçilen parçalar satış sepetine geçer.
/// Ekran tamamen kodla kurulur (tasarım dosyası yok).
/// </summary>
public class SistemToplamaForm : XtraForm
{
    private const string Gri = "150,150,150";

    private readonly List<Urun> _stok;
    private readonly Dictionary<Slot, Urun> _secilenler = new();
    private readonly Dictionary<Slot, CheckButton> _slotDugmeleri = new();
    private Slot _aktifSlot = Slot.Islemci;
    private int? _yapayZekaOnerisi;

    // Kontroller
    private readonly PanelControl _pnlSlotlar = new() { Dock = DockStyle.Left, Width = 380, Padding = new Padding(8) };
    private readonly GroupControl _grpAdaylar = new() { Dock = DockStyle.Fill };
    private readonly PanelControl _pnlAraclar = new() { Dock = DockStyle.Top, Height = 56 };
    private readonly CheckEdit _chkUyumlu = new() { Text = "Sadece uyumlu olanlar", Checked = true, Width = 200 };
    private readonly SimpleButton _btnEnIyi = new() { Text = "⭐ En uygununu seç", Width = 170, Height = 34 };
    private readonly ComboBoxEdit _cmbAmac = new() { Width = 230 };
    private readonly SimpleButton _btnYapayZeka = new() { Text = "Yapay zeka önersin", Width = 170, Height = 34 };
    private readonly SimpleButton _btnBosalt = new() { Text = "Yuvayı boşalt", Width = 130, Height = 34 };
    private readonly LabelControl _lblYapayZeka = new()
    {
        AllowHtmlString = true, AutoSizeMode = LabelAutoSizeMode.Vertical, Dock = DockStyle.Top,
        Padding = new Padding(10, 8, 10, 8), Visible = false
    };
    private readonly MarqueeProgressBarControl _prg = new() { Dock = DockStyle.Top, Height = 8, Visible = false };
    private readonly GridControl _grid = new() { Dock = DockStyle.Fill };
    private readonly GridView _view = new();
    private readonly PanelControl _pnlOzet = new() { Dock = DockStyle.Bottom, Height = 130, Padding = new Padding(12, 8, 12, 8) };
    private readonly LabelControl _lblOzet = new()
    {
        AllowHtmlString = true, AutoSizeMode = LabelAutoSizeMode.None, Dock = DockStyle.Fill
    };
    private readonly SimpleButton _btnAktar = new() { Text = "Sepete Aktar", Dock = DockStyle.Right, Width = 200 };
    private readonly SimpleButton _btnVazgec = new() { Text = "Vazgeç", Dock = DockStyle.Right, Width = 120, DialogResult = DialogResult.Cancel };

    private GridColumn? _colUrun;

    /// <summary>Kullanıcının seçtiği parçalar (yuva sırasına göre).</summary>
    public IReadOnlyDictionary<Slot, Urun> Secilenler => _secilenler;

    public SistemToplamaForm(List<Urun> stok, IEnumerable<Urun>? sepettekiler = null)
    {
        _stok = stok;

        Text = "Sistem Toplama Sihirbazı";
        Size = new Size(1360, 840);
        MinimumSize = new Size(1100, 700);
        StartPosition = FormStartPosition.CenterParent;
        ShowInTaskbar = false;
        MinimizeBox = false;
        CancelButton = _btnVazgec;

        ArayuzuKur();

        // Sepette zaten olan parçalar ilgili yuvalara yerleştirilir
        foreach (var urun in sepettekiler ?? Enumerable.Empty<Urun>())
        {
            if (SistemToplamaServis.SlotunuBul(urun) is { } slot && !_secilenler.ContainsKey(slot))
                _secilenler[slot] = urun;
        }

        SlotlariGuncelle();
        SlotSec(BosYuva() ?? Slot.Islemci);
    }

    // ---------------------------------------------------------------- Arayüz

    private void ArayuzuKur()
    {
        // Sol: yuva düğmeleri (Dock=Top ters sırada eklenir)
        var baslik = new LabelControl
        {
            Text = "<b>Parçalar</b><br><size=-2><color=150,150,150>Bir yuvaya tıkla, uyumlu seçenekler sağda listelensin</color></size>",
            AllowHtmlString = true, AutoSizeMode = LabelAutoSizeMode.Vertical, Dock = DockStyle.Top,
            Padding = new Padding(4, 2, 4, 10)
        };
        baslik.Appearance.Font = new Font("Segoe UI", 13f);
        baslik.Appearance.Options.UseFont = true;

        foreach (var slot in Enumerable.Reverse(Enum.GetValues<Slot>()))
        {
            var dugme = new CheckButton
            {
                Dock = DockStyle.Top,
                Height = 76,
                GroupIndex = 1,
                AllowAllUnchecked = false,
                AllowHtmlDraw = DefaultBoolean.True,
                Padding = new Padding(8, 0, 8, 0)
            };
            dugme.Appearance.TextOptions.HAlignment = HorzAlignment.Near;
            dugme.Appearance.TextOptions.WordWrap = WordWrap.Wrap;
            dugme.Appearance.Options.UseTextOptions = true;
            var seciliYuva = slot;
            dugme.Click += (s, e) => SlotSec(seciliYuva);
            _slotDugmeleri[slot] = dugme;
            _pnlSlotlar.Controls.Add(dugme);
        }
        _pnlSlotlar.Controls.Add(baslik);

        // Sağ üst: araç çubuğu
        _cmbAmac.Properties.Items.AddRange(new[]
        {
            "Oyun (1080p)", "Oyun (1440p / yüksek FPS)", "Oyun ve yayın",
            "Video düzenleme ve render", "Yazılım geliştirme", "Ofis ve günlük kullanım"
        });
        _cmbAmac.SelectedIndex = 0;
        _cmbAmac.Properties.NullValuePrompt = "Kullanım amacı";

        int x = 10;
        foreach (Control c in new Control[] { _chkUyumlu, _btnEnIyi, _cmbAmac, _btnYapayZeka, _btnBosalt })
        {
            // Yazı büyüklüğüne ve ekran ölçeğine göre genişlik (yazı sığsın diye)
            if (c is SimpleButton or CheckEdit)
                c.Width = Math.Max(c.Width, TextRenderer.MeasureText(c.Text, AppearanceObject.DefaultFont).Width + 44);
            c.Location = new Point(x, c is SimpleButton ? 10 : 16);
            _pnlAraclar.Controls.Add(c);
            x += c.Width + 10;
        }
        _chkUyumlu.CheckedChanged += (s, e) => AdaylariYukle();
        _btnEnIyi.Click += (s, e) => EnUygununuSec();
        _btnYapayZeka.Click += async (s, e) => await YapayZekaOnerisi();
        _btnBosalt.Click += (s, e) => YuvayiBosalt();

        TabloyuKur();

        _lblYapayZeka.Appearance.Font = new Font("Segoe UI", 11f);
        _lblYapayZeka.Appearance.Options.UseFont = true;

        _grpAdaylar.Controls.Add(_grid);
        _grpAdaylar.Controls.Add(_lblYapayZeka);
        _grpAdaylar.Controls.Add(_prg);
        _grpAdaylar.Controls.Add(_pnlAraclar);

        // Alt: özet ve düğmeler
        _lblOzet.Appearance.Font = new Font("Segoe UI", 11.5f);
        _lblOzet.Appearance.TextOptions.VAlignment = VertAlignment.Top;
        _lblOzet.Appearance.TextOptions.WordWrap = WordWrap.Wrap;
        _lblOzet.Appearance.Options.UseFont = true;
        _lblOzet.Appearance.Options.UseTextOptions = true;

        _btnAktar.Appearance.Font = new Font("Segoe UI", 12f, FontStyle.Bold);
        _btnAktar.Appearance.Options.UseFont = true;
        _btnAktar.ImageOptions.ImageUri.Uri = "Apply";
        _btnAktar.Click += (s, e) => SepeteAktar();

        _pnlOzet.Controls.Add(_lblOzet);
        _pnlOzet.Controls.Add(new Panel { Dock = DockStyle.Right, Width = 10, BackColor = Color.Transparent });
        _pnlOzet.Controls.Add(_btnVazgec);
        _pnlOzet.Controls.Add(new Panel { Dock = DockStyle.Right, Width = 10, BackColor = Color.Transparent });
        _pnlOzet.Controls.Add(_btnAktar);

        Controls.Add(_grpAdaylar);
        Controls.Add(_pnlSlotlar);
        Controls.Add(_pnlOzet);
    }

    private void TabloyuKur()
    {
        _grid.MainView = _view;
        _grid.ViewCollection.Add(_view);
        GridYardimci.Ayarla(_view);
        _view.OptionsView.ShowGroupPanel = false;
        _view.OptionsView.ShowAutoFilterRow = false;
        _view.OptionsFind.AlwaysVisible = false;

        // "+" (seç) düğmesi sütunu
        var secDugmesi = new RepositoryItemButtonEdit { TextEditStyle = TextEditStyles.HideTextEditor };
        secDugmesi.Buttons.Clear();
        secDugmesi.Buttons.Add(new EditorButton(ButtonPredefines.Plus) { ToolTip = "Bu parçayı seç" });
        secDugmesi.ButtonClick += (s, e) => { if (_view.GetFocusedRow() is SlotAdayi a) Sec(a); };
        _grid.RepositoryItems.Add(secDugmesi);

        var puanCubugu = new RepositoryItemProgressBar { Minimum = 0, Maximum = 100, ShowTitle = true };
        _grid.RepositoryItems.Add(puanCubugu);

        var colSec = Sutun("Sec", string.Empty, 46, unbound: true);
        colSec.ColumnEdit = secDugmesi;
        colSec.OptionsColumn.ShowCaption = false;
        colSec.OptionsColumn.FixedWidth = true;

        var colUyum = Sutun("Uyum", "Uyum", 100, unbound: true);
        _colUrun = Sutun(nameof(SlotAdayi.UrunAdi), "Ürün", 260);
        Sutun(nameof(SlotAdayi.TeknikOzet), "Teknik Özellik", 220);
        Sutun(nameof(SlotAdayi.Not), "Değerlendirme", 280);
        var colPuan = Sutun(nameof(SlotAdayi.OneriPuani), "Öneri Puanı", 120);
        colPuan.ColumnEdit = puanCubugu;
        var colFiyat = Sutun(nameof(SlotAdayi.Fiyat), "Fiyat", 100);
        colFiyat.DisplayFormat.FormatType = FormatType.Numeric;
        colFiyat.DisplayFormat.FormatString = "c0";
        var colStok = Sutun(nameof(SlotAdayi.Stok), "Stok", 70);

        // Sadece "+" düğmesi tıklanabilir, diğer sütunlar salt okunur
        _view.OptionsBehavior.Editable = true;
        _view.OptionsBehavior.ReadOnly = false;
        _view.OptionsBehavior.EditorShowMode = EditorShowMode.MouseDown;
        _view.OptionsView.ShowButtonMode = ShowButtonModeEnum.ShowAlways;
        foreach (GridColumn sutun in _view.Columns)
            sutun.OptionsColumn.AllowEdit = sutun == colSec;

        GridGorunum.Rozet(_view, colUyum, satir => satir is SlotAdayi a
            ? (a.Uyumlu ? ("✔ Uyumlu", GridGorunum.Yesil) : ("✖ Uyumsuz", GridGorunum.Kirmizi))
            : null);
        GridGorunum.Rozet(_view, colStok, satir => satir is SlotAdayi a
            ? (a.Stok.ToString(), GridGorunum.StokRengi(a.Urun))
            : null);
        GridGorunum.BosMesaj(_view, "Bu parça için stokta uygun ürün yok");

        // Uyumsuzlar soluk kırmızı, yapay zekanın önerdiği satır kalın
        _view.RowStyle += (s, e) =>
        {
            if (e.RowHandle < 0 || _view.GetRow(e.RowHandle) is not SlotAdayi a)
                return;
            if (!a.Uyumlu)
            {
                e.Appearance.ForeColor = GridGorunum.KritikYazi;
                e.HighPriority = true;
            }
            else if (a.Urun.Id == _yapayZekaOnerisi)
            {
                e.Appearance.FontStyleDelta = FontStyle.Bold;
                e.HighPriority = true;
            }
        };
        _view.CustomColumnDisplayText += (s, e) =>
        {
            if (e.Column == _colUrun && _grid.DataSource is List<SlotAdayi> liste &&
                e.ListSourceRowIndex >= 0 && e.ListSourceRowIndex < liste.Count &&
                liste[e.ListSourceRowIndex].Urun.Id == _yapayZekaOnerisi)
                e.DisplayText = "⭐ " + e.Value;
        };
        _view.DoubleClick += (s, e) =>
        {
            var bilgi = _view.CalcHitInfo(_grid.PointToClient(MousePosition));
            if (bilgi.InRow && bilgi.Column?.FieldName != "Sec" && _view.GetFocusedRow() is SlotAdayi a)
                Sec(a);
        };
    }

    private GridColumn Sutun(string alan, string baslik, int genislik, bool unbound = false)
    {
        var sutun = _view.Columns.AddVisible(alan, baslik);
        sutun.Width = genislik;
        if (unbound)
        {
            sutun.UnboundDataType = typeof(string);
            sutun.OptionsColumn.AllowSort = DefaultBoolean.False;
            sutun.OptionsFilter.AllowFilter = false;
        }
        return sutun;
    }

    // ---------------------------------------------------------------- Yuvalar

    private Slot? BosYuva() => Enum.GetValues<Slot>().Cast<Slot?>().FirstOrDefault(s => !_secilenler.ContainsKey(s!.Value));

    private void SlotSec(Slot slot)
    {
        _aktifSlot = slot;
        _yapayZekaOnerisi = null;
        _lblYapayZeka.Visible = false;
        _slotDugmeleri[slot].Checked = true;
        _grpAdaylar.Text = $"{SistemToplamaServis.SlotAdi(slot)} seçenekleri (uyumluluğa ve öneri puanına göre sıralı)";
        _btnBosalt.Enabled = _secilenler.ContainsKey(slot);
        AdaylariYukle();
    }

    private List<SlotAdayi> TumAdaylar() => SistemToplamaServis.Adaylar(_aktifSlot, _secilenler, _stok);

    private void AdaylariYukle()
    {
        var tumu = TumAdaylar();
        var adaylar = _chkUyumlu.Checked ? tumu.Where(a => a.Uyumlu).ToList() : tumu;
        _grid.DataSource = adaylar;

        // Uyumlu ürün yoksa nedenini göster (ör. yeterli watt'ta güç kaynağı stokta yok)
        if (adaylar.Count == 0 && tumu.Count > 0)
        {
            _yapayZekaOnerisi = null;
            _lblYapayZeka.Text = EksikUrunMesaji(tumu);
            _lblYapayZeka.Visible = true;
        }

        // Seçili ürün varsa onun satırına, yoksa en üste odaklan
        if (_secilenler.TryGetValue(_aktifSlot, out var secili))
        {
            int sira = adaylar.FindIndex(a => a.Urun.Id == secili.Id);
            if (sira >= 0)
                _view.FocusedRowHandle = _view.GetRowHandle(sira);
        }
    }

    private string EksikUrunMesaji(List<SlotAdayi> tumu)
    {
        string slotAdi = SistemToplamaServis.SlotAdi(_aktifSlot).ToLower(new System.Globalization.CultureInfo("tr-TR"));
        string ipucu = $"<color={Gri}>Yönetici Ürünler ekranından yeni ürün ya da stok ekleyebilir. " +
                       "\"Sadece uyumlu olanlar\" işaretini kaldırırsanız en yakın seçenekleri de görürsünüz.</color>";

        if (_aktifSlot == Slot.GucKaynagi && _secilenler.Values.OfType<EkranKarti>().FirstOrDefault() is { } gpu)
        {
            int gereken = UyumlulukServis.OnerilenGuc(gpu, _secilenler.Values.OfType<Islemci>().FirstOrDefault());
            int enGuclu = tumu.Select(a => UyumlulukServis.GucKaynagiWatt(a.Urun) ?? 0).DefaultIfEmpty(0).Max();
            return $"<b><color=245,124,0>⚠ Stokta en az {gereken} W güç kaynağı yok.</color></b> " +
                   $"Seçilen sistem bu gücü istiyor, stoktaki en güçlü güç kaynağı {enGuclu} W.<br>{ipucu}";
        }
        return $"<b><color=245,124,0>⚠ Seçili parçalarla uyumlu {slotAdi} stokta yok.</color></b> " +
               $"Örnek neden: {tumu[0].Not}<br>{ipucu}";
    }

    private void Sec(SlotAdayi aday)
    {
        if (!aday.Uyumlu && !Mesaj.Onay($"Bu parça seçili sistemle uyumsuz:\n{aday.Not}\n\nYine de seçilsin mi?"))
            return;

        _view.CloseEditor();
        _secilenler[_aktifSlot] = aday.Urun;
        SlotlariGuncelle();

        // Akıcı kullanım: sıradaki boş yuvaya otomatik geç
        if (BosYuva() is { } sonraki)
            BeginInvoke(new Action(() => SlotSec(sonraki)));
        else
            BeginInvoke(new Action(() => SlotSec(_aktifSlot)));
    }

    private void EnUygununuSec()
    {
        var enIyi = TumAdaylar().FirstOrDefault(a => a.Uyumlu);
        if (enIyi is null)
            Mesaj.Uyari("Bu parça için seçili sistemle uyumlu ürün yok.");
        else
            Sec(enIyi);
    }

    private void YuvayiBosalt()
    {
        if (_secilenler.Remove(_aktifSlot))
        {
            SlotlariGuncelle();
            SlotSec(_aktifSlot);
        }
    }

    /// <summary>Soldaki yuva düğmelerinin yazılarını ve alttaki özeti günceller.</summary>
    private void SlotlariGuncelle()
    {
        foreach (var (slot, dugme) in _slotDugmeleri)
        {
            string ad = SistemToplamaServis.SlotAdi(slot);
            if (!_secilenler.TryGetValue(slot, out var urun))
            {
                dugme.Text = $"<b>{ad}</b><br><color={Gri}>Seçilmedi, tıklayıp seç</color>";
                continue;
            }

            // Bu parça diğerleriyle hâlâ uyumlu mu? (sonradan seçilen bir parça uyumu bozmuş olabilir)
            var digerleri = _secilenler.Where(k => k.Key != slot).Select(k => k.Value);
            bool uyumlu = !UyumlulukServis.Kontrol(digerleri.Append(urun)).Any(k => k.Durum == UyumDurumu.Sorun);
            string durum = uyumlu ? "<color=46,160,67>✔</color>" : "<color=229,57,53>✖ uyumsuz</color>";
            dugme.Text = $"<b>{ad}</b>  {durum}<br>{urun}<br><b>{urun.Fiyat:c0}</b>";
        }
        OzetiGuncelle();
    }

    private void OzetiGuncelle()
    {
        var urunler = _secilenler.Values.ToList();
        decimal toplam = urunler.Sum(u => u.Fiyat);
        var satirlar = new List<string>
        {
            $"<size=+4><b>Toplam: {toplam:c0}</b></size>   <color={Gri}>{urunler.Count} / {_slotDugmeleri.Count} parça seçildi</color>"
        };

        var performans = UyumlulukServis.PerformansDegerlendir(urunler);
        if (performans is not null)
        {
            var renk = PuanHalkasi.PuanRengi(performans.ToplamPuan);
            satirlar.Add($"<b><color={renk.R},{renk.G},{renk.B}>Performans: {performans.Seviye} ({performans.ToplamPuan}/100)</color></b>" +
                         $"  <color={Gri}>{performans.DarbogazNotu}</color>");
        }

        var kontroller = UyumlulukServis.Kontrol(urunler);
        var sorunlar = kontroller.Where(k => k.Durum == UyumDurumu.Sorun).ToList();
        var uyarilar = kontroller.Where(k => k.Durum == UyumDurumu.Uyari).ToList();
        if (sorunlar.Count > 0)
            satirlar.Add($"<color=229,57,53><b>✖ {sorunlar.Count} uyumsuzluk:</b> {sorunlar[0].Mesaj}</color>");
        else if (urunler.Count > 1)
            satirlar.Add("<color=46,160,67><b>✔ Seçilen parçalar birbiriyle uyumlu</b></color>" +
                         (uyarilar.Count > 0 ? $"  <color=245,124,0>⚠ {uyarilar[0].Mesaj}</color>" : string.Empty));

        _lblOzet.Text = string.Join("<br>", satirlar);
        _btnAktar.Enabled = urunler.Count > 0;
    }

    // ---------------------------------------------------------------- Yapay zeka

    private async Task YapayZekaOnerisi()
    {
        var adaylar = TumAdaylar();
        Mesgul(true);
        try
        {
            var asistan = new YapayZekaAsistani();
            var digerleri = _secilenler.Where(k => k.Key != _aktifSlot).Select(k => k.Value);
            var (urunId, gerekce) = await asistan.SlotOnerisiAsync(_aktifSlot, digerleri, adaylar, _cmbAmac.Text);

            _yapayZekaOnerisi = urunId;
            var onerilen = adaylar.FirstOrDefault(a => a.Urun.Id == urunId);
            _lblYapayZeka.Text = onerilen is null
                ? $"<b>Yapay zeka:</b> {Metinler.YapayZekaMetni(gerekce)}"
                : $"<b>⭐ Yapay zeka önerisi: {onerilen.Urun}</b>  ({onerilen.Fiyat:c0})<br>" +
                  $"{Metinler.YapayZekaMetni(gerekce)}<br><color={Gri}>Seçmek için satırdaki + düğmesine basın.</color>";
            _lblYapayZeka.Visible = true;

            AdaylariYukle();
            if (onerilen is not null && _grid.DataSource is List<SlotAdayi> liste)
            {
                int sira = liste.FindIndex(a => a.Urun.Id == urunId);
                if (sira >= 0)
                    _view.FocusedRowHandle = _view.GetRowHandle(sira);
            }
        }
        catch (Exception ex)
        {
            Mesaj.Hata(ex);
        }
        finally
        {
            Mesgul(false);
        }
    }

    private void Mesgul(bool mesgul)
    {
        _prg.Visible = mesgul;
        _btnYapayZeka.Enabled = !mesgul;
        _btnEnIyi.Enabled = !mesgul;
        _pnlSlotlar.Enabled = !mesgul;
        UseWaitCursor = mesgul;
    }

    // ---------------------------------------------------------------- Bitiş

    private void SepeteAktar()
    {
        if (_secilenler.Count == 0)
        {
            Mesaj.Uyari("Sepete aktarmak için en az bir parça seçin.");
            return;
        }
        bool uyumsuzlukVar = UyumlulukServis.Kontrol(_secilenler.Values).Any(k => k.Durum == UyumDurumu.Sorun);
        if (uyumsuzlukVar && !Mesaj.Onay("Seçilen parçalar arasında uyumsuzluk var. Yine de sepete aktarılsın mı?"))
            return;

        DialogResult = DialogResult.OK;
    }
}
