using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Repository;
using DevExpress.XtraGrid.Views.Base;
using DevExpress.XtraGrid.Views.Grid;
using PcOtomasyon.Business;
using PcOtomasyon.Entities;

namespace PcOtomasyon.UI;

public partial class UrunListeForm : XtraForm
{
    private readonly UrunServis _servis = new();
    private readonly RepositoryItemTextEdit _bosHucre = new();
    private readonly UrunDetayPaneli _detay = new() { Dock = DockStyle.Bottom, Height = 250 };

    public UrunListeForm()
    {
        InitializeComponent();
        TopluFiyatDugmesiniEkle();
        Yetki.SadeceYonetici(btnEkle, btnDuzenle, btnSil, btnStokEkle, _btnTopluFiyat);   // satış personeli ürünleri sadece görür
        GridYardimci.Ayarla(gridView);
        GorselHucreleriAyarla();

        // Listenin altında seçili ürünün yatay kartı
        _detay.Height = LogicalToDeviceUnits(250);   // ekran ölçeğine göre
        Controls.Add(_detay);
        Controls.SetChildIndex(_detay, 1);
        gridView.FocusedRowChanged += (s, e) => _detay.Goster(SeciliUrun());

        // Başka bir ekranda satış/stok değişince liste kendini yeniler
        Olaylar.Abone(this, Yukle);
    }

    private void UrunListeForm_Load(object? sender, EventArgs e) => Yukle();

    private void GorselHucreleriAyarla()
    {
        // Performans puanı hücre içinde ilerleme çubuğu olarak gösterilir
        var puanCubugu = new RepositoryItemProgressBar
        {
            Minimum = 0,
            Maximum = 100,
            ShowTitle = true,
            PercentView = false
        };
        gridUrunler.RepositoryItems.AddRange(new RepositoryItem[] { puanCubugu, _bosHucre });
        colPuan.ColumnEdit = puanCubugu;

        // Stok: kırmızı / turuncu / yeşil rozet, Tür: türe göre renkli rozet
        GridGorunum.StokRozeti(gridView, colStok);
        GridGorunum.TurRozeti(gridView, colTur);
        GridGorunum.BosMesaj(gridView, "Gösterilecek ürün yok");

        gridView.CustomRowCellEdit += gridView_CustomRowCellEdit;
        gridView.CustomColumnDisplayText += gridView_CustomColumnDisplayText;
    }

    /// <summary>Genel ürünlerin performans puanı olmadığı için onlarda çubuk gösterilmez.</summary>
    private void gridView_CustomRowCellEdit(object? sender, CustomRowCellEditEventArgs e)
    {
        if (e.Column == colPuan && gridView.GetRow(e.RowHandle) is GenelUrun)
            e.RepositoryItem = _bosHucre;
    }

    private void gridView_CustomColumnDisplayText(object? sender, CustomColumnDisplayTextEventArgs e)
    {
        if (e.Column == colPuan && e.Value is int puan && puan == 0)
        {
            e.DisplayText = "-";
        }
        else if (e.Column == colAd && gridUrunler.DataSource is List<Urun> liste &&
                 e.ListSourceRowIndex >= 0 && e.ListSourceRowIndex < liste.Count &&
                 liste[e.ListSourceRowIndex].KritikStoktaMi)
        {
            // Metin her çizimde değerden yeniden üretilir; böylece işaret tekrar tekrar eklenmez
            e.DisplayText = "⚠ " + e.Value;
        }
    }

    /// <summary>Ana penceredeki "Kritik Stok" düğmesi bu metodu çağırır.</summary>
    public void SadeceKritikStokGoster() => chkKritik.Checked = true;

    /// <summary>Menüdeki "Ürünler" seçilince kritik stok filtresi kaldırılır.</summary>
    public void TumunuGoster() => chkKritik.Checked = false;

    private void Yukle()
    {
        int? seciliId = SeciliUrun()?.Id;

        Mesaj.Calistir(() =>
        {
            var urunler = _servis.GetirHepsi();
            if (chkKritik.Checked)
                urunler = urunler.Where(u => u.KritikStoktaMi).ToList();
            gridUrunler.DataSource = urunler;
        });

        if (seciliId is not null)
            SatiraGit(seciliId.Value);
        _detay.Goster(SeciliUrun());
    }

    private Urun? SeciliUrun() => gridView.GetFocusedRow() as Urun;

    // ---------- Toplu fiyat güncelleme ----------

    private readonly SimpleButton _btnTopluFiyat = new() { Text = "Toplu Fiyat" };

    /// <summary>"Stok Ekle" düğmesinin hemen sağına "Toplu Fiyat" düğmesini ekler, sağdakileri kaydırır.</summary>
    private void TopluFiyatDugmesiniEkle()
    {
        _btnTopluFiyat.Size = btnStokEkle.Size;
        _btnTopluFiyat.ImageOptions.SvgImage = Ikonlar.Yuzde;
        _btnTopluFiyat.ImageOptions.SvgImageSize = new Size(16, 16);
        int kayma = btnStokEkle.Width + (btnYenile.Left - btnStokEkle.Right);
        foreach (Control kontrol in pnlUst.Controls)
            if (kontrol.Left > btnStokEkle.Left)
                kontrol.Left += kayma;
        _btnTopluFiyat.Location = new Point(btnStokEkle.Left + kayma, btnStokEkle.Top);
        _btnTopluFiyat.Click += (s, e) => TopluFiyat();
        pnlUst.Controls.Add(_btnTopluFiyat);
    }

