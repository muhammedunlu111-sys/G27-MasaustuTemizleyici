using System;
using System.Windows.Forms;
using Temizleyici.BLL;
using Temizleyici.Entities;

namespace Temizleyici.UI;

public partial class GecmisForm : Form
{
    private readonly DuzenlemeServisi _servis;

    public GecmisForm(DuzenlemeServisi servis)
    {
        InitializeComponent();
        // Tablo sütunları tasarımcı dosyasında değil, burada hazırlanır.
        Arayuz.TabloAyarla(dgvOturumlar);
        Arayuz.SutunEkle(dgvOturumlar, "Tarih", "Tarih", 100);
        Arayuz.SutunEkle(dgvOturumlar, "Klasör", "KlasorYolu", 250);
        Arayuz.SutunEkle(dgvOturumlar, "Dosya sayısı", "DosyaSayisi", 60);
        Arayuz.SutunEkle(dgvOturumlar, "Geri alındı", "GeriAlindiMetni", 60);
        Arayuz.TabloAyarla(dgvKayitlar);
        Arayuz.SutunEkle(dgvKayitlar, "Dosya", "DosyaAdi", 100);
        Arayuz.SutunEkle(dgvKayitlar, "Yeni yol", "YeniYol", 220);
        Arayuz.SutunEkle(dgvKayitlar, "Durum", "Durum", 60);
        _servis = servis;
        Load += (_, _) => Yenile();
    }

    private IslemOturumu? Secili => dgvOturumlar.CurrentRow?.DataBoundItem as IslemOturumu;

    private void Yenile()
    {
        try
        {
            dgvKayitlar.DataSource = null;
            dgvOturumlar.DataSource = _servis.OturumlariListele(txtArama.Text);
            KayitlariGoster();
        }
        catch (Exception hata)
        {
            dgvOturumlar.DataSource = null;
            lblMesaj.Text = HataMesaji.Cevir(hata);
        }
    }

    // Üst tabloda seçilen oturumun dosyaları alt tabloda görünür.
    private void KayitlariGoster()
    {
        IslemOturumu? oturum = Secili;
        try
        {
            dgvKayitlar.DataSource = oturum == null ? null : _servis.KayitlariListele(oturum.Id);
        }
        catch (Exception hata)
        {
            dgvKayitlar.DataSource = null;
            lblMesaj.Text = HataMesaji.Cevir(hata);
        }
    }

    private void TxtArama_TextChanged(object? sender, EventArgs e)
    {
        Yenile();
    }

    private void DgvOturumlar_SelectionChanged(object? sender, EventArgs e)
    {
        KayitlariGoster();
    }

    private void BtnGeriAl_Click(object? sender, EventArgs e)
    {
        IslemOturumu? oturum = Secili;
        if (oturum == null)
        {
            lblMesaj.Text = "Geri alınacak işlemi seçin.";
            return;
        }

        var cevap = MessageBox.Show(this, $"{oturum.Tarih:g} tarihli işlem geri alınsın mı?", "Onay",
            MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2);
        if (cevap != DialogResult.Yes)
            return;

        try
        {
            IslemSonucu sonuc = _servis.GeriAl(oturum);
            Yenile();
            lblMesaj.Text = sonuc.Mesaj;
        }
        catch (Exception hata)
        {
            lblMesaj.Text = HataMesaji.Cevir(hata);
        }
    }
}
