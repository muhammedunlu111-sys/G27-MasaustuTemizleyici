using System;

namespace Temizleyici.Entities;

// Örnek: adında "odev" geçen dosyalar "Odevler" klasörüne.
public sealed class AdKurali : DosyaKurali
{
    public const string TurAdi = "Ad";

    public AdKurali(int id, string deger, string hedefKlasor, int oncelik, bool aktif)
        : base(id, deger, hedefKlasor, oncelik, aktif)
    {
    }

    public override string Tur => TurAdi;

    public override bool Eslesir(DosyaBilgisi dosya)
    {
        return dosya.Ad.Contains(Deger, StringComparison.OrdinalIgnoreCase);
    }
}
