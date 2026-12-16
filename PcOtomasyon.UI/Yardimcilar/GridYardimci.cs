using System.Diagnostics;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Views.Grid;

namespace PcOtomasyon.UI;

/// <summary>Tüm listelerde ortak grid ayarları ve dışa aktarma.</summary>
internal static class GridYardimci
{
    public static void Ayarla(GridView view)
    {
        view.OptionsBehavior.Editable = false;
        view.OptionsBehavior.ReadOnly = true;
        view.OptionsFind.AlwaysVisible = true;
        view.OptionsFind.FindNullPrompt = "Aramak için yazın...";
        view.OptionsView.ShowAutoFilterRow = true;
        view.OptionsView.ShowGroupPanel = true;
        view.OptionsView.EnableAppearanceOddRow = true;
        view.OptionsSelection.EnableAppearanceFocusedCell = false;
        view.OptionsDetail.EnableMasterViewMode = false;
        view.OptionsView.ShowIndicator = false;
        view.RowHeight = 28;   // daha ferah satırlar
    }

    public static void ExcelAktar(GridControl grid, string dosyaAdi)
        => Aktar(grid, dosyaAdi, "Excel dosyası (*.xlsx)|*.xlsx", grid.ExportToXlsx);

    public static void PdfAktar(GridControl grid, string dosyaAdi)
        => Aktar(grid, dosyaAdi, "PDF dosyası (*.pdf)|*.pdf", grid.ExportToPdf);

    private static void Aktar(GridControl grid, string dosyaAdi, string filtre, Action<string> aktar)
    {
        using var dialog = new SaveFileDialog
        {
            Filter = filtre,
            FileName = $"{dosyaAdi}_{DateTime.Now:yyyyMMdd_HHmm}"
        };
        if (dialog.ShowDialog(grid.TopLevelControl ?? grid) != DialogResult.OK)
            return;

        Mesaj.Calistir(() =>
        {
            aktar(dialog.FileName);
            if (Mesaj.Onay("Dosya kaydedildi. Şimdi açmak ister misiniz?"))
                Process.Start(new ProcessStartInfo(dialog.FileName) { UseShellExecute = true });
        });
    }
}
