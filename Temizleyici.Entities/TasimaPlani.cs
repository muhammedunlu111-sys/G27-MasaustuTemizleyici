namespace Temizleyici.Entities;

// Önizlemede gösterilen satır: hangi dosya, hangi kurala göre, nereye.
public sealed class TasimaPlani
{
    public DosyaBilgisi Dosya { get; }
    public DosyaKurali Kural { get; }
    public string HedefYol { get; }

    public TasimaPlani(DosyaBilgisi dosya, DosyaKurali kural, string hedefYol)
    {
        Dosya = dosya;
        Kural = kural;
        HedefYol = hedefYol;
    }

    public string DosyaAdi => Dosya.Ad;
    public string HedefKlasor => Kural.HedefKlasor;
    public string KuralAciklamasi => Kural.Tur + ": " + Kural.Deger;
}
