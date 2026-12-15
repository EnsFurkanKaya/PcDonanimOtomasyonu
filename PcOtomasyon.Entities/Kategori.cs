namespace PcOtomasyon.Entities;

/// <summary>
/// Mağazanın ürünleri gruplama şekli (İşlemci, Ekran Kartı, Kasa, Monitör...).
/// </summary>
public class Kategori : BaseEntity
{
    private string _ad = string.Empty;

    public string Ad
    {
        get => _ad;
        set
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new DogrulamaException("Kategori adı boş olamaz.");
            if (value.Trim().Length > 50)
                throw new DogrulamaException("Kategori adı en fazla 50 karakter olabilir.");
            _ad = value.Trim();
        }
    }

    public string? Aciklama { get; set; }

    public ICollection<Urun> Urunler { get; set; } = new List<Urun>();

    public override string ToString() => Ad;
}
