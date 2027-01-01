using System.Collections.Generic;
using Temizleyici.Entities;

namespace Temizleyici.DAL;

public interface IIslemDeposu
{
    int OturumEkle(string klasorYolu);
    int KayitEkle(int oturumId, int kuralId, string dosyaAdi, string eskiYol, string yeniYol);
    void DurumGuncelle(int kayitId, IslemDurumu durum);
    void OturumuGeriAlindiYap(int oturumId);
    List<IslemOturumu> OturumlariListele(string arama);
    List<IslemKaydi> KayitlariListele(int oturumId);
}
