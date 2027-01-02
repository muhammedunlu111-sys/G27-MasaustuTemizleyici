namespace Temizleyici.Entities;

public enum IslemDurumu
{
    Bekliyor,     // Kayıt açıldı, dosya henüz taşınmadı.
    Tasindi,
    GeriAlindi,
    Hata
}
