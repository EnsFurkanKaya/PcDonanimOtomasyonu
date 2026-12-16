using System.ComponentModel;

namespace PcOtomasyon.UI;

/// <summary>
/// Gösterge panelindeki renkli özet kartı (başlık, büyük değer ve alt bilgi).
/// Tekrar kullanılabilir bir kontrol olarak yazıldı; panelde 4 tane kullanılıyor.
/// </summary>
public partial class OzetKart : UserControl
{
    public OzetKart()
    {
        InitializeComponent();
    }

    [Category("Kart"), DesignerSerializationVisibility(DesignerSerializationVisibility.Visible), Description("Kartın üstündeki küçük başlık.")]
    public string Baslik
    {
        get => lblBaslik.Text;
        set => lblBaslik.Text = value;
    }

    [Category("Kart"), DesignerSerializationVisibility(DesignerSerializationVisibility.Visible), Description("Kartta büyük yazılan değer.")]
    public string Deger
    {
        get => lblDeger.Text;
        set => lblDeger.Text = value;
    }

    [Category("Kart"), DesignerSerializationVisibility(DesignerSerializationVisibility.Visible), Description("Değerin altındaki açıklama.")]
    public string AltBilgi
    {
        get => lblAlt.Text;
        set => lblAlt.Text = value;
    }

    [Category("Kart"), DesignerSerializationVisibility(DesignerSerializationVisibility.Visible), Description("Kartın arka plan rengi.")]
    public Color Renk
    {
        get => BackColor;
        set => BackColor = value;
    }
}
