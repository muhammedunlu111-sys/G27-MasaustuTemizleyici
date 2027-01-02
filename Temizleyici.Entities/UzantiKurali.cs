using System;
using System.IO;

namespace Temizleyici.Entities;

// Örnek: ".pdf" uzantılı dosyalar "Belgeler" klasörüne.
public sealed class UzantiKurali : DosyaKurali
{
    public const string TurAdi = "Uzanti";

    public UzantiKurali(int id, string deger, string hedefKlasor, int oncelik, bool aktif)
        : base(id, NoktaEkle(deger), hedefKlasor, oncelik, aktif)
    {
    }

    public override string Tur => TurAdi;

    public override bool Eslesir(DosyaBilgisi dosya)
    {
        return string.Equals(Path.GetExtension(dosya.Ad), Deger, StringComparison.OrdinalIgnoreCase);
    }

    // Kullanıcı "pdf" yazsa da ".pdf" olarak saklanır.
    private static string NoktaEkle(string deger)
    {
        string temiz = (deger ?? "").Trim().ToLowerInvariant();
        if (temiz.Length == 0 || temiz.StartsWith('.'))
            return temiz;
        return "." + temiz;
    }
}
