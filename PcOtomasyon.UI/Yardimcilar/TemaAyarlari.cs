using System.IO;
using System.Text.Json;
using DevExpress.LookAndFeel;

namespace PcOtomasyon.UI;

/// <summary>
/// Kullanıcının seçtiği tema ve renk paletini hatırlar.
/// Ayar, kullanıcının AppData klasöründe küçük bir JSON dosyasında tutulur.
/// </summary>
internal static class TemaAyarlari
{
    private const string VarsayilanTema = "WXI";

    private static readonly string DosyaYolu = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
        "PcOtomasyon", "tema.json");

    private record Ayar(string Tema, string? Palet);

    /// <summary>Kayıtlı tema varsa uygular, yoksa varsayılan temayı kullanır.</summary>
    public static void Uygula()
    {
        try
        {
            if (File.Exists(DosyaYolu))
            {
                var ayar = JsonSerializer.Deserialize<Ayar>(File.ReadAllText(DosyaYolu));
                if (ayar is not null && !string.IsNullOrWhiteSpace(ayar.Tema))
                {
                    UserLookAndFeel.Default.SetSkinStyle(ayar.Tema, ayar.Palet ?? string.Empty);
                    return;
                }
            }
        }
        catch
        {
            // Bozuk ayar dosyası programın açılmasını engellemesin
        }
        UserLookAndFeel.Default.SetSkinStyle(VarsayilanTema);
    }

    /// <summary>O anki tema ve paleti kaydeder (program kapanırken çağrılır).</summary>
    public static void Kaydet()
    {
        try
        {
            var ayar = new Ayar(UserLookAndFeel.Default.ActiveSkinName,
                                UserLookAndFeel.Default.ActiveSvgPaletteName);
            Directory.CreateDirectory(Path.GetDirectoryName(DosyaYolu)!);
            File.WriteAllText(DosyaYolu, JsonSerializer.Serialize(ayar));
        }
        catch
        {
            // Ayar kaydedilemezse sadece bir sonraki açılışta varsayılan tema gelir
        }
    }
}
