using DevExpress.XtraEditors;
using PcOtomasyon.Business;
using PcOtomasyon.Entities;

namespace PcOtomasyon.UI;

public partial class MusteriDuzenleForm : XtraForm
{
    private readonly MusteriServis _servis = new();
    private readonly int? _musteriId;
    private Musteri? _musteri;

    /// <summary>Kaydedilen müşterinin Id'si (satış ekranı yeni müşteriyi seçmek için kullanır).</summary>
    public int KaydedilenId { get; private set; }

    public MusteriDuzenleForm()
    {
        InitializeComponent();

        txtAd.Properties.MaxLength = 50;
        txtSoyad.Properties.MaxLength = 50;
        txtEposta.Properties.MaxLength = 100;
        memoAdres.Properties.MaxLength = 250;

        // Boşluk, tire ve parantez kullanılabilir; Musteri sınıfı bunları temizleyip doğrular
        txtTelefon.Properties.MaxLength = 20;
        txtTelefon.Properties.NullValuePrompt = "05xx xxx xx xx";
    }

    public MusteriDuzenleForm(int musteriId) : this()
    {
        _musteriId = musteriId;
    }

    private void MusteriDuzenleForm_Load(object? sender, EventArgs e)
    {
        if (_musteriId is null)
        {
            Text = "Yeni Müşteri";
            return;
        }

        bool yuklendi = Mesaj.Calistir(() =>
        {
            _musteri = _servis.GetirId(_musteriId.Value)
                       ?? throw new IsKuraliException("Müşteri bulunamadı. Silinmiş olabilir.");
            Text = "Müşteri Düzenle: " + _musteri.AdSoyad;
            txtAd.Text = _musteri.Ad;
            txtSoyad.Text = _musteri.Soyad;
            txtTelefon.Text = _musteri.Telefon;
            txtEposta.Text = _musteri.Eposta;
            memoAdres.Text = _musteri.Adres;
        });
        if (!yuklendi)
            BeginInvoke(new Action(Close));
    }

    private void btnKaydet_Click(object? sender, EventArgs e)
    {
        if (Mesaj.Calistir(Kaydet))
            DialogResult = DialogResult.OK;
    }

    private void Kaydet()
    {
        var musteri = _musteri ?? new Musteri();

        musteri.Ad = txtAd.Text;
        musteri.Soyad = txtSoyad.Text;
        musteri.Telefon = txtTelefon.Text;
        musteri.Eposta = txtEposta.Text;
        musteri.Adres = string.IsNullOrWhiteSpace(memoAdres.Text) ? null : memoAdres.Text.Trim();

        if (_musteri is null)
            _servis.Ekle(musteri);
        else
            _servis.Guncelle(musteri);

        KaydedilenId = musteri.Id;
    }
}
