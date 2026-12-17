using DevExpress.Utils;
using DevExpress.XtraEditors;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Columns;
using DevExpress.XtraGrid.Views.Grid;
using PcOtomasyon.Business;
using PcOtomasyon.Entities;

namespace PcOtomasyon.UI;

/// <summary>
/// Kullanıcı yönetimi (sadece yönetici). Personel ekleme, düzenleme, şifre değiştirme,
/// hesabı pasif yapma ve silme. Ekran kodla kurulur.
/// </summary>
public class KullaniciListeForm : XtraForm
{
    private readonly KullaniciServis _servis = new();
    private readonly PanelControl _pnlUst = new() { Dock = DockStyle.Top, Height = 56 };
    private readonly SimpleButton _btnEkle = Dugme("Yeni Kullanıcı", "Add");
    private readonly SimpleButton _btnDuzenle = Dugme("Düzenle / Şifre", "Edit");
    private readonly SimpleButton _btnAktiflik = Dugme("Pasif Yap", "Cancel");
    private readonly SimpleButton _btnSil = Dugme("Sil", "Delete");
    private readonly SimpleButton _btnYenile = Dugme("Yenile", "Refresh");
    private readonly LabelControl _lblBilgi = new()
    {
        AllowHtmlString = true, AutoSizeMode = LabelAutoSizeMode.Vertical, Dock = DockStyle.Bottom,
        Padding = new Padding(10, 8, 10, 8)
    };
    private readonly GridControl _grid = new() { Dock = DockStyle.Fill };
    private readonly GridView _view = new();

    public KullaniciListeForm()
    {
        Text = "Kullanıcılar";
        Kur();
        Load += (s, e) => Yukle();
    }

    private static SimpleButton Dugme(string yazi, string ikon)
    {
        var dugme = new SimpleButton { Text = yazi, Height = 34 };
        dugme.ImageOptions.ImageUri.Uri = ikon;
        return dugme;
    }

    private void Kur()
    {
        int x = 10;
        foreach (var dugme in new[] { _btnEkle, _btnDuzenle, _btnAktiflik, _btnSil, _btnYenile })
        {
            dugme.Width = TextRenderer.MeasureText("Aktif Yap  Pasif", AppearanceObject.DefaultFont).Width + 50;
            dugme.Location = new Point(x, 11);
            _pnlUst.Controls.Add(dugme);
            x += dugme.Width + 6;
        }
        _btnEkle.Click += (s, e) => Duzenle(null);
        _btnDuzenle.Click += (s, e) => { if (Secili() is { } k) Duzenle(k); };
        _btnAktiflik.Click += (s, e) => AktiflikDegistir();
        _btnSil.Click += (s, e) => Sil();
        _btnYenile.Click += (s, e) => Yukle();

        _lblBilgi.Appearance.Font = new Font(AppearanceObject.DefaultFont.FontFamily, 9.5f);
        _lblBilgi.Appearance.Options.UseFont = true;
        _lblBilgi.Text =
            "<b>Yönetici:</b> tüm ekranlar ve işlemler.   " +
            "<b>Satış personeli:</b> satış yapar, müşteri ekler ve düzenler; ürün, stok, kategori/marka değiştiremez, satış iptal edemez, müşteri silemez.<br>" +
            "<color=150,150,150>Giriş ekranından kayıt olanlar \"Onay bekliyor\" olarak gelir, \"Onayla\" ile girişe açılır. " +
            "Şifreler veritabanında açık olarak değil, PBKDF2 ile özetlenmiş (hash) olarak saklanır.</color>";

        TabloyuKur();

        Controls.Add(_grid);
        Controls.Add(_lblBilgi);
        Controls.Add(_pnlUst);
    }

