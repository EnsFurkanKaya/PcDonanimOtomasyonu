using PcOtomasyon.Entities;

namespace PcOtomasyon.UI;

/// <summary>Enum değerlerinin ekranda gösterilecek Türkçe karşılıkları.</summary>
internal static class Metinler
{
    public static string OdemeTipiAdi(OdemeTipi tip) => tip switch
    {
        OdemeTipi.Nakit => "Nakit",
        OdemeTipi.KrediKarti => "Kredi Kartı",
        OdemeTipi.Havale => "Havale",
        _ => tip.ToString()
    };

    /// <summary>
    /// Yapay zekanın cevabındaki Markdown işaretlerini (**kalın**, # başlık, * madde)
    /// düz metin kutusunda düzgün görünecek hale getirir.
    /// </summary>
    public static string YapayZekaMetni(string metin)
    {
        var satirlar = metin.Replace("\r\n", "\n").Split('\n').Select(satir =>
        {
            string temiz = satir.Replace("**", "").Replace("__", "");
            string bas = temiz.TrimStart();
            if (bas.StartsWith("* ") || bas.StartsWith("- "))
                return "• " + bas[2..];
            if (bas.StartsWith('#'))
                return bas.TrimStart('#', ' ').ToUpper(new System.Globalization.CultureInfo("tr-TR"));
            return temiz;
        });
        return string.Join(Environment.NewLine, satirlar).Trim();
    }
}
