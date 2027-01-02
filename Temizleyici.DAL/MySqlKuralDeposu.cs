using System.Collections.Generic;
using MySqlConnector;
using Temizleyici.Entities;

namespace Temizleyici.DAL;

public sealed class MySqlKuralDeposu : IKuralDeposu
{
    private readonly string _baglantiDizesi;

    public MySqlKuralDeposu(string baglantiDizesi)
    {
        _baglantiDizesi = baglantiDizesi;
    }

    private MySqlConnection BaglantiAc()
    {
        var baglanti = new MySqlConnection(_baglantiDizesi);
        baglanti.Open();
        return baglanti;
    }

    public List<DosyaKurali> Listele(string arama, bool pasiflerDahil)
    {
        const string sql =
            "SELECT id, tur, deger, hedef_klasor, oncelik, aktif FROM kurallar " +
            "WHERE (@arama = '' OR INSTR(deger, @arama) > 0 OR INSTR(hedef_klasor, @arama) > 0) " +
            "AND (@pasifler = 1 OR aktif = 1) " +
            "ORDER BY oncelik, id;";

        var liste = new List<DosyaKurali>();
        using var baglanti = BaglantiAc();
        using var komut = new MySqlCommand(sql, baglanti);
        komut.Parameters.AddWithValue("@arama", arama.Trim());
        komut.Parameters.AddWithValue("@pasifler", pasiflerDahil ? 1 : 0);
        using var okuyucu = komut.ExecuteReader();
        while (okuyucu.Read())
        {
            liste.Add(KuralFabrikasi.Olustur(
                okuyucu.GetInt32("id"),
                okuyucu.GetString("tur"),
                okuyucu.GetString("deger"),
                okuyucu.GetString("hedef_klasor"),
                okuyucu.GetInt32("oncelik"),
                okuyucu.GetBoolean("aktif")));
        }
        return liste;
    }

    public bool AyniKuralVar(string tur, string deger, int haricId)
    {
        const string sql =
            "SELECT COUNT(*) FROM kurallar WHERE tur = @tur AND deger = @deger AND id <> @id;";

        using var baglanti = BaglantiAc();
        using var komut = new MySqlCommand(sql, baglanti);
        komut.Parameters.AddWithValue("@tur", tur);
        komut.Parameters.AddWithValue("@deger", deger);
        komut.Parameters.AddWithValue("@id", haricId);
        return System.Convert.ToInt32(komut.ExecuteScalar()) > 0;
    }

    public void Ekle(DosyaKurali kural)
    {
        const string sql =
            "INSERT INTO kurallar (tur, deger, hedef_klasor, oncelik, aktif) " +
            "VALUES (@tur, @deger, @hedef, @oncelik, @aktif);";

        using var baglanti = BaglantiAc();
        using var komut = new MySqlCommand(sql, baglanti);
        ParametreleriEkle(komut, kural);
        komut.ExecuteNonQuery();
    }

    public bool Guncelle(DosyaKurali kural)
    {
        const string sql =
            "UPDATE kurallar SET tur = @tur, deger = @deger, hedef_klasor = @hedef, " +
            "oncelik = @oncelik, aktif = @aktif WHERE id = @id;";

        using var baglanti = BaglantiAc();
        using var komut = new MySqlCommand(sql, baglanti);
        ParametreleriEkle(komut, kural);
        komut.Parameters.AddWithValue("@id", kural.Id);
        return komut.ExecuteNonQuery() == 1;
    }

    public bool AktiflikDegistir(int id, bool aktif)
    {
        using var baglanti = BaglantiAc();
        using var komut = new MySqlCommand("UPDATE kurallar SET aktif = @aktif WHERE id = @id;", baglanti);
        komut.Parameters.AddWithValue("@aktif", aktif);
        komut.Parameters.AddWithValue("@id", id);
        return komut.ExecuteNonQuery() == 1;
    }

    private static void ParametreleriEkle(MySqlCommand komut, DosyaKurali kural)
    {
        komut.Parameters.AddWithValue("@tur", kural.Tur);
        komut.Parameters.AddWithValue("@deger", kural.Deger);
        komut.Parameters.AddWithValue("@hedef", kural.HedefKlasor);
        komut.Parameters.AddWithValue("@oncelik", kural.Oncelik);
        komut.Parameters.AddWithValue("@aktif", kural.Aktif);
    }
}