    private void TabloyuKur()
    {
        _grid.MainView = _view;
        _grid.ViewCollection.Add(_view);
        GridYardimci.Ayarla(_view);
        _view.OptionsView.ShowGroupPanel = false;
        _view.OptionsView.ShowAutoFilterRow = false;

        GridColumn Sutun(string alan, string baslik, int genislik)
        {
            var sutun = _view.Columns.AddVisible(alan, baslik);
            sutun.Width = genislik;
            return sutun;
        }

        var colAdSoyad = Sutun(nameof(Kullanici.AdSoyad), "Ad Soyad", 220);
        Sutun(nameof(Kullanici.KullaniciAdi), "Kullanıcı Adı", 160);
        var colRol = Sutun("RolRozeti", "Rol", 150);
        colRol.UnboundDataType = typeof(string);
        var colDurum = Sutun("DurumRozeti", "Durum", 130);
        colDurum.UnboundDataType = typeof(string);
        var colSonGiris = Sutun(nameof(Kullanici.SonGiris), "Son Giriş", 170);
        colSonGiris.DisplayFormat.FormatType = FormatType.DateTime;
        colSonGiris.DisplayFormat.FormatString = "dd.MM.yyyy HH:mm";
        var colKayit = Sutun(nameof(Kullanici.OlusturmaTarihi), "Kayıt Tarihi", 130);
        colKayit.DisplayFormat.FormatType = FormatType.DateTime;
        colKayit.DisplayFormat.FormatString = "dd.MM.yyyy";

        GridGorunum.Rozet(_view, colRol, satir => satir is Kullanici k
            ? (k.RolAdi, k.Rol == KullaniciRolu.Yonetici ? GridGorunum.Mor : GridGorunum.Mavi)
            : null);
        GridGorunum.Rozet(_view, colDurum, satir => satir switch
        {
            Kullanici { Aktif: true } => ("Aktif", GridGorunum.Yesil),
            Kullanici k when KullaniciServis.OnayBekliyor(k) => ("Onay bekliyor", GridGorunum.Turuncu),
            Kullanici => ("Pasif", GridGorunum.Gri),
            _ => null
        });
        GridGorunum.BosMesaj(_view, "Kayıtlı kullanıcı yok");

        // Giriş yapan kişi "(siz)" olarak işaretlenir, hiç giriş yapmamışlar belirtilir
        _view.CustomColumnDisplayText += (s, e) =>
        {
            if (_grid.DataSource is not List<Kullanici> liste || e.ListSourceRowIndex < 0 || e.ListSourceRowIndex >= liste.Count)
                return;
            var k = liste[e.ListSourceRowIndex];
            if (e.Column == colAdSoyad && k.Id == Oturum.Aktif?.Id)
                e.DisplayText = $"{k.AdSoyad}  (siz)";
            else if (e.Column == colSonGiris && k.SonGiris is null)
                e.DisplayText = "Hiç giriş yapmadı";
        };
        _view.RowStyle += (s, e) =>
        {
            if (e.RowHandle >= 0 && _view.GetRow(e.RowHandle) is Kullanici { Aktif: false })
            {
                e.Appearance.ForeColor = Color.FromArgb(150, 150, 150);
                e.HighPriority = true;
            }
        };
        _view.FocusedRowChanged += (s, e) => DugmeleriGuncelle();
        _view.DoubleClick += (s, e) =>
        {
            var bilgi = _view.CalcHitInfo(_grid.PointToClient(MousePosition));
            if (bilgi.InRow && Secili() is { } k)
                Duzenle(k);
        };
    }

    private Kullanici? Secili() => _view.GetFocusedRow() as Kullanici;

    private void Yukle()
    {
        int? seciliId = Secili()?.Id;
        Mesaj.Calistir(() =>
        {
            var liste = _servis.GetirHepsi();
            _grid.DataSource = liste;
            if (seciliId is { } id && liste.FindIndex(k => k.Id == id) is var sira and >= 0)
                _view.FocusedRowHandle = _view.GetRowHandle(sira);
        });
        DugmeleriGuncelle();
    }

    private void DugmeleriGuncelle()
    {
        var k = Secili();
        bool kendisi = k is not null && k.Id == Oturum.Aktif?.Id;
        _btnDuzenle.Enabled = k is not null;
        _btnAktiflik.Enabled = k is not null && !kendisi;
        _btnSil.Enabled = k is not null && !kendisi;
        _btnAktiflik.Text = k is null || k.Aktif ? "Pasif Yap"
                          : KullaniciServis.OnayBekliyor(k) ? "Onayla" : "Aktif Yap";
        _btnAktiflik.ImageOptions.ImageUri.Uri = k is { Aktif: false } ? "Apply" : "Cancel";
    }

    private void Duzenle(Kullanici? kullanici)
    {
        using var form = new KullaniciDuzenleForm(kullanici);
        if (form.ShowDialog(TopLevelControl ?? this) != DialogResult.OK)
            return;
        Yukle();
        Bildirim.Goster(kullanici is null ? "Kullanıcı eklendi" : "Kullanıcı güncellendi", form.KaydedilenAd);
    }

    private void AktiflikDegistir()
    {
        if (Secili() is not { } k)
            return;
        string islem = k.Aktif ? "pasif yapılsın"
                     : KullaniciServis.OnayBekliyor(k) ? "onaylanıp girişe açılsın" : "tekrar aktif yapılsın";
        if (!Mesaj.Onay($"{k.AdSoyad} ({k.KullaniciAdi}) hesabı {islem} mı?"))
            return;
        bool onay = KullaniciServis.OnayBekliyor(k);
        if (Mesaj.Calistir(() => _servis.AktiflikDegistir(k.Id)))
        {
            Yukle();
            if (onay)
                Bildirim.Goster("Hesap onaylandı", $"{k.AdSoyad} artık giriş yapabilir.");
        }
    }

    private void Sil()
    {
        if (Secili() is not { } k)
            return;
        if (!Mesaj.Onay($"{k.AdSoyad} ({k.KullaniciAdi}) kalıcı olarak silinsin mi?\n\nSadece hesabı kapatmak için \"Pasif Yap\" kullanabilirsiniz."))
            return;
        if (Mesaj.Calistir(() => _servis.Sil(k.Id)))
            Yukle();
    }
}
