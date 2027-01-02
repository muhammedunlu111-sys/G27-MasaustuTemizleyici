namespace Temizleyici.Entities;

// Tek bir dosyanın taşınma kaydı. Bir oturuma bağlıdır.
public sealed class IslemKaydi
{
    public int Id { get; }
    public int OturumId { get; }
    public int? KuralId { get; }
    public string DosyaAdi { get; }
    public string EskiYol { get; }
    public string YeniYol { get; }
    public IslemDurumu Durum { get; }

    public IslemKaydi(int id, int oturumId, int? kuralId, string dosyaAdi,
        string eskiYol, string yeniYol, IslemDurumu durum)
    {
        Id = id;
        OturumId = oturumId;
        KuralId = kuralId;
        DosyaAdi = dosyaAdi;
        EskiYol = eskiYol;
        YeniYol = yeniYol;
        Durum = durum;
    }
}
