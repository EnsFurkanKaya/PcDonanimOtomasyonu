using PcOtomasyon.Entities;

namespace PcOtomasyon.Business;

public enum DarbogazDurumu
{
    Dengeli,
    IslemciDarbogazi,
    EkranKartiDarbogazi
}

/// <summary>Sistem analizi ekranında gösterilecek tüm sonuçlar.</summary>
public class AnalizSonucu
{
    public required Islemci Islemci { get; init; }
    public required EkranKarti EkranKarti { get; init; }
    public required Ram Ram { get; init; }

    public int IslemciPuani { get; init; }
    public int EkranKartiPuani { get; init; }
    public int RamPuani { get; init; }

    /// <summary>Ağırlıklı toplam puan (0-100).</summary>
    public int ToplamPuan { get; init; }

    /// <summary>Giriş / Orta / Üst / Ekstrem seviye.</summary>
    public string Seviye { get; init; } = string.Empty;

    public DarbogazDurumu Darbogaz { get; init; }
    public string DarbogazNotu { get; init; } = string.Empty;

    public decimal ToplamFiyat => Islemci.Fiyat + EkranKarti.Fiyat + Ram.Fiyat;

    /// <summary>Ek uyarılar (düşük RAM gibi).</summary>
    public List<string> Uyarilar { get; init; } = new();
}
