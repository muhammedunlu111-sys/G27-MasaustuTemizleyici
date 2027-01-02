using System;
using System.IO;
using System.Text.Json;
using Temizleyici.BLL;

namespace Temizleyici.UI;

// Teknik hataları, bağlantı bilgisi sızdırmadan anlaşılır mesaja çevirir.
internal static class HataMesaji
{
    public static string Cevir(Exception hata)
    {
        string? veritabaniMesaji = Servisler.VeritabaniMesaji(hata);
        if (veritabaniMesaji != null)
            return veritabaniMesaji;

        return hata switch
        {
            JsonException => "ayarlar.json dosyasının yazımı hatalı.",
            InvalidOperationException => hata.Message,
            UnauthorizedAccessException => "Bu klasöre erişim izni yok.",
            IOException => "Dosya veya klasör okunamadı.",
            _ => "Beklenmeyen hata: " + hata.GetType().Name
        };
    }
}
