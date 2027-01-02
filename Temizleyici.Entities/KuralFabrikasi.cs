using System;

namespace Temizleyici.Entities;

// Tür adına göre doğru alt sınıfın nesnesini üretir.
public static class KuralFabrikasi
{
    public static DosyaKurali Olustur(int id, string tur, string deger,
        string hedefKlasor, int oncelik, bool aktif)
    {
        return tur switch
        {
            UzantiKurali.TurAdi => new UzantiKurali(id, deger, hedefKlasor, oncelik, aktif),
            AdKurali.TurAdi => new AdKurali(id, deger, hedefKlasor, oncelik, aktif),
            EskiDosyaKurali.TurAdi => new EskiDosyaKurali(id, deger, hedefKlasor, oncelik, aktif),
            _ => throw new ArgumentException("Bilinmeyen kural türü: " + tur)
        };
    }
}
