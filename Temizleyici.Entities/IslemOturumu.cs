using System;

namespace Temizleyici.Entities;

// "Uygula" düğmesine her basışta bir oturum oluşur.
public sealed class IslemOturumu
{
    public int Id { get; }
    public string KlasorYolu { get; }
    public DateTime Tarih { get; }
    public bool GeriAlindi { get; }
    public int DosyaSayisi { get; }

    public string GeriAlindiMetni => GeriAlindi ? "Evet" : "Hayır";

    public IslemOturumu(int id, string klasorYolu, DateTime tarih, bool geriAlindi, int dosyaSayisi)
    {
        Id = id;
        KlasorYolu = klasorYolu;
        Tarih = tarih;
        GeriAlindi = geriAlindi;
        DosyaSayisi = dosyaSayisi;
    }
}