    private void TopluFiyat()
    {
        if (gridUrunler.DataSource is not List<Urun> liste)
            return;
        // Kritik stok filtresi açık olsa bile tüm ürünler üzerinden çalışılır
        List<Urun> tumu = liste;
        Mesaj.Calistir(() => tumu = _servis.GetirHepsi());

        using var form = new TopluFiyatForm(tumu);
        if (form.ShowDialog(TopLevelControl ?? this) != DialogResult.OK)
            return;
        Olaylar.VeriDegistiBildir();
        string islem = form.Yuzde >= 0 ? "zam" : "indirim";
        Bildirim.Goster("Fiyatlar güncellendi", $"{form.GuncellenenSayi} ürüne %{Math.Abs(form.Yuzde):0.#} {islem} uygulandı.");
    }

    private void SatiraGit(int urunId)
    {
        for (int i = 0; i < gridView.RowCount; i++)
        {
            if (gridView.GetRow(i) is Urun u && u.Id == urunId)
            {
                gridView.FocusedRowHandle = i;
                return;
            }
        }
    }

    private void btnEkle_Click(object? sender, EventArgs e)
    {
        using var form = new UrunDuzenleForm();
        if (form.ShowDialog(TopLevelControl ?? this) == DialogResult.OK)
        {
            Olaylar.VeriDegistiBildir();
            Bildirim.Goster("Ürün eklendi", "Yeni ürün kataloğa kaydedildi.");
        }
    }

    private void btnDuzenle_Click(object? sender, EventArgs e) => SeciliyiDuzenle();

    private void SeciliyiDuzenle()
    {
        var urun = SeciliUrun();
        if (urun is null)
        {
            Mesaj.Uyari("Lütfen düzenlemek için bir ürün seçin.");
            return;
        }

        using var form = new UrunDuzenleForm(urun.Id);
        if (form.ShowDialog(TopLevelControl ?? this) == DialogResult.OK)
        {
            Olaylar.VeriDegistiBildir();
            Bildirim.Goster("Ürün güncellendi", $"{urun} kaydedildi.");
        }
    }

    private void btnSil_Click(object? sender, EventArgs e)
    {
        var urun = SeciliUrun();
        if (urun is null)
        {
            Mesaj.Uyari("Lütfen silmek için bir ürün seçin.");
            return;
        }
        if (!Mesaj.Onay($"'{urun}' ürününü silmek istediğinize emin misiniz?"))
            return;

        if (Mesaj.Calistir(() => _servis.Sil(urun.Id)))
        {
            Olaylar.VeriDegistiBildir();
            Bildirim.Goster("Ürün silindi", $"{urun} katalogdan kaldırıldı.");
        }
    }

    private void btnStokEkle_Click(object? sender, EventArgs e)
    {
        var urun = SeciliUrun();
        if (urun is null)
        {
            Mesaj.Uyari("Lütfen stok eklemek için bir ürün seçin.");
            return;
        }

        string? giris = XtraInputBox.Show(
            $"{urun} için eklenecek adet (mevcut stok: {urun.StokMiktari}):", "Stok Ekle", "1");
        if (string.IsNullOrWhiteSpace(giris))
            return;

        if (!int.TryParse(giris, out int adet) || adet <= 0)
        {
            Mesaj.Uyari("Lütfen sıfırdan büyük bir tam sayı girin.");
            return;
        }

        if (Mesaj.Calistir(() => _servis.StokEkle(urun.Id, adet)))
        {
            Olaylar.VeriDegistiBildir();
            Bildirim.Goster("Stok eklendi", $"{urun}: +{adet} adet (yeni stok: {urun.StokMiktari + adet})");
        }
    }

    private void btnYenile_Click(object? sender, EventArgs e) => Yukle();

    private void btnExcel_Click(object? sender, EventArgs e) => GridYardimci.ExcelAktar(gridUrunler, "Urunler");

    private void btnPdf_Click(object? sender, EventArgs e) => GridYardimci.PdfAktar(gridUrunler, "Urunler");

    private void chkKritik_CheckedChanged(object? sender, EventArgs e) => Yukle();

    private void gridView_DoubleClick(object? sender, EventArgs e)
    {
        var bilgi = gridView.CalcHitInfo(gridUrunler.PointToClient(MousePosition));
        if (bilgi.InRow && Yetki.Yonetici)
            SeciliyiDuzenle();
    }

    /// <summary>"Teknik Özellikler" sütunu her ürünün kendi TeknikOzet() metodundan doldurulur.</summary>
    private void gridView_CustomUnboundColumnData(object? sender, CustomColumnDataEventArgs e)
    {
        if (e.Column == colOzet && e.IsGetData && e.Row is Urun urun)
            e.Value = urun.TeknikOzet();
    }

    /// <summary>Kritik stoktaki ürünlerin yazısı yumuşak kırmızı olur (zemin boyanmaz, her temada okunur).</summary>
    private void gridView_RowStyle(object? sender, RowStyleEventArgs e)
    {
        if (e.RowHandle >= 0 && gridView.GetRow(e.RowHandle) is Urun { KritikStoktaMi: true })
        {
            e.Appearance.ForeColor = GridGorunum.KritikYazi;
            e.HighPriority = true;
        }
    }
}
