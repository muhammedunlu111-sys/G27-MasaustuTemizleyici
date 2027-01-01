using System;
using System.Collections.Generic;
using Temizleyici.DAL;
using Temizleyici.Entities;

namespace Temizleyici.BLL;

public sealed class KuralServisi
{
    private readonly IKuralDeposu _depo;

    public KuralServisi(IKuralDeposu depo)
    {
        _depo = depo;
    }

    public List<DosyaKurali> Listele(string arama = "", bool pasiflerDahil = false)
    {
        return _depo.Listele(arama, pasiflerDahil);
    }

    public IslemSonucu Ekle(string tur, string deger, string hedefKlasor, int oncelik)
    {
        return Kaydet(0, tur, deger, hedefKlasor, oncelik, true);
    }

    public IslemSonucu Guncelle(int id, string tur, string deger, string hedefKlasor, int oncelik, bool aktif)
    {
        return Kaydet(id, tur, deger, hedefKlasor, oncelik, aktif);
    }

    public IslemSonucu AktiflikDegistir(int id, bool aktif)
    {
        if (!_depo.AktiflikDegistir(id, aktif))
            return IslemSonucu.Ret("Kural bulunamadı.");
        return IslemSonucu.Tamam(aktif ? "Kural aktif edildi." : "Kural pasife alındı.");
    }

    // id = 0 ise yeni kayıt, değilse güncelleme.
    private IslemSonucu Kaydet(int id, string tur, string deger, string hedefKlasor, int oncelik, bool aktif)
    {
        if (!KlasorDenetleyici.GecerliKlasorAdi(hedefKlasor))
            return IslemSonucu.Ret("Hedef klasör tek bir klasör adı olmalı (\\ / : * ? \" < > | kullanılamaz).");
        if ((deger ?? "").Trim().Length > 100)
            return IslemSonucu.Ret("Değer en fazla 100 karakter olabilir.");

        DosyaKurali kural;
        try
        {
            kural = KuralFabrikasi.Olustur(id, tur, deger ?? "", hedefKlasor, oncelik, aktif);
        }
        catch (ArgumentException hata)
        {
            return IslemSonucu.Ret(hata.Message);
        }

        if (_depo.AyniKuralVar(kural.Tur, kural.Deger, id))
            return IslemSonucu.Ret("Aynı tür ve değerde bir kural zaten var.");

        if (id == 0)
        {
            _depo.Ekle(kural);
            return IslemSonucu.Tamam("Kural eklendi.");
        }

        if (!_depo.Guncelle(kural))
            return IslemSonucu.Ret("Kural bulunamadı.");
        return IslemSonucu.Tamam("Kural güncellendi.");
    }
}
