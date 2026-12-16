using DevExpress.XtraEditors;
using DevExpress.XtraGrid.Views.Grid;
using PcOtomasyon.Business;
using PcOtomasyon.Entities;

namespace PcOtomasyon.UI;

/// <summary>Ürünlerde seçilen kategori ve markaların tanımlandığı ekran.</summary>
public partial class KategoriMarkaForm : XtraForm
{
    private readonly KategoriServis _kategoriServis = new();
    private readonly MarkaServis _markaServis = new();

    public KategoriMarkaForm()
    {
        InitializeComponent();
        foreach (var view in new[] { viewKategori, viewMarka })
        {
            GridYardimci.Ayarla(view);
            view.OptionsView.ShowGroupPanel = false;
            view.OptionsView.ShowAutoFilterRow = false;
        }
    }

    private void KategoriMarkaForm_Load(object? sender, EventArgs e) => Yukle();

    private void Yukle()
    {
        Mesaj.Calistir(() =>
        {
            gridKategori.DataSource = _kategoriServis.GetirHepsi();
            gridMarka.DataSource = _markaServis.GetirHepsi();
        });
    }

    /// <summary>Kullanıcıdan ad ister. Vazgeçerse null döner.</summary>
    private static string? AdSor(string baslik, string mesaj, string varsayilan = "")
    {
        string? ad = XtraInputBox.Show(mesaj, baslik, varsayilan);
        return string.IsNullOrWhiteSpace(ad) ? null : ad.Trim();
    }

    private static T? Secili<T>(GridView view) where T : class => view.GetFocusedRow() as T;

    // ---------- Kategoriler ----------

    private void btnKategoriEkle_Click(object? sender, EventArgs e)
    {
        string? ad = AdSor("Yeni Kategori", "Kategori adı:");
        if (ad is not null && Mesaj.Calistir(() => _kategoriServis.Ekle(new Kategori { Ad = ad })))
        {
            Yukle();
            Olaylar.VeriDegistiBildir();
            Bildirim.Goster("Kategori eklendi", ad);
        }
    }

    private void btnKategoriDuzenle_Click(object? sender, EventArgs e)
    {
        var kategori = Secili<Kategori>(viewKategori);
        if (kategori is null)
        {
            Mesaj.Uyari("Lütfen bir kategori seçin.");
            return;
        }

        string? ad = AdSor("Kategori Düzenle", "Yeni kategori adı:", kategori.Ad);
        if (ad is null || ad == kategori.Ad)
            return;

        if (Mesaj.Calistir(() => { kategori.Ad = ad; _kategoriServis.Guncelle(kategori); }))
            Olaylar.VeriDegistiBildir();
        Yukle();
    }

    private void btnKategoriSil_Click(object? sender, EventArgs e)
    {
        var kategori = Secili<Kategori>(viewKategori);
        if (kategori is null)
        {
            Mesaj.Uyari("Lütfen bir kategori seçin.");
            return;
        }
        if (Mesaj.Onay($"'{kategori.Ad}' kategorisini silmek istediğinize emin misiniz?")
            && Mesaj.Calistir(() => _kategoriServis.Sil(kategori.Id)))
            Yukle();
    }

    // ---------- Markalar ----------

    private void btnMarkaEkle_Click(object? sender, EventArgs e)
    {
        string? ad = AdSor("Yeni Marka", "Marka adı:");
        if (ad is not null && Mesaj.Calistir(() => _markaServis.Ekle(new Marka { Ad = ad })))
        {
            Yukle();
            Olaylar.VeriDegistiBildir();
            Bildirim.Goster("Marka eklendi", ad);
        }
    }

    private void btnMarkaDuzenle_Click(object? sender, EventArgs e)
    {
        var marka = Secili<Marka>(viewMarka);
        if (marka is null)
        {
            Mesaj.Uyari("Lütfen bir marka seçin.");
            return;
        }

        string? ad = AdSor("Marka Düzenle", "Yeni marka adı:", marka.Ad);
        if (ad is null || ad == marka.Ad)
            return;

        if (Mesaj.Calistir(() => { marka.Ad = ad; _markaServis.Guncelle(marka); }))
            Olaylar.VeriDegistiBildir();
        Yukle();
    }

    private void btnMarkaSil_Click(object? sender, EventArgs e)
    {
        var marka = Secili<Marka>(viewMarka);
        if (marka is null)
        {
            Mesaj.Uyari("Lütfen bir marka seçin.");
            return;
        }
        if (Mesaj.Onay($"'{marka.Ad}' markasını silmek istediğinize emin misiniz?")
            && Mesaj.Calistir(() => _markaServis.Sil(marka.Id)))
            Yukle();
    }
}
