namespace Temizleyici.BLL;

// Bir isteğin kabul edilip edilmediğini ve kullanıcıya gösterilecek mesajı taşır.
public sealed class IslemSonucu
{
    public bool Basarili { get; }
    public string Mesaj { get; }

    private IslemSonucu(bool basarili, string mesaj)
    {
        Basarili = basarili;
        Mesaj = mesaj;
    }

    public static IslemSonucu Tamam(string mesaj) => new(true, mesaj);
    public static IslemSonucu Ret(string mesaj) => new(false, mesaj);
}
