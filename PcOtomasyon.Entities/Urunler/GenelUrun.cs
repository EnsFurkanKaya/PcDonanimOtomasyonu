namespace PcOtomasyon.Entities;

/// <summary>
/// Performans puanı hesaplanmayan ürünler: kasa, monitör, güç kaynağı, klavye, fare...
/// </summary>
public class GenelUrun : Urun
{
    public override string UrunTipiAdi => "Genel";

    public override int PerformansPuaniHesapla() => 0;
}
