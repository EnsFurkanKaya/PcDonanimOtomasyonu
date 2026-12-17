using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using PcOtomasyon.Business;
using PcOtomasyon.Entities;

namespace PcOtomasyon.UI;

/// <summary>Kullanıcı ekleme / düzenleme penceresi. Düzenlemede şifre boş bırakılırsa değişmez.</summary>
public class KullaniciDuzenleForm : XtraForm
{
    private readonly KullaniciServis _servis = new();
    private readonly Kullanici? _mevcut;

    private readonly TextEdit _txtAdSoyad = new();
    private readonly TextEdit _txtKullaniciAdi = new();
    private readonly RadioGroup _rgRol = new();
    private readonly CheckEdit _chkAktif = new() { Text = "Hesap aktif (giriş yapabilir)", Checked = true };
    private readonly TextEdit _txtSifre = new();
    private readonly TextEdit _txtSifreTekrar = new();
    private readonly SimpleButton _btnKaydet = new() { Text = "Kaydet" };
    private readonly SimpleButton _btnIptal = new() { Text = "Vazgeç", DialogResult = DialogResult.Cancel };

    public string KaydedilenAd { get; private set; } = string.Empty;

    public KullaniciDuzenleForm(Kullanici? mevcut)
    {
        _mevcut = mevcut;
        Text = mevcut is null ? "Yeni Kullanıcı" : $"Kullanıcı Düzenle - {mevcut.AdSoyad}";
        FormBorderStyle = FormBorderStyle.FixedDialog;
        StartPosition = FormStartPosition.CenterParent;
        MaximizeBox = MinimizeBox = false;
        ShowInTaskbar = false;
        AcceptButton = _btnKaydet;
        CancelButton = _btnIptal;

        Kur();
        if (mevcut is not null)
        {
            _txtAdSoyad.Text = mevcut.AdSoyad;
            _txtKullaniciAdi.Text = mevcut.KullaniciAdi;
            _rgRol.EditValue = mevcut.Rol;
            _chkAktif.Checked = mevcut.Aktif;
            // Kendi hesabının rolünü ve durumunu değiştiremez (kilitlenmeyi önler)
            bool kendisi = mevcut.Id == Oturum.Aktif?.Id;
            _rgRol.Enabled = !kendisi;
            _chkAktif.Enabled = !kendisi;
        }
        _btnKaydet.Click += (s, e) => Kaydet();
    }

    private int S(int deger) => (int)Math.Round(deger * DeviceDpi / 96f);

    private void Kur()
    {
        _rgRol.Properties.Items.AddRange(new[]
        {
            new RadioGroupItem(KullaniciRolu.Satici, "Satış Personeli"),
            new RadioGroupItem(KullaniciRolu.Yonetici, "Yönetici")
        });
        _rgRol.Properties.Columns = 2;
        _rgRol.EditValue = KullaniciRolu.Satici;

        foreach (var sifre in new[] { _txtSifre, _txtSifreTekrar })
            sifre.Properties.UseSystemPasswordChar = true;
        _txtSifre.Properties.NullValuePrompt = _mevcut is null ? "En az 6 karakter" : "Değiştirmeyecekseniz boş bırakın";
        _txtSifre.Properties.NullValuePromptShowForEmptyValue = true;
        _txtKullaniciAdi.Properties.NullValuePrompt = "ör. ayse.yilmaz";
        _txtKullaniciAdi.Properties.NullValuePromptShowForEmptyValue = true;

        var tablo = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 2,
            Padding = new Padding(S(16), S(16), S(16), S(8)),
            BackColor = Color.Transparent
        };
        tablo.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, S(130)));
        tablo.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));

        void Satir(string baslik, Control editor, int yukseklik = 40)
        {
            int sira = tablo.RowCount++;
            tablo.RowStyles.Add(new RowStyle(SizeType.Absolute, S(yukseklik)));
            var etiket = new LabelControl { Text = baslik, Anchor = AnchorStyles.Left };
            editor.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            tablo.Controls.Add(etiket, 0, sira);
            tablo.Controls.Add(editor, 1, sira);
        }

        Satir("Ad soyad", _txtAdSoyad);
        Satir("Kullanıcı adı", _txtKullaniciAdi);
        _rgRol.Height = S(32);
        Satir("Rol", _rgRol);
        Satir(string.Empty, _chkAktif);
        Satir(_mevcut is null ? "Şifre" : "Yeni şifre", _txtSifre);
        Satir("Şifre (tekrar)", _txtSifreTekrar);

        var alt = new PanelControl { Dock = DockStyle.Bottom, Height = S(56), Padding = new Padding(S(16), S(10), S(16), S(10)) };
        alt.BorderStyle = BorderStyles.NoBorder;
        _btnKaydet.Dock = DockStyle.Right;
        _btnKaydet.Width = S(120);
        _btnKaydet.ImageOptions.ImageUri.Uri = "Save";
        _btnIptal.Dock = DockStyle.Right;
        _btnIptal.Width = S(110);
        alt.Controls.Add(_btnIptal);
        alt.Controls.Add(new Panel { Dock = DockStyle.Right, Width = S(8), BackColor = Color.Transparent });
        alt.Controls.Add(_btnKaydet);

        Controls.Add(tablo);
        Controls.Add(alt);
        ClientSize = new Size(S(500), S(16 + 6 * 40 + 8 + 56 + 10));
    }

    private void Kaydet()
    {
        try
        {
            if (_txtSifre.Text != _txtSifreTekrar.Text)
                throw new IsKuraliException("Şifreler birbiriyle aynı değil.");

            var kullanici = new Kullanici
            {
                Id = _mevcut?.Id ?? 0,
                AdSoyad = _txtAdSoyad.Text,
                KullaniciAdi = _txtKullaniciAdi.Text,
                Rol = _rgRol.EditValue is KullaniciRolu rol ? rol : KullaniciRolu.Satici,
                Aktif = _chkAktif.Checked
            };

            if (_mevcut is null)
                _servis.Ekle(kullanici, _txtSifre.Text);
            else
                _servis.Guncelle(kullanici, _txtSifre.Text);

            KaydedilenAd = $"{kullanici.AdSoyad} ({kullanici.KullaniciAdi})";
            DialogResult = DialogResult.OK;
        }
        catch (Exception ex) when (ex is DogrulamaException or IsKuraliException)
        {
            Mesaj.Uyari(ex.Message);
        }
        catch (Exception ex)
        {
            Mesaj.Hata(ex);
        }
    }
}
