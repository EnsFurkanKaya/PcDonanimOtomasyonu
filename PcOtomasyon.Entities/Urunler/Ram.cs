namespace PcOtomasyon.Entities;

public class Ram : Urun
{
    private int _kapasiteGb = 1;
    private int _frekansMhz = 800;

    public int KapasiteGb
    {
        get => _kapasiteGb;
        set
        {
            if (value < 1 || value > 256)
                throw new DogrulamaException("RAM kapasitesi 1 ile 256 GB arasında olmalıdır.");
            _kapasiteGb = value;
        }
    }

    public int FrekansMhz
    {
        get => _frekansMhz;
        set
        {
            if (value < 800 || value > 10000)
                throw new DogrulamaException("RAM frekansı 800 ile 10000 MHz arasında olmalıdır.");
            _frekansMhz = value;
        }
    }

    /// <summary>DDR4, DDR5 gibi bellek tipi.</summary>
    public string? BellekTipi { get; set; }

    public override string UrunTipiAdi => "RAM";

    /// <summary>
    /// RAM puanının %60'ı kapasiteden (64 GB tam puan), %40'ı frekanstan (6400 MHz tam puan) gelir.
    /// Örnek: 32 GB, 6000 MHz → 30 + 37,5 = 68
    /// </summary>
    public override int PerformansPuaniHesapla()
    {
        double kapasitePuani = Math.Min(KapasiteGb, 64) / 64.0 * 60;
        double frekansPuani = Math.Min(FrekansMhz, 6400) / 6400.0 * 40;
        return PuaniSinirla(kapasitePuani + frekansPuani);
    }

    public override string TeknikOzet()
        => $"{KapasiteGb} GB, {FrekansMhz} MHz" + (BellekTipi is null ? "" : $", {BellekTipi}");
}
