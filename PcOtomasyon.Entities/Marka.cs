namespace PcOtomasyon.Entities;

public class Marka : BaseEntity
{
    private string _ad = string.Empty;

    public string Ad
    {
        get => _ad;
        set
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new DogrulamaException("Marka adı boş olamaz.");
            if (value.Trim().Length > 50)
                throw new DogrulamaException("Marka adı en fazla 50 karakter olabilir.");
            _ad = value.Trim();
        }
    }

    public ICollection<Urun> Urunler { get; set; } = new List<Urun>();

    public override string ToString() => Ad;
}
