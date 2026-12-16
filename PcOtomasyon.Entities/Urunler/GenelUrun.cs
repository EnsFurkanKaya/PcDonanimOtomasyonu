namespace PcOtomasyon.Entities;

/// <summary>
/// Performans puanı hesaplanmayan ürünler: kasa, monitör, güç kaynağı, klavye, fare...
/// </summary>
public class GenelUrun : Urun
{
    public override string UrunTipiAdi => "Genel";

    public override int PerformansPuaniHesapla() => 0;

    /// <summary>Genel ürünlerin ölçülebilir teknik değeri yok; varsa açıklaması gösterilir.</summary>
    public override string TeknikOzet() => string.IsNullOrWhiteSpace(Aciklama) ? "-" : Aciklama;
}
