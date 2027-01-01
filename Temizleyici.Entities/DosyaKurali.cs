using System;

namespace Temizleyici.Entities;

// Bütün kuralların ortak temel sınıfı. Doğrudan nesnesi oluşturulamaz (abstract).
public abstract class DosyaKurali
{
    public int Id { get; }
    public string Deger { get; }
    public string HedefKlasor { get; }
    public int Oncelik { get; }      // Küçük sayı önce uygulanır.
    public bool Aktif { get; }

    // Veritabanındaki "tur" sütununa yazılan değer.
    public abstract string Tur { get; }

    // Her alt sınıf "bu dosya bana uyuyor mu?" sorusunu kendisi cevaplar (çok biçimlilik).
    public abstract bool Eslesir(DosyaBilgisi dosya);

    protected DosyaKurali(int id, string deger, string hedefKlasor, int oncelik, bool aktif)
    {
        if (string.IsNullOrWhiteSpace(deger))
            throw new ArgumentException("Kural değeri boş olamaz.");
        if (string.IsNullOrWhiteSpace(hedefKlasor))
            throw new ArgumentException("Hedef klasör boş olamaz.");
        if (oncelik < 1 || oncelik > 100)
            throw new ArgumentException("Öncelik 1 ile 100 arasında olmalıdır.");

        Id = id;
        Deger = deger.Trim();
        HedefKlasor = hedefKlasor.Trim();
        Oncelik = oncelik;
        Aktif = aktif;
    }
}
