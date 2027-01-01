using System;

namespace Temizleyici.Entities;

// Klasörde bulunan tek bir dosyanın, kuralların ihtiyaç duyduğu bilgileri.
public sealed class DosyaBilgisi
{
    public string Ad { get; }
    public string TamYol { get; }
    public DateTime DegistirilmeTarihi { get; }

    public DosyaBilgisi(string ad, string tamYol, DateTime degistirilmeTarihi)
    {
        Ad = ad;
        TamYol = tamYol;
        DegistirilmeTarihi = degistirilmeTarihi;
    }
}
