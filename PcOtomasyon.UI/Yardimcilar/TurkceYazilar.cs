using DevExpress.XtraEditors.Controls;
using DevExpress.XtraGrid.Localization;

namespace PcOtomasyon.UI;

/// <summary>DevExpress mesaj kutularındaki İngilizce düğme yazılarını Türkçeleştirir.</summary>
internal class TurkceEditorYazilari : Localizer
{
    public override string GetLocalizedString(StringId id) => id switch
    {
        StringId.XtraMessageBoxOkButtonText => "Tamam",
        StringId.XtraMessageBoxCancelButtonText => "İptal",
        StringId.XtraMessageBoxYesButtonText => "Evet",
        StringId.XtraMessageBoxNoButtonText => "Hayır",
        _ => base.GetLocalizedString(id)
    };
}

/// <summary>Grid'in arama ve gruplama yazılarını Türkçeleştirir.</summary>
internal class TurkceGridYazilari : GridLocalizer
{
    public override string GetLocalizedString(GridStringId id) => id switch
    {
        GridStringId.FindControlFindButton => "Bul",
        GridStringId.FindControlClearButton => "Temizle",
        GridStringId.GridGroupPanelText => "Gruplamak için bir sütun başlığını buraya sürükleyin",
        _ => base.GetLocalizedString(id)
    };
}
