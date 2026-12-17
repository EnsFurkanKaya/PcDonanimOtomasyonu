using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using DevExpress.XtraGrid.Localization;
using DevExpress.XtraSplashScreen;
using PcOtomasyon.DataAccess;

namespace PcOtomasyon.UI;

internal static class Program
{
    [STAThread]
    static void Main()
    {
        ApplicationConfiguration.Initialize();

        // Yakalanmayan hatalar program çökmeden kullanıcıya mesaj olarak gösterilir
        Application.SetUnhandledExceptionMode(UnhandledExceptionMode.CatchException);
        Application.ThreadException += (s, e) => Mesaj.Hata(e.Exception);

        // Tüm uygulamada daha büyük ve okunaklı yazı tipi
        WindowsFormsSettings.DefaultFont = new Font("Segoe UI", 9.75F);

        // Kayıtlı tema (yoksa varsayılan) ve Türkçe düğme yazıları
        TemaAyarlari.Uygula();
        Localizer.Active = new TurkceEditorYazilari();
        GridLocalizer.Active = new TurkceGridYazilari();

        AcilisEkraniniGoster();
        try
        {
            // Eksik migration'ları uygular, veritabanı boşsa örnek verileri ekler
            VeritabaniHazirlayici.Hazirla();
        }
        catch (Exception ex)
        {
            SplashScreenManager.CloseForm(false);
            XtraMessageBox.Show(
                "Veritabanına bağlanılamadı. appsettings.json dosyasındaki bağlantı dizesini kontrol edin.\n\n" +
                "Ayrıntı: " + (ex.InnerException?.Message ?? ex.Message),
                "Veritabanı Hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
            return;
        }

        SplashScreenManager.CloseForm(false);

        // Giriş yapılmadan ana ekran açılmaz
        using (var giris = new GirisForm())
        {
            if (giris.ShowDialog() != DialogResult.OK)
                return;
        }

        // Ekranlar arka planda hazırlanırken açılış ekranı tekrar gösterilir
        AcilisEkraniniGoster("Ekranlar hazırlanıyor...");
        var anaForm = new AnaForm();
        anaForm.Shown += (s, e) => SplashScreenManager.CloseForm(false);
        Application.Run(anaForm);
    }

    /// <summary>Uzun işlemler sırasında gösterilen Fluent açılış ekranı.</summary>
    private static void AcilisEkraniniGoster(string altYazi = "Veritabanı hazırlanıyor...")
    {
        var secenekler = new FluentSplashScreenOptions
        {
            Title = "PC Donanım Otomasyonu",
            Subtitle = "Yapay Zeka Destekli Satış ve Performans Yönetimi",
            RightFooter = altYazi,
            LeftFooter = $"Dönem Projesi • {DateTime.Now.Year}",
            LoadingIndicatorType = FluentLoadingIndicatorType.Dots,
            OpacityColor = Color.FromArgb(30, 60, 120),
            Opacity = 160
        };
        secenekler.LogoImageOptions.SvgImage = Ikonlar.Urunler;

        SplashScreenManager.ShowFluentSplashScreen(secenekler, useFadeIn: true, useFadeOut: true);
    }
}
