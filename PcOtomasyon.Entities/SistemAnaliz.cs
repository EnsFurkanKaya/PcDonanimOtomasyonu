namespace PcOtomasyon.Entities;

/// <summary>
/// Kullanıcının seçtiği işlemci + ekran kartı + RAM üçlüsünün performans analizi.
/// Hesaplanan puan, darboğaz yorumu ve yapay zeka yorumu burada saklanır.
/// </summary>
public class SistemAnaliz : BaseEntity
{
    public int IslemciId { get; set; }
    public Islemci? Islemci { get; set; }

    public int EkranKartiId { get; set; }
    public EkranKarti? EkranKarti { get; set; }

    public int RamId { get; set; }
    public Ram? Ram { get; set; }

    public int ToplamPuan { get; set; }

    /// <summary>Programın kendi hesapladığı darboğaz yorumu.</summary>
    public string? DarbogazNotu { get; set; }

    /// <summary>Gemini'nin sistem hakkındaki yorumu.</summary>
    public string? AiYorumu { get; set; }

    public DateTime Tarih { get; set; } = DateTime.Now;
}
