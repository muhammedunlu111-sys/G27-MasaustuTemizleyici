using System;
using System.IO;

namespace Temizleyici.BLL;

// Yanlış bir klasörde çalışıp bilgisayara zarar vermemek için kontroller.
public static class KlasorDenetleyici
{
    // Hata varsa açıklamasını, sorun yoksa null döndürür.
    public static string? Denetle(string klasor)
    {
        if (string.IsNullOrWhiteSpace(klasor) || !Path.IsPathFullyQualified(klasor))
            return "Geçerli bir klasör seçin.";
        if (!Directory.Exists(klasor))
            return "Klasör bulunamadı.";

        string tam = Sadelestir(klasor);
        if (tam == Sadelestir(Path.GetPathRoot(tam) ?? ""))
            return "Sürücünün kendisi (örneğin C:\\) düzenlenemez.";

        // Bu klasörler ve altındaki her şey yasak.
        Environment.SpecialFolder[] sistemKlasorleri =
        {
            Environment.SpecialFolder.Windows,
            Environment.SpecialFolder.ProgramFiles,
            Environment.SpecialFolder.ProgramFilesX86,
            Environment.SpecialFolder.CommonApplicationData,
            Environment.SpecialFolder.ApplicationData,
            Environment.SpecialFolder.LocalApplicationData
        };
        foreach (var ozel in sistemKlasorleri)
        {
            string yasak = Environment.GetFolderPath(ozel);
            if (yasak.Length > 0 && IcindeMi(tam, Sadelestir(yasak)))
                return "Sistem ve uygulama klasörleri düzenlenemez.";
        }

        // Kullanıcı klasörünün kendisi yasak; Masaüstü, İndirilenler gibi alt klasörleri serbest.
        string profil = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile);
        if (profil.Length > 0 && tam == Sadelestir(profil))
            return "Kullanıcı klasörünün tamamı düzenlenemez. Alt klasör seçin.";

        return null;
    }

    public static bool GecerliKlasorAdi(string ad)
    {
        string temiz = (ad ?? "").Trim();
        if (temiz.Length == 0 || temiz.Length > 100)
            return false;
        // Sonu nokta olan adlar (".", "..") klasör dışına çıkabilir veya Windows'ta sorun çıkarır.
        if (temiz.EndsWith('.'))
            return false;
        foreach (char c in temiz)
        {
            if (c < 32 || "\\/:*?\"<>|".Contains(c))
                return false;
        }
        return true;
    }

    private static string Sadelestir(string yol)
    {
        if (yol.Length == 0)
            return "";
        return Path.TrimEndingDirectorySeparator(Path.GetFullPath(yol)).ToUpperInvariant();
    }

    private static bool IcindeMi(string yol, string ust)
    {
        return yol == ust || yol.StartsWith(ust + Path.DirectorySeparatorChar);
    }
}
