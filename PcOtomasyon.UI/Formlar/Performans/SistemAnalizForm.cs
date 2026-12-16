using DevExpress.Utils;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using PcOtomasyon.Business;
using PcOtomasyon.Entities;

namespace PcOtomasyon.UI;

/// <summary>
/// Sistem analizi: kullanıcı işlemci, ekran kartı ve RAM seçer; program her parçanın
/// performans puanını kadranlarda gösterir, darboğaz analizi yapar ve
/// isteğe bağlı olarak yapay zekadan (Gemini) yorum alır.
/// </summary>
public partial class SistemAnalizForm : XtraForm
{
    private readonly UrunServis _urunServis = new();
    private readonly PerformansServis _performansServis = new();

    private AnalizSonucu? _sonuc;
    private string? _yapayZekaYorumu;


    public SistemAnalizForm()
    {
        InitializeComponent();

        ListeAyarla(lkpIslemci, "İşlemci seçin...");
        ListeAyarla(lkpEkranKarti, "Ekran kartı seçin...");
        ListeAyarla(lkpRam, "RAM seçin...");

        halkaIslemci.Baslik = "İşlemci";
        halkaEkranKarti.Baslik = "Ekran Kartı";
        halkaRam.Baslik = "RAM";
        halkaToplam.Baslik = "Toplam Puan";
        foreach (var halka in new[] { halkaIslemci, halkaEkranKarti, halkaRam, halkaToplam })
            halka.AltYazi = "Parça seçilmedi";
        halkaToplam.AltYazi = "Analiz bekleniyor";

        memoYorum.Text = "Analizden sonra \"Yapay Zeka Yorumu\" düğmesine basarak sistemin " +
                         "hangi kullanım için uygun olduğunu yapay zekaya sorabilirsiniz.";

        Olaylar.VeriDegisti += ListeleriYukle;
        FormClosed += (s, e) => Olaylar.VeriDegisti -= ListeleriYukle;
    }

    private static void ListeAyarla(LookUpEdit liste, string bosYazi)
    {
        liste.Properties.DisplayMember = "Ad";
        liste.Properties.ValueMember = "Id";
        liste.Properties.NullText = bosYazi;
        liste.Properties.SearchMode = SearchMode.AutoFilter;
        liste.Properties.DropDownRows = 12;
        liste.Properties.PopupWidth = 460;
        liste.Properties.Columns.Add(new LookUpColumnInfo("Ad", "Ürün", 260));
        liste.Properties.Columns.Add(new LookUpColumnInfo("Puan", "Puan", 60));
        var fiyat = new LookUpColumnInfo("Fiyat", "Fiyat", 90)
        {
            FormatType = FormatType.Numeric,
            FormatString = "c0"
        };
        liste.Properties.Columns.Add(fiyat);
    }

    private void SistemAnalizForm_Load(object? sender, EventArgs e) => ListeleriYukle();

    private void ListeleriYukle()
    {
        Mesaj.Calistir(() =>
        {
            ListeDoldur(lkpIslemci, _urunServis.GetirTure<Islemci>());
            ListeDoldur(lkpEkranKarti, _urunServis.GetirTure<EkranKarti>());
            ListeDoldur(lkpRam, _urunServis.GetirTure<Ram>());
        });
    }

    /// <summary>Listeyi doldurur; yenilemeden önce seçili olan ürün seçili kalır.</summary>
    private static void ListeDoldur<T>(LookUpEdit liste, List<T> urunler) where T : Urun
    {
        object? secili = liste.EditValue;
        liste.Properties.DataSource = urunler
            .OrderByDescending(u => u.PerformansPuani)
            .Select(u => new { u.Id, Ad = u.ToString(), Puan = u.PerformansPuani, u.Fiyat })
            .ToList();
        liste.EditValue = secili;
    }

    private void btnAnaliz_Click(object? sender, EventArgs e) => AnalizYap();

    private bool AnalizYap()
    {
        if (lkpIslemci.EditValue is not int islemciId ||
            lkpEkranKarti.EditValue is not int ekranKartiId ||
            lkpRam.EditValue is not int ramId)
        {
            Mesaj.Uyari("Lütfen işlemci, ekran kartı ve RAM seçin.");
            return false;
        }

        bool basarili = Mesaj.Calistir(() =>
            _sonuc = _performansServis.AnalizEt(islemciId, ekranKartiId, ramId));
        if (!basarili || _sonuc is null)
            return false;

        SonucuGoster(_sonuc);
        _yapayZekaYorumu = null;
        memoYorum.Text = "Bu sistem için yapay zekanın yorumunu almak üzere \"Yapay Zeka Yorumu\" düğmesine basın.";
        return true;
    }

