using System.Drawing.Drawing2D;
using DevExpress.Utils.Drawing;
using DevExpress.XtraGrid.Columns;
using DevExpress.XtraGrid.Views.Grid;
using PcOtomasyon.Entities;

namespace PcOtomasyon.UI;

/// <summary>
/// Tablolara modern görünüm katan yardımcılar: renkli "hap" rozetler,
/// boş tablo mesajları ve kritik stok renkleri. Açık ve koyu temada aynı şekilde okunur.
/// </summary>
internal static class GridGorunum
{
    public static readonly Color Kirmizi = Color.FromArgb(229, 57, 53);
    public static readonly Color Turuncu = Color.FromArgb(245, 124, 0);
    public static readonly Color Yesil = Color.FromArgb(46, 160, 67);
    public static readonly Color Mavi = Color.FromArgb(30, 136, 229);
    public static readonly Color Mor = Color.FromArgb(142, 36, 170);
    public static readonly Color Camgobegi = Color.FromArgb(0, 137, 123);
    public static readonly Color Gri = Color.FromArgb(120, 144, 156);

    /// <summary>Kritik stoktaki satırların yazı rengi (her iki temada okunur).</summary>
    public static readonly Color KritikYazi = Color.FromArgb(229, 83, 83);

    /// <summary>
    /// Sütundaki değeri renkli, yuvarlak köşeli bir rozet olarak çizer.
    /// secici, satır nesnesine bakarak rozetin metnini ve rengini döndürür (null ise normal çizilir).
    /// </summary>
    public static void Rozet(GridView view, GridColumn sutun, Func<object, (string Metin, Color Renk)?> secici)
    {
        Font? kalinYazi = null;

        view.CustomDrawCell += (s, e) =>
        {
            if (e.Column != sutun || e.RowHandle < 0 || e.Cache.Graphics is null)
                return;
            if (view.GetRow(e.RowHandle) is not { } satir || secici(satir) is not { } rozet)
                return;

            var temelYazi = e.Appearance.GetFont();
            if (kalinYazi is null || kalinYazi.Size != temelYazi.Size)
                kalinYazi = new Font(temelYazi, FontStyle.Bold);

            // Hücre zeminini (seçili satır rengi dahil) normal şekilde çiz
            e.Appearance.DrawBackground(e.Cache, e.Bounds);

            var yaziBoyutu = e.Cache.CalcTextSize(rozet.Metin, kalinYazi);
            int yukseklik = Math.Min(e.Bounds.Height - 6, (int)yaziBoyutu.Height + 6);
            int genislik = Math.Min(e.Bounds.Width - 6, (int)yaziBoyutu.Width + 18);
            var alan = new Rectangle(
                e.Bounds.X + (e.Bounds.Width - genislik) / 2,
                e.Bounds.Y + (e.Bounds.Height - yukseklik) / 2,
                genislik, yukseklik);

            var g = e.Cache.Graphics;
            var eskiMod = g.SmoothingMode;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            using (var yol = YuvarlakDikdortgen(alan, yukseklik / 2))
            using (var firca = new SolidBrush(rozet.Renk))
                g.FillPath(firca, yol);
            g.SmoothingMode = eskiMod;

            using var yaziFircasi = new SolidBrush(Color.White);
            using var bicim = new StringFormat
            {
                Alignment = StringAlignment.Center,
                LineAlignment = StringAlignment.Center
            };
            e.Cache.DrawString(rozet.Metin, kalinYazi, yaziFircasi, alan, bicim);
            e.Handled = true;
        };
    }

    /// <summary>Stok miktarına göre kırmızı / turuncu / yeşil rozet.</summary>
    public static void StokRozeti(GridView view, GridColumn stokSutunu)
        => Rozet(view, stokSutunu, satir => satir is Urun u ? (u.StokMiktari.ToString(), StokRengi(u)) : null);

    public static Color StokRengi(Urun urun)
    {
        if (urun.KritikStoktaMi)
            return Kirmizi;
        if (urun.StokMiktari <= urun.KritikStok * 2 + 2)
            return Turuncu;
        return Yesil;
    }

    /// <summary>Ürün türüne göre renkli rozet (İşlemci, Ekran Kartı, RAM, Genel).</summary>
    public static void TurRozeti(GridView view, GridColumn turSutunu)
        => Rozet(view, turSutunu, satir => satir switch
        {
            Islemci u => (u.UrunTipiAdi, Mavi),
            EkranKarti u => (u.UrunTipiAdi, Mor),
            Ram u => (u.UrunTipiAdi, Camgobegi),
            Urun u => (u.UrunTipiAdi, Gri),
            _ => null
        });

    /// <summary>Kritik stoktaki satırların yazısını yumuşak kırmızı yapar (zemin boyanmaz).</summary>
    public static void KritikSatirlariVurgula(GridView view)
    {
        view.RowStyle += (s, e) =>
        {
            if (e.RowHandle >= 0 && view.GetRow(e.RowHandle) is Urun { KritikStoktaMi: true })
            {
                e.Appearance.ForeColor = KritikYazi;
                e.HighPriority = true;
            }
        };
    }

    /// <summary>Tablo boşken ortasında yol gösteren bir mesaj yazar.</summary>
    public static void BosMesaj(GridView view, string mesaj)
    {
        Font? yazi = null;
        view.CustomDrawEmptyForeground += (s, e) =>
        {
            if (view.RowCount > 0)
                return;
            yazi ??= new Font(view.Appearance.Row.GetFont().FontFamily, 11f);
            using var firca = new SolidBrush(Color.FromArgb(150, 150, 150));
            using var bicim = new StringFormat
            {
                Alignment = StringAlignment.Center,
                LineAlignment = StringAlignment.Center
            };
            e.Cache.DrawString(mesaj, yazi, firca, e.Bounds, bicim);
        };
    }

    private static GraphicsPath YuvarlakDikdortgen(Rectangle r, int yaricap)
    {
        int cap = Math.Max(1, Math.Min(yaricap * 2, Math.Min(r.Width, r.Height)));
        var yol = new GraphicsPath();
        yol.AddArc(r.X, r.Y, cap, cap, 180, 90);
        yol.AddArc(r.Right - cap, r.Y, cap, cap, 270, 90);
        yol.AddArc(r.Right - cap, r.Bottom - cap, cap, cap, 0, 90);
        yol.AddArc(r.X, r.Bottom - cap, cap, cap, 90, 90);
        yol.CloseFigure();
        return yol;
    }
}
