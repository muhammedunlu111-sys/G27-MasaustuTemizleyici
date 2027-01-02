using System;
using System.Collections.Generic;
using System.IO;
using Temizleyici.DAL;
using Temizleyici.Entities;

namespace Temizleyici.BLL;

// Programın ana iş akışı: önizle, uygula, geri al.
public sealed class DuzenlemeServisi
{
    private readonly IKuralDeposu _kuralDeposu;
    private readonly IIslemDeposu _islemDeposu;

    public DuzenlemeServisi(IKuralDeposu kuralDeposu, IIslemDeposu islemDeposu)
    {
        _kuralDeposu = kuralDeposu;
        _islemDeposu = islemDeposu;
    }

    // Hiçbir dosyaya dokunmaz; sadece ne yapılacağını hesaplar.
    public List<TasimaPlani> Onizle(string klasor)
    {
        string? sorun = KlasorDenetleyici.Denetle(klasor);
        if (sorun != null)
            throw new InvalidOperationException(sorun);

        List<DosyaKurali> kurallar = _kuralDeposu.Listele("", false); // öncelik sırasıyla
        var planlar = new List<TasimaPlani>();

        // Yalnızca seçilen klasördeki dosyalar; alt klasörlere girilmez.
        foreach (FileInfo dosya in new DirectoryInfo(klasor).GetFiles())
        {
            if (dosya.Attributes.HasFlag(FileAttributes.Hidden) ||
                dosya.Attributes.HasFlag(FileAttributes.System))
                continue;

            var bilgi = new DosyaBilgisi(dosya.Name, dosya.FullName, dosya.LastWriteTime);

            foreach (DosyaKurali kural in kurallar)
            {
                if (kural.Eslesir(bilgi))
                {
                    string hedef = BosYolBul(Path.Combine(klasor, kural.HedefKlasor, dosya.Name));
                    planlar.Add(new TasimaPlani(bilgi, kural, hedef));
                    break; // Bir dosyaya yalnızca ilk uyan kural uygulanır.
                }
            }
        }
        return planlar;
    }

    // Kullanıcının önizlemede gördüğü planları uygular.
    public IslemSonucu Uygula(string klasor, IReadOnlyList<TasimaPlani> planlar)
    {
        string? sorun = KlasorDenetleyici.Denetle(klasor);
        if (sorun != null)
            return IslemSonucu.Ret(sorun);
        if (planlar.Count == 0)
            return IslemSonucu.Ret("Taşınacak dosya yok. Önce önizleme yapın.");

        int oturumId = _islemDeposu.OturumEkle(klasor);
        int tasinan = 0, hatali = 0;

        foreach (TasimaPlani plan in planlar)
        {
            string hedef = BosYolBul(plan.HedefYol);

            // Önce kayıt açılır. Veritabanı çalışmıyorsa dosya hiç taşınmaz.
            int kayitId = _islemDeposu.KayitEkle(
                oturumId, plan.Kural.Id, plan.DosyaAdi, plan.Dosya.TamYol, hedef);

            if (DosyaTasi(plan.Dosya.TamYol, hedef))
            {
                _islemDeposu.DurumGuncelle(kayitId, IslemDurumu.Tasindi);
                tasinan++;
            }
            else
            {
                _islemDeposu.DurumGuncelle(kayitId, IslemDurumu.Hata);
                hatali++;
            }
        }

        string mesaj = $"{tasinan} dosya taşındı, {hatali} dosya taşınamadı.";
        return tasinan > 0 ? IslemSonucu.Tamam(mesaj) : IslemSonucu.Ret(mesaj);
    }

    public IslemSonucu GeriAl(IslemOturumu oturum)
    {
        if (oturum.GeriAlindi)
            return IslemSonucu.Ret("Bu işlem daha önce geri alınmış.");

        int donen = 0, hatali = 0;

        foreach (IslemKaydi kayit in _islemDeposu.KayitlariListele(oturum.Id))
        {
            // "Bekliyor" kalan kayıt: dosya taşınmış ama durum yazılamamış olabilir.
            bool tasinmis = kayit.Durum == IslemDurumu.Tasindi ||
                (kayit.Durum == IslemDurumu.Bekliyor && File.Exists(kayit.YeniYol) && !File.Exists(kayit.EskiYol));
            if (!tasinmis)
                continue;

            // Eski yerde aynı adlı yeni bir dosya varsa üstüne yazılmaz.
            if (DosyaTasi(kayit.YeniYol, BosYolBul(kayit.EskiYol)))
            {
                _islemDeposu.DurumGuncelle(kayit.Id, IslemDurumu.GeriAlindi);
                donen++;
            }
            else
            {
                hatali++;
            }
        }

        if (hatali > 0)
            return IslemSonucu.Ret(
                $"{donen} dosya geri alındı, {hatali} dosya alınamadı (silinmiş, taşınmış veya açık olabilir).");

        _islemDeposu.OturumuGeriAlindiYap(oturum.Id);
        return IslemSonucu.Tamam($"{donen} dosya eski yerine döndü.");
    }

    public List<IslemOturumu> OturumlariListele(string arama = "")
    {
        return _islemDeposu.OturumlariListele(arama);
    }

    public List<IslemKaydi> KayitlariListele(int oturumId)
    {
        return _islemDeposu.KayitlariListele(oturumId);
    }

    // Aynı adlı dosya varsa "rapor (1).pdf", "rapor (2).pdf" ... üretir.
    private static string BosYolBul(string yol)
    {
        if (!File.Exists(yol) && !Directory.Exists(yol))
            return yol;

        string klasor = Path.GetDirectoryName(yol)!;
        string ad = Path.GetFileNameWithoutExtension(yol);
        string uzanti = Path.GetExtension(yol);

        int sayi = 1;
        string aday;
        do
        {
            aday = Path.Combine(klasor, $"{ad} ({sayi}){uzanti}");
            sayi++;
        }
        while (File.Exists(aday) || Directory.Exists(aday));
        return aday;
    }

    private static bool DosyaTasi(string kaynak, string hedef)
    {
        try
        {
            Directory.CreateDirectory(Path.GetDirectoryName(hedef)!);
            File.Move(kaynak, hedef); // Hedef varsa hata verir, üstüne yazmaz.
            return true;
        }
        catch (IOException)
        {
            return false;
        }
        catch (UnauthorizedAccessException)
        {
            return false;
        }
    }
}
