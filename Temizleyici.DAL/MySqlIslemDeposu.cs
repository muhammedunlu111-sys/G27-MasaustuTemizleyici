using System;
using System.Collections.Generic;
using MySqlConnector;
using Temizleyici.Entities;

namespace Temizleyici.DAL;

public sealed class MySqlIslemDeposu : IIslemDeposu
{
    private readonly string _baglantiDizesi;

    public MySqlIslemDeposu(string baglantiDizesi)
    {
        _baglantiDizesi = baglantiDizesi;
    }

    private MySqlConnection BaglantiAc()
    {
        var baglanti = new MySqlConnection(_baglantiDizesi);
        baglanti.Open();
        return baglanti;
    }

    public int OturumEkle(string klasorYolu)
    {
        const string sql =
            "INSERT INTO islem_oturumlari (klasor_yolu, tarih) VALUES (@klasor, @tarih);";

        using var baglanti = BaglantiAc();
        using var komut = new MySqlCommand(sql, baglanti);
        komut.Parameters.AddWithValue("@klasor", klasorYolu);
        komut.Parameters.AddWithValue("@tarih", DateTime.Now);
        komut.ExecuteNonQuery();
        return (int)komut.LastInsertedId;
    }

    public int KayitEkle(int oturumId, int kuralId, string dosyaAdi, string eskiYol, string yeniYol)
    {
        const string sql =
            "INSERT INTO islem_kayitlari (oturum_id, kural_id, dosya_adi, eski_yol, yeni_yol, durum) " +
            "VALUES (@oturum, @kural, @ad, @eski, @yeni, @durum);";

        using var baglanti = BaglantiAc();
        using var komut = new MySqlCommand(sql, baglanti);
        komut.Parameters.AddWithValue("@oturum", oturumId);
        komut.Parameters.AddWithValue("@kural", kuralId);
        komut.Parameters.AddWithValue("@ad", dosyaAdi);
        komut.Parameters.AddWithValue("@eski", eskiYol);
        komut.Parameters.AddWithValue("@yeni", yeniYol);
        komut.Parameters.AddWithValue("@durum", IslemDurumu.Bekliyor.ToString());
        komut.ExecuteNonQuery();
        return (int)komut.LastInsertedId;
    }

    public void DurumGuncelle(int kayitId, IslemDurumu durum)
    {
        using var baglanti = BaglantiAc();
        using var komut = new MySqlCommand(
            "UPDATE islem_kayitlari SET durum = @durum WHERE id = @id;", baglanti);
        komut.Parameters.AddWithValue("@durum", durum.ToString());
        komut.Parameters.AddWithValue("@id", kayitId);
        komut.ExecuteNonQuery();
    }

    public void OturumuGeriAlindiYap(int oturumId)
    {
        using var baglanti = BaglantiAc();
        using var komut = new MySqlCommand(
            "UPDATE islem_oturumlari SET geri_alindi = 1 WHERE id = @id;", baglanti);
        komut.Parameters.AddWithValue("@id", oturumId);
        komut.ExecuteNonQuery();
    }

    public List<IslemOturumu> OturumlariListele(string arama)
    {
        // Arama, klasör yolunda veya oturumdaki dosya adlarında yapılır.
        const string sql =
            "SELECT o.id, o.klasor_yolu, o.tarih, o.geri_alindi, COUNT(k.id) AS dosya_sayisi " +
            "FROM islem_oturumlari o LEFT JOIN islem_kayitlari k ON k.oturum_id = o.id " +
            "WHERE @arama = '' OR INSTR(o.klasor_yolu, @arama) > 0 OR EXISTS " +
            "(SELECT 1 FROM islem_kayitlari a WHERE a.oturum_id = o.id AND INSTR(a.dosya_adi, @arama) > 0) " +
            "GROUP BY o.id, o.klasor_yolu, o.tarih, o.geri_alindi " +
            "ORDER BY o.id DESC;";

        var liste = new List<IslemOturumu>();
        using var baglanti = BaglantiAc();
        using var komut = new MySqlCommand(sql, baglanti);
        komut.Parameters.AddWithValue("@arama", arama.Trim());
        using var okuyucu = komut.ExecuteReader();
        while (okuyucu.Read())
        {
            liste.Add(new IslemOturumu(
                okuyucu.GetInt32("id"),
                okuyucu.GetString("klasor_yolu"),
                okuyucu.GetDateTime("tarih"),
                okuyucu.GetBoolean("geri_alindi"),
                Convert.ToInt32(okuyucu["dosya_sayisi"])));
        }
        return liste;
    }

    public List<IslemKaydi> KayitlariListele(int oturumId)
    {
        const string sql =
            "SELECT id, oturum_id, kural_id, dosya_adi, eski_yol, yeni_yol, durum " +
            "FROM islem_kayitlari WHERE oturum_id = @oturum ORDER BY id;";

        var liste = new List<IslemKaydi>();
        using var baglanti = BaglantiAc();
        using var komut = new MySqlCommand(sql, baglanti);
        komut.Parameters.AddWithValue("@oturum", oturumId);
        using var okuyucu = komut.ExecuteReader();
        while (okuyucu.Read())
        {
            int kuralSutunu = okuyucu.GetOrdinal("kural_id");
            liste.Add(new IslemKaydi(
                okuyucu.GetInt32("id"),
                okuyucu.GetInt32("oturum_id"),
                okuyucu.IsDBNull(kuralSutunu) ? null : okuyucu.GetInt32(kuralSutunu),
                okuyucu.GetString("dosya_adi"),
                okuyucu.GetString("eski_yol"),
                okuyucu.GetString("yeni_yol"),
                Enum.Parse<IslemDurumu>(okuyucu.GetString("durum"))));
        }
        return liste;
    }
}
