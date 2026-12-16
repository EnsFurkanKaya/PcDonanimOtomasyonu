using DevExpress.XtraEditors;
using PcOtomasyon.Business;
using PcOtomasyon.Entities;

namespace PcOtomasyon.UI;

/// <summary>
/// Kullanıcıya gösterilen tüm mesajlar buradan geçer; böylece her formda
/// aynı görünüm ve aynı hata yönetimi kullanılır.
/// </summary>
internal static class Mesaj
{
    public static void Bilgi(string mesaj)
        => XtraMessageBox.Show(mesaj, "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);

    public static void Uyari(string mesaj)
        => XtraMessageBox.Show(mesaj, "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);

    public static bool Onay(string mesaj)
        => XtraMessageBox.Show(mesaj, "Onay", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes;

    /// <summary>
    /// Kullanıcının düzeltebileceği hatalar (doğrulama, iş kuralı) uyarı olarak,
    /// beklenmeyen hatalar ise hata mesajı olarak gösterilir.
    /// </summary>
    public static void Hata(Exception ex)
    {
        if (ex is AggregateException { InnerException: { } ic })
            ex = ic;

        switch (ex)
        {
            case DogrulamaException:
            case IsKuraliException:
                Uyari(ex.Message);
                break;
            default:
                XtraMessageBox.Show(
                    "Beklenmeyen bir hata oluştu:\n\n" + (ex.InnerException?.Message ?? ex.Message),
                    "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                break;
        }
    }

    /// <summary>Verilen işlemi çalıştırır, hata olursa mesaj gösterir. Başarılıysa true döner.</summary>
    public static bool Calistir(Action islem)
    {
        try
        {
            islem();
            return true;
        }
        catch (Exception ex)
        {
            Hata(ex);
            return false;
        }
    }
}
