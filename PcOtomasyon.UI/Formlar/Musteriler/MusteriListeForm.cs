using DevExpress.XtraEditors;
using DevExpress.XtraGrid.Views.Base;
using PcOtomasyon.Business;
using PcOtomasyon.Entities;

namespace PcOtomasyon.UI;

/// <summary>
/// Müşteri listesi. Her müşterinin satış sayısı, toplam harcaması ve son alışverişi görünür;
/// bir müşteri seçilince alttaki tabloda o müşterinin tüm alışverişleri listelenir.
/// </summary>
public partial class MusteriListeForm : XtraForm
{
    private readonly MusteriServis _servis = new();
    private readonly OzetServis _ozetServis = new();
    private readonly MusteriKarti _kart = new() { Dock = DockStyle.Bottom, Height = 230 };

    public MusteriListeForm()
    {
        InitializeComponent();
        Yetki.SadeceYonetici(btnSil);   // müşteri silme sadece yöneticide
        GridYardimci.Ayarla(gridView);

        GridYardimci.Ayarla(viewSatislar);
        viewSatislar.OptionsView.ShowGroupPanel = false;
        viewSatislar.OptionsView.ShowAutoFilterRow = false;
        viewSatislar.OptionsFind.AlwaysVisible = false;
        GridGorunum.BosMesaj(viewSatislar, "Bu müşterinin henüz alışverişi yok");

        // Sıralama: müşteri listesi, altında müşteri kartı şeridi, en altta alışverişler
        _kart.Height = LogicalToDeviceUnits(240);   // ekran ölçeği %125-150 olsa da kart sığsın
        Controls.Add(_kart);
        Controls.SetChildIndex(_kart, 1);
        Resize += (s, e) => grpSatislar.Height = Math.Max(LogicalToDeviceUnits(150), (int)(ClientSize.Height * 0.24));

        // En çok harcama yapan müşteriler üstte
        colToplamHarcama.SortOrder = DevExpress.Data.ColumnSortOrder.Descending;

        Olaylar.Abone(this, Yukle);
    }

    private void MusteriListeForm_Load(object? sender, EventArgs e) => Yukle();

    private void Yukle()
    {
        int? seciliId = SeciliMusteri()?.Id;
        Mesaj.Calistir(() => gridMusteriler.DataSource = _ozetServis.MusteriOzetleri());

        if (seciliId is not null)
        {
            for (int i = 0; i < gridView.RowCount; i++)
            {
                if (gridView.GetRow(i) is MusteriOzeti m && m.Id == seciliId)
                {
                    gridView.FocusedRowHandle = i;
                    break;
                }
            }
        }
        SatislariYukle();
    }

    private MusteriOzeti? SeciliMusteri() => gridView.GetFocusedRow() as MusteriOzeti;

    private void gridView_FocusedRowChanged(object? sender, FocusedRowChangedEventArgs e) => SatislariYukle();

    private void SatislariYukle()
    {
        var musteri = SeciliMusteri();
        _kart.Goster(musteri);
        if (musteri is null)
        {
            grpSatislar.Text = "Seçili Müşterinin Alışverişleri";
            gridSatislar.DataSource = null;
            return;
        }

        grpSatislar.Text = $"{musteri.AdSoyad}: {musteri.SatisSayisi} alışveriş, toplam {musteri.ToplamHarcama:c0}";
        Mesaj.Calistir(() => gridSatislar.DataSource = _ozetServis.MusteriSatislari(musteri.Id));
    }

    private void viewSatislar_CustomColumnDisplayText(object? sender, CustomColumnDisplayTextEventArgs e)
    {
        if (e.Column == colSOdeme && e.Value is OdemeTipi tip)
            e.DisplayText = Metinler.OdemeTipiAdi(tip);
    }

    private void btnEkle_Click(object? sender, EventArgs e)
    {
        using var form = new MusteriDuzenleForm();
        if (form.ShowDialog(TopLevelControl ?? this) == DialogResult.OK)
        {
            Olaylar.VeriDegistiBildir();
            Bildirim.Goster("Müşteri eklendi", "Yeni müşteri kaydedildi.");
        }
    }

    private void btnDuzenle_Click(object? sender, EventArgs e) => SeciliyiDuzenle();

    private void SeciliyiDuzenle()
    {
        var musteri = SeciliMusteri();
        if (musteri is null)
        {
            Mesaj.Uyari("Lütfen düzenlemek için bir müşteri seçin.");
            return;
        }

        using var form = new MusteriDuzenleForm(musteri.Id);
        if (form.ShowDialog(TopLevelControl ?? this) == DialogResult.OK)
        {
            Olaylar.VeriDegistiBildir();
            Bildirim.Goster("Müşteri güncellendi", $"{musteri.AdSoyad} kaydedildi.");
        }
    }

    private void btnSil_Click(object? sender, EventArgs e)
    {
        var musteri = SeciliMusteri();
        if (musteri is null)
        {
            Mesaj.Uyari("Lütfen silmek için bir müşteri seçin.");
            return;
        }
        if (!Mesaj.Onay($"'{musteri.AdSoyad}' adlı müşteriyi silmek istediğinize emin misiniz?"))
            return;

        if (Mesaj.Calistir(() => _servis.Sil(musteri.Id)))
        {
            Olaylar.VeriDegistiBildir();
            Bildirim.Goster("Müşteri silindi", $"{musteri.AdSoyad} kaldırıldı.");
        }
    }

    private void btnYenile_Click(object? sender, EventArgs e) => Yukle();

    private void btnExcel_Click(object? sender, EventArgs e) => GridYardimci.ExcelAktar(gridMusteriler, "Musteriler");

    private void btnPdf_Click(object? sender, EventArgs e) => GridYardimci.PdfAktar(gridMusteriler, "Musteriler");

    private void gridView_DoubleClick(object? sender, EventArgs e)
    {
        var bilgi = gridView.CalcHitInfo(gridMusteriler.PointToClient(MousePosition));
        if (bilgi.InRow)
            SeciliyiDuzenle();
    }
}
