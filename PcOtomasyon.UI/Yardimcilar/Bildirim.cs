using DevExpress.XtraBars.Alerter;

namespace PcOtomasyon.UI;

/// <summary>
/// İşlem başarılı olduğunda ekranın sağ altında birkaç saniye görünüp kaybolan bildirim.
/// Kullanıcıyı mesaj kutusuyla durdurmadan bilgi verir.
/// </summary>
internal static class Bildirim
{
    private static readonly AlertControl Uyarici = new()
    {
        AutoFormDelay = 3500,
        FormLocation = AlertFormLocation.BottomRight,
        ShowPinButton = false
    };

    public static void Goster(string baslik, string metin)
    {
        // Bildirim en üstteki ana pencereye bağlanır
        var sahip = Application.OpenForms.OfType<AnaForm>().FirstOrDefault()
                    ?? Form.ActiveForm;
        if (sahip is null)
            return;

        try
        {
            Uyarici.Show(sahip, baslik, metin);
        }
        catch
        {
            // Bildirim gösterilemezse işlem yine de tamamlanmıştır, sessizce geçilir
        }
    }
}
