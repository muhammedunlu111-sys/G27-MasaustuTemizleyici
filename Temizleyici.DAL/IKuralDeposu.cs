using System.Collections.Generic;
using Temizleyici.Entities;

namespace Temizleyici.DAL;

// İş katmanı veritabanının ayrıntısını değil, bu sözleşmeyi bilir.
public interface IKuralDeposu
{
    List<DosyaKurali> Listele(string arama, bool pasiflerDahil);
    bool AyniKuralVar(string tur, string deger, int haricId);
    void Ekle(DosyaKurali kural);
    bool Guncelle(DosyaKurali kural);
    bool AktiflikDegistir(int id, bool aktif);
}
