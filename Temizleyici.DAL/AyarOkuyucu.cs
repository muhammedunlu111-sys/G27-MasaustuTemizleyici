using System;
using System.IO;
using System.Text.Json;
using MySqlConnector;

namespace Temizleyici.DAL;

// Bağlantı bilgileri koda yazılmaz; programın yanındaki ayarlar.json dosyasından okunur.
public static class AyarOkuyucu
{
    private sealed class Ayar
    {
        public string Sunucu { get; set; } = "";
        public uint Port { get; set; } = 3306;
        public string Veritabani { get; set; } = "";
        public string Kullanici { get; set; } = "";
        public string Parola { get; set; } = "";
        public string SslModu { get; set; } = "Preferred";
    }

    public static string BaglantiDizesiOku(string dosyaYolu)
    {
        if (!File.Exists(dosyaYolu))
            throw new InvalidOperationException(
                "ayarlar.json bulunamadı. ayarlar.ornek.json dosyasını kopyalayıp doldurun.");

        Ayar ayar = JsonSerializer.Deserialize<Ayar>(File.ReadAllText(dosyaYolu))
            ?? throw new InvalidOperationException("ayarlar.json boş.");

        var olusturucu = new MySqlConnectionStringBuilder
        {
            Server = ayar.Sunucu,
            Port = ayar.Port,
            Database = ayar.Veritabani,
            UserID = ayar.Kullanici,
            Password = ayar.Parola,
            SslMode = Enum.Parse<MySqlSslMode>(ayar.SslModu, ignoreCase: true),
            ConnectionTimeout = 5,
            DefaultCommandTimeout = 10
        };
        return olusturucu.ConnectionString;
    }
}
