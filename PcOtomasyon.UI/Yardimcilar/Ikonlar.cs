using System.IO;
using System.Text;
using DevExpress.Utils.Svg;

namespace PcOtomasyon.UI;

/// <summary>
/// Menüde kullanılan SVG ikonlar. Ayrı dosya gerektirmemesi için kod içinde tutulur;
/// vektörel oldukları için her ekran ölçeğinde keskin görünürler.
/// </summary>
internal static class Ikonlar
{
    private const string Mavi = "#1E88E5", Yesil = "#43A047", Turuncu = "#FB8C00",
                         Kirmizi = "#E53935", Mor = "#8E24AA", Camgobegi = "#00ACC1", Gri = "#546E7A";

    public static SvgImage? AnaSayfa => Olustur(
        $"<path fill='{Mavi}' d='M16 3 L2 15 H6 V28 H13 V20 H19 V28 H26 V15 H30 Z'/>");

    public static SvgImage? Urunler => Olustur(
        $"<rect x='8' y='8' width='16' height='16' rx='2' fill='{Camgobegi}'/>" +
        "<rect x='12' y='12' width='8' height='8' rx='1' fill='#FFFFFF'/>" +
        $"<g fill='{Camgobegi}'>" +
        "<rect x='11' y='3' width='2' height='4'/><rect x='15' y='3' width='2' height='4'/><rect x='19' y='3' width='2' height='4'/>" +
        "<rect x='11' y='25' width='2' height='4'/><rect x='15' y='25' width='2' height='4'/><rect x='19' y='25' width='2' height='4'/>" +
        "<rect x='3' y='11' width='4' height='2'/><rect x='3' y='15' width='4' height='2'/><rect x='3' y='19' width='4' height='2'/>" +
        "<rect x='25' y='11' width='4' height='2'/><rect x='25' y='15' width='4' height='2'/><rect x='25' y='19' width='4' height='2'/></g>");

    public static SvgImage? KritikStok => Olustur(
        $"<path fill='{Kirmizi}' d='M16 3 L30 28 H2 Z'/>" +
        "<rect x='14.5' y='11' width='3' height='9' rx='1' fill='#FFFFFF'/>" +
        "<circle cx='16' cy='23.5' r='1.8' fill='#FFFFFF'/>");

    public static SvgImage? KategoriMarka => Olustur(
        $"<path fill='{Mor}' d='M3 4 H15 L29 18 L18 29 L3 14 Z'/>" +
        "<circle cx='9' cy='10' r='2.5' fill='#FFFFFF'/>");

    public static SvgImage? YeniSatis => Olustur(
        $"<path fill='{Yesil}' d='M2 5 H7 L9 9 H29 L25 20 H11 L12 22 H26 V25 H10 L5 8 H2 Z'/>" +
        $"<circle cx='12' cy='28' r='2.2' fill='{Yesil}'/><circle cx='24' cy='28' r='2.2' fill='{Yesil}'/>");

    public static SvgImage? SatisGecmisi => Olustur(
        $"<circle cx='16' cy='16' r='13' fill='{Turuncu}'/>" +
        "<rect x='14.8' y='7' width='2.4' height='10' rx='1' fill='#FFFFFF'/>" +
        "<rect x='15' y='15' width='8' height='2.4' rx='1' fill='#FFFFFF'/>");

    public static SvgImage? Musteriler => Olustur(
        $"<circle cx='16' cy='10' r='6' fill='{Mavi}'/>" +
        $"<path fill='{Mavi}' d='M4 29 C4 21 9 18 16 18 C23 18 28 21 28 29 Z'/>");

    public static SvgImage? SistemAnalizi => Olustur(
        $"<rect x='4' y='18' width='5' height='10' rx='1' fill='{Camgobegi}'/>" +
        $"<rect x='11.5' y='12' width='5' height='16' rx='1' fill='{Mavi}'/>" +
        $"<rect x='19' y='6' width='5' height='22' rx='1' fill='{Mor}'/>" +
        $"<rect x='2' y='29' width='28' height='1.6' fill='{Gri}'/>");

    public static SvgImage? YapayZeka => Olustur(
        $"<path fill='{Mor}' d='M14 2 L16.5 10.5 L25 13 L16.5 15.5 L14 24 L11.5 15.5 L3 13 L11.5 10.5 Z'/>" +
        $"<path fill='{Turuncu}' d='M24 18 L25.4 22.6 L30 24 L25.4 25.4 L24 30 L22.6 25.4 L18 24 L22.6 22.6 Z'/>");

    public static SvgImage? Yuzde => Olustur(
        $"<circle cx='16' cy='16' r='14' fill='{Turuncu}'/>" +
        "<circle cx='11' cy='11' r='3' fill='none' stroke='#FFFFFF' stroke-width='2.2'/>" +
        "<circle cx='21' cy='21' r='3' fill='none' stroke='#FFFFFF' stroke-width='2.2'/>" +
        "<path d='M22 9 L10 23' stroke='#FFFFFF' stroke-width='2.4' stroke-linecap='round'/>");

    public static SvgImage? Kullanicilar => Olustur(
        $"<circle cx='12' cy='10' r='5.5' fill='{Mor}'/>" +
        $"<path fill='{Mor}' d='M2 27 C2 20 6 17 12 17 C18 17 22 20 22 27 Z'/>" +
        $"<circle cx='23' cy='20' r='7' fill='{Turuncu}'/>" +
        "<circle cx='23' cy='18.4' r='2' fill='#FFFFFF'/>" +
        "<rect x='22' y='19.5' width='2' height='5' rx='0.8' fill='#FFFFFF'/>");

    private static SvgImage? Olustur(string icerik)
    {
        string svg = "<svg xmlns='http://www.w3.org/2000/svg' viewBox='0 0 32 32' width='32' height='32'>" +
                     icerik + "</svg>";
        try
        {
            using var akis = new MemoryStream(Encoding.UTF8.GetBytes(svg));
            return SvgImage.FromStream(akis);
        }
        catch
        {
            return null;   // ikon yüklenemezse menü ikonsuz çalışmaya devam eder
        }
    }
}
