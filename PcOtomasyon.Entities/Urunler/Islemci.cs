namespace PcOtomasyon.Entities;

public class Islemci : Urun
{
    private int _cekirdekSayisi = 1;
    private decimal _saatHiziGhz = 1;

    public int CekirdekSayisi
    {
        get => _cekirdekSayisi;
        set
        {
            if (value < 1 || value > 128)
                throw new DogrulamaException("Çekirdek sayısı 1 ile 128 arasında olmalıdır.");
            _cekirdekSayisi = value;
        }
    }

    /// <summary>En yüksek (boost) saat hızı, GHz cinsinden.</summary>
    public decimal SaatHiziGhz
    {
        get => _saatHiziGhz;
        set
        {
            if (value < 0.5m || value > 7m)
                throw new DogrulamaException("Saat hızı 0,5 ile 7 GHz arasında olmalıdır.");
            _saatHiziGhz = value;
        }
    }

    /// <summary>Anakart uyumluluğu için soket tipi (AM5, LGA1700...).</summary>
    public string? Soket { get; set; }

    public override string UrunTipiAdi => "İşlemci";

    /// <summary>
    /// İşlemci puanı çekirdek sayısı ve saat hızından hesaplanır.
    /// Örnek: 10 çekirdek, 4,6 GHz → 10*3 + 4,6*8 = 67
    /// </summary>
    public override int PerformansPuaniHesapla()
        => PuaniSinirla(CekirdekSayisi * 3 + (double)SaatHiziGhz * 8);

    public override string TeknikOzet()
        => $"{CekirdekSayisi} çekirdek, {SaatHiziGhz} GHz" + (Soket is null ? "" : $", {Soket}");
}
