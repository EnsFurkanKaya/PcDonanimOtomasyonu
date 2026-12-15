namespace PcOtomasyon.Entities;

/// <summary>
/// Performans puanı hesaplanabilen her şey bu arayüzü uygular.
/// Puan 0 ile 100 arasındadır.
/// </summary>
public interface IPerformansOlculebilir
{
    int PerformansPuaniHesapla();
}
