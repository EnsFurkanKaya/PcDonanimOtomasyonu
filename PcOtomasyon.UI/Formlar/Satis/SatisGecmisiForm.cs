using DevExpress.XtraEditors;
using DevExpress.XtraGrid.Views.Base;
using PcOtomasyon.Business;
using PcOtomasyon.Entities;

namespace PcOtomasyon.UI;

/// <summary>Geçmiş satışlar, tarih filtresi, satış detayı ve satış iptali.</summary>
public partial class SatisGecmisiForm : XtraForm
{
    private readonly SatisServis _servis = new();
    private bool _tarihFiltresi;

    public SatisGecmisiForm()
    {
        InitializeComponent();
        Yetki.SadeceYonetici(btnIptal);   // satış iptali sadece yöneticide

        GridYardimci.Ayarla(viewSatislar);
        GridYardimci.Ayarla(viewDetay);
        viewDetay.OptionsView.ShowGroupPanel = false;
        viewDetay.OptionsView.ShowAutoFilterRow = false;
        viewDetay.OptionsFind.AlwaysVisible = false;

        // Ödeme türü renkli rozet olarak gösterilir
        GridGorunum.Rozet(viewSatislar, colOdeme, satir => satir is Satis s
            ? (Metinler.OdemeTipiAdi(s.OdemeTipi), s.OdemeTipi switch
            {
                OdemeTipi.Nakit => GridGorunum.Yesil,
                OdemeTipi.KrediKarti => GridGorunum.Mavi,
                _ => GridGorunum.Turuncu
            })
            : null);
        GridGorunum.BosMesaj(viewSatislar, "Bu tarih aralığında satış yok");
        GridGorunum.BosMesaj(viewDetay, "Ürünlerini görmek için yukarıdan bir satış seçin");

        Olaylar.Abone(this, Yukle);
    }

    private void SatisGecmisiForm_Load(object? sender, EventArgs e)
    {
        dtBaslangic.DateTime = DateTime.Today.AddDays(-30);
        dtBitis.DateTime = DateTime.Today;
        Yukle();
    }

    private void Yukle()
    {
        Mesaj.Calistir(() =>
        {
            gridSatislar.DataSource = _tarihFiltresi
                ? _servis.TarihAraligi(dtBaslangic.DateTime, dtBitis.DateTime)
                : _servis.GetirHepsi();
        });
        DetayYukle();
    }

    private Satis? SeciliSatis() => viewSatislar.GetFocusedRow() as Satis;

    private void DetayYukle()
    {
        var secili = SeciliSatis();
        if (secili is null)
        {
            grpDetay.Text = "Satış Detayı";
            gridDetay.DataSource = null;
            return;
        }
        grpDetay.Text = $"Satış Detayı: Fiş {secili.Id}, {secili.Musteri?.AdSoyad}, {secili.Tarih:dd.MM.yyyy HH:mm}";
        Mesaj.Calistir(() =>
            gridDetay.DataSource = _servis.GetirDetayli(secili.Id)?.SatisDetaylari.ToList());
    }

    private void viewSatislar_FocusedRowChanged(object? sender, FocusedRowChangedEventArgs e) => DetayYukle();

    private void btnFiltrele_Click(object? sender, EventArgs e)
    {
        if (dtBitis.DateTime < dtBaslangic.DateTime)
        {
            Mesaj.Uyari("Bitiş tarihi başlangıç tarihinden önce olamaz.");
            return;
        }
        _tarihFiltresi = true;
        Yukle();
    }

    private void btnTumu_Click(object? sender, EventArgs e)
    {
        _tarihFiltresi = false;
        Yukle();
    }

    private void btnIptal_Click(object? sender, EventArgs e)
    {
        var satis = SeciliSatis();
        if (satis is null)
        {
            Mesaj.Uyari("Lütfen iptal edilecek satışı seçin.");
            return;
        }
        if (!Mesaj.Onay($"{satis.Id} numaralı satış ({satis.ToplamTutar:c2}) iptal edilecek ve " +
                        "ürünler stoğa geri eklenecek. Emin misiniz?"))
            return;

        if (Mesaj.Calistir(() => _servis.Sil(satis.Id)))
        {
            Bildirim.Goster("Satış iptal edildi", $"Fiş {satis.Id}: ürünler stoğa geri eklendi.");
            Olaylar.VeriDegistiBildir();
        }
    }

    private void btnExcel_Click(object? sender, EventArgs e) => GridYardimci.ExcelAktar(gridSatislar, "Satislar");

    private void btnPdf_Click(object? sender, EventArgs e) => GridYardimci.PdfAktar(gridSatislar, "Satislar");

    private void viewSatislar_CustomColumnDisplayText(object? sender, CustomColumnDisplayTextEventArgs e)
    {
        if (e.Column == colOdeme && e.Value is OdemeTipi tip)
            e.DisplayText = Metinler.OdemeTipiAdi(tip);
    }

    private void viewDetay_CustomUnboundColumnData(object? sender, CustomColumnDataEventArgs e)
    {
        if (e.Column == colDUrun && e.IsGetData && e.Row is SatisDetay detay)
            e.Value = detay.Urun?.ToString() ?? "Silinmiş ürün";
    }
}
