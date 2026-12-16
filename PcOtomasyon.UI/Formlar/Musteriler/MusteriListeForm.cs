using DevExpress.XtraEditors;
using PcOtomasyon.Business;
using PcOtomasyon.Entities;

namespace PcOtomasyon.UI;

public partial class MusteriListeForm : XtraForm
{
    private readonly MusteriServis _servis = new();

    public MusteriListeForm()
    {
        InitializeComponent();
        GridYardimci.Ayarla(gridView);
        Olaylar.VeriDegisti += Yukle;
        FormClosed += (s, e) => Olaylar.VeriDegisti -= Yukle;
    }

    private void MusteriListeForm_Load(object? sender, EventArgs e) => Yukle();

    private void Yukle()
    {
        int? seciliId = SeciliMusteri()?.Id;
        Mesaj.Calistir(() => gridMusteriler.DataSource = _servis.GetirHepsi());

        if (seciliId is null)
            return;
        for (int i = 0; i < gridView.RowCount; i++)
        {
            if (gridView.GetRow(i) is Musteri m && m.Id == seciliId)
            {
                gridView.FocusedRowHandle = i;
                break;
            }
        }
    }

    private Musteri? SeciliMusteri() => gridView.GetFocusedRow() as Musteri;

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