    private void SonucuGoster(AnalizSonucu s)
    {
        halkaIslemci.Deger = s.IslemciPuani;
        halkaIslemci.AltYazi = s.Islemci.ToString();
        halkaEkranKarti.Deger = s.EkranKartiPuani;
        halkaEkranKarti.AltYazi = s.EkranKarti.ToString();
        halkaRam.Deger = s.RamPuani;
        halkaRam.AltYazi = s.Ram.ToString();
        halkaToplam.Deger = s.ToplamPuan;
        halkaToplam.AltYazi = s.Seviye;

        lblSeviye.Text = $"{s.Seviye} ({s.ToplamPuan}/100)";
        lblSeviye.Appearance.ForeColor = PuanHalkasi.PuanRengi(s.ToplamPuan);
        lblSeviye.Appearance.Options.UseForeColor = true;

        bool dengeli = s.Darbogaz == DarbogazDurumu.Dengeli;
        lblDarbogaz.Text = (dengeli ? "✔ " : "⚠ ") + s.DarbogazNotu;
        lblDarbogaz.Appearance.ForeColor = dengeli ? GridGorunum.Yesil : GridGorunum.Turuncu;
        lblDarbogaz.Appearance.Options.UseForeColor = true;

        // Kullanım uygunluğu: ✔ uygun, ~ kısmen, ✖ uygun değil (renkli)
        lblKullanim.Text = "<b>Bu sistemle neler yapılır?</b><br>" + string.Join("<br>", s.Kullanimlar.Select(k => k.Durum switch
        {
            Uygunluk.Uygun => $"<color=46,160,67>✔</color>  {k.Kullanim}",
            Uygunluk.Kismen => $"<color=245,124,0>◐</color>  {k.Kullanim} <color=150,150,150>(orta ayarlarda)</color>",
            _ => $"<color=229,57,53>✖</color>  {k.Kullanim}"
        })) + "<br>";

        lblParcalar.Text =
            $"<b>Seçilen parçalar</b><br>" +
            $"İşlemci: {s.Islemci} <color=150,150,150>({s.Islemci.TeknikOzet()})</color>  <b>{s.Islemci.Fiyat:c0}</b><br>" +
            $"Ekran kartı: {s.EkranKarti} <color=150,150,150>({s.EkranKarti.TeknikOzet()})</color>  <b>{s.EkranKarti.Fiyat:c0}</b><br>" +
            $"RAM: {s.Ram} <color=150,150,150>({s.Ram.TeknikOzet()})</color>  <b>{s.Ram.Fiyat:c0}</b>";

        lblFiyat.Text = $"Üç parçanın toplam fiyatı: {s.ToplamFiyat:c0}";

        lblUyarilar.Text = s.Uyarilar.Count == 0
            ? string.Empty
            : string.Join(Environment.NewLine, s.Uyarilar.Select(u => "⚠ " + u));
    }

    private async void btnYapayZeka_Click(object? sender, EventArgs e)
    {
        // Analiz yapılmadıysa ya da seçim değiştiyse önce analiz yapılır
        if (_sonuc is null || SecimDegistiMi())
        {
            if (!AnalizYap())
                return;
        }

        Mesgul(true);
        memoYorum.Text = "Yapay zeka sistemi değerlendiriyor, lütfen bekleyin...";
        try
        {
            var asistan = new YapayZekaAsistani();
            string yorum = await asistan.SistemYorumlaAsync(_sonuc!);
            _yapayZekaYorumu = Metinler.YapayZekaMetni(yorum);
            memoYorum.Text = _yapayZekaYorumu;
        }
        catch (Exception ex)
        {
            memoYorum.Text = "Yapay zeka yorumu alınamadı.";
            Mesaj.Hata(ex);
        }
        finally
        {
            Mesgul(false);
        }
    }

    private bool SecimDegistiMi()
        => _sonuc is null
           || !Equals(lkpIslemci.EditValue, _sonuc.Islemci.Id)
           || !Equals(lkpEkranKarti.EditValue, _sonuc.EkranKarti.Id)
           || !Equals(lkpRam.EditValue, _sonuc.Ram.Id);

    private void btnKaydet_Click(object? sender, EventArgs e)
    {
        if (_sonuc is null || SecimDegistiMi())
        {
            Mesaj.Uyari("Kaydetmeden önce seçili parçalar için analiz yapın.");
            return;
        }

        if (Mesaj.Calistir(() => _performansServis.Kaydet(_sonuc, _yapayZekaYorumu)))
        {
            Bildirim.Goster("Analiz kaydedildi",
                _yapayZekaYorumu is null ? "Sistem analizi kaydedildi." : "Analiz ve yapay zeka yorumu kaydedildi.");
        }
    }

    private void Mesgul(bool mesgul)
    {
        prgYapayZeka.Visible = mesgul;
        btnYapayZeka.Enabled = !mesgul;
        btnAnaliz.Enabled = !mesgul;
        btnKaydet.Enabled = !mesgul;
        UseWaitCursor = mesgul;
    }
}
