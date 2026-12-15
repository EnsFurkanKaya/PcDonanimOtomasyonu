namespace PcOtomasyon.Entities;

public class EkranKarti : Urun
{
    /// <summary>Puan hesabında referans alınan en üst seviye benchmark değeri.</summary>
    private const int ReferansBenchmark = 30000;

    private int _vramGb = 1;
    private int _benchmarkPuani;

    public int VramGb
    {
        get => _vramGb;
        set
        {
            if (value < 1 || value > 64)
                throw new DogrulamaException("VRAM 1 ile 64 GB arasında olmalıdır.");
            _vramGb = value;
        }
    }

    /// <summary>
    /// 3DMark Time Spy grafik puanı gibi bir benchmark değeri.
    /// Ekran kartları arasındaki farkı sadece teknik özelliklerle ölçmek zor
    /// olduğu için ekran kartı puanı bu değerden hesaplanır.
    /// </summary>
    public int BenchmarkPuani
    {
        get => _benchmarkPuani;
        set
        {
            if (value < 0)
                throw new DogrulamaException("Benchmark puanı negatif olamaz.");
            _benchmarkPuani = value;
        }
    }

    public override string UrunTipiAdi => "Ekran Kartı";

    /// <summary>
    /// Ekran kartı puanı benchmark değerinin referansa oranıdır.
    /// Örnek: 18000 / 30000 * 100 = 60 (30000 ve üstü 100 puan sayılır)
    /// </summary>
    public override int PerformansPuaniHesapla()
        => PuaniSinirla(BenchmarkPuani * 100.0 / ReferansBenchmark);

    public override string TeknikOzet() => $"{VramGb} GB VRAM, benchmark {BenchmarkPuani}";
}
