using DevExpress.Utils;
using DevExpress.XtraEditors;
using PcOtomasyon.Business;

namespace PcOtomasyon.UI;

/// <summary>
/// Yapay zeka asistanı ekranı:
/// 1) PC Toplama: bütçe ve kullanım amacına göre stoktaki ürünlerden sistem önerir.
/// 2) Soru-cevap: donanımla ilgili serbest soru sorulur.
/// Cevaplar sohbet geçmişi gibi alt alta eklenir.
/// </summary>
public partial class PcAsistaniForm : XtraForm
{
    public PcAsistaniForm()
    {
        InitializeComponent();

        spnButce.Properties.MinValue = 5_000;
        spnButce.Properties.MaxValue = 1_000_000;
        spnButce.Properties.Increment = 5_000;
        spnButce.Properties.IsFloatValue = false;
        spnButce.Properties.DisplayFormat.FormatType = FormatType.Numeric;
        spnButce.Properties.DisplayFormat.FormatString = "n0";

        // Hazır seçenekler var ama kullanıcı kendi amacını da yazabilir
        cmbAmac.Properties.Items.AddRange(new[]
        {
            "Oyun (1080p, yüksek ayarlar)",
            "Oyun (1440p, yüksek yenileme hızı)",
            "Oyun ve yayın (Twitch/YouTube)",
            "Yazılım geliştirme",
            "Video düzenleme ve 3D render",
            "Ofis ve günlük kullanım",
            "Yapay zeka / makine öğrenmesi denemeleri"
        });
        cmbAmac.SelectedIndex = 0;

        txtSoru.Properties.NullValuePrompt = "Örnek: RTX 5070 mi RX 9070 mı daha mantıklı? (Enter ile gönder)";
        txtSoru.Properties.MaxLength = 500;

        HazirSorulariEkle();

        memoCevap.Text = "Merhaba! Bütçeni ve kullanım amacını seçip \"Sistem Öner\" düğmesine basarak " +
                         "mağazadaki ürünlerden sistem önerisi alabilir ya da aşağıya donanımla ilgili " +
                         "bir soru yazabilirsin.";
    }

    private static readonly string[] HazirSorular =
    {
        "RTX 5070 mi RX 9070 mı daha mantıklı?",
        "Oyun için 16 GB RAM yeterli mi, 32 GB mı almalıyım?",
        "AM5 ile LGA1700 platformu arasındaki fark nedir?",
        "X3D işlemciler oyunlarda neden daha iyi?",
        "DDR4'ten DDR5'e geçmeye değer mi?",
        "Yayın yapmak için hangi işlemci uygun?",
        "Güç kaynağı seçerken nelere dikkat etmeliyim?",
        "Hava soğutma mı sıvı soğutma mı?",
        "1440p monitör için hangi ekran kartı yeterli?",
        "NVMe SSD ile SATA SSD arasında fark hissedilir mi?"
    };

    /// <summary>Soldaki panele hazır soru düğmeleri ekler; tıklanan soru doğrudan sorulur.</summary>
    private void HazirSorulariEkle()
    {
        // Dock=Top kontroller ters sırada dizildiği için liste sondan eklenir
        foreach (string soru in Enumerable.Reverse(HazirSorular))
        {
            var dugme = new SimpleButton
            {
                Text = soru,
                Dock = DockStyle.Top,
                Height = 46
            };
            dugme.Appearance.TextOptions.WordWrap = WordWrap.Wrap;
            dugme.Appearance.TextOptions.HAlignment = HorzAlignment.Near;
            dugme.Appearance.Options.UseTextOptions = true;
            dugme.Click += async (s, e) =>
            {
                txtSoru.Text = soru;
                await SoruGonder();
            };
            grpOrnekler.Controls.Add(dugme);
        }
    }

    private async void btnOneri_Click(object? sender, EventArgs e)
    {
        decimal butce = spnButce.Value;
        string amac = cmbAmac.Text;
        await YapayZekayaSor($"PC önerisi • Bütçe: {butce:c0} • Amaç: {amac}",
            asistan => asistan.PcToplamaOnerisiAsync(butce, amac));
    }

    private async void btnSor_Click(object? sender, EventArgs e) => await SoruGonder();

    private async void txtSoru_KeyDown(object? sender, KeyEventArgs e)
    {
        if (e.KeyCode != Keys.Enter)
            return;
        e.SuppressKeyPress = true;
        await SoruGonder();
    }

    private async Task SoruGonder()
    {
        string soru = txtSoru.Text.Trim();
        if (soru.Length == 0)
        {
            Mesaj.Uyari("Lütfen bir soru yazın.");
            return;
        }
        if (await YapayZekayaSor("Soru: " + soru, asistan => asistan.SoruSorAsync(soru)))
            txtSoru.Text = string.Empty;
    }

    private void btnTemizle_Click(object? sender, EventArgs e) => memoCevap.Text = string.Empty;

    /// <summary>İsteği gönderir, beklerken ekranı meşgul gösterir, cevabı sohbete ekler.</summary>
    private async Task<bool> YapayZekayaSor(string baslik, Func<YapayZekaAsistani, Task<string>> istek)
    {
        Mesgul(true);
        try
        {
            var asistan = new YapayZekaAsistani();
            string cevap = await istek(asistan);
            SohbeteEkle(baslik, Metinler.YapayZekaMetni(cevap));
            return true;
        }
        catch (Exception ex)
        {
            Mesaj.Hata(ex);
            return false;
        }
        finally
        {
            Mesgul(false);
        }
    }

    private void SohbeteEkle(string baslik, string cevap)
    {
        string cizgi = new string('─', 60);
        string ek = $"{cizgi}{Environment.NewLine}{DateTime.Now:HH:mm}  {baslik}{Environment.NewLine}{cizgi}" +
                    $"{Environment.NewLine}{cevap}{Environment.NewLine}{Environment.NewLine}";

        memoCevap.Text = string.IsNullOrWhiteSpace(memoCevap.Text) || memoCevap.Text.StartsWith("Merhaba!")
            ? ek
            : memoCevap.Text + ek;

        // En son cevaba kaydır
        memoCevap.SelectionStart = memoCevap.Text.Length;
        memoCevap.ScrollToCaret();
    }

    private void Mesgul(bool mesgul)
    {
        prgYapayZeka.Visible = mesgul;
        btnOneri.Enabled = !mesgul;
        btnSor.Enabled = !mesgul;
        txtSoru.Enabled = !mesgul;
        grpOrnekler.Enabled = !mesgul;
        UseWaitCursor = mesgul;
        grpCevap.Text = mesgul ? "Yapay zeka düşünüyor..." : "Yapay Zeka (Gemini) Cevapları";
    }
}
