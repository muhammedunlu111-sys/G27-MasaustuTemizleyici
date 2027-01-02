using System;

namespace Temizleyici.Entities;

// Örnek: 180 günden uzun süredir değiştirilmeyen dosyalar "Arsiv" klasörüne.
public sealed class EskiDosyaKurali : DosyaKurali
{
    public const string TurAdi = "Eski";

    public int GunSayisi { get; }

    public EskiDosyaKurali(int id, string deger, string hedefKlasor, int oncelik, bool aktif)
        : base(id, deger, hedefKlasor, oncelik, aktif)
    {
        if (!int.TryParse(Deger, out int gun) || gun < 1)
            throw new ArgumentException("Eski dosya kuralında değer pozitif gün sayısı olmalıdır.");
        GunSayisi = gun;
    }

    public override string Tur => TurAdi;

    public override bool Eslesir(DosyaBilgisi dosya)
    {
        return (DateTime.Now - dosya.DegistirilmeTarihi).TotalDays > GunSayisi;
    }
}
