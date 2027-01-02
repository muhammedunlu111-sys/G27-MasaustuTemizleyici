using System;
using System.Collections.Generic;
using System.Windows.Forms;
using Temizleyici.BLL;
using Temizleyici.Entities;

namespace Temizleyici.UI;

public partial class AnaForm : Form
{
    private readonly KuralServisi _kuralServisi;
    private readonly DuzenlemeServisi _duzenlemeServisi;
    private List<TasimaPlani> _planlar = new();

    public AnaForm(KuralServisi kuralServisi, DuzenlemeServisi duzenlemeServisi)
    {
        InitializeComponent();
        // Tablo sütunları tasarımcı dosyasında değil, burada hazırlanır.
        Arayuz.TabloAyarla(dgvPlanlar);
        Arayuz.SutunEkle(dgvPlanlar, "Dosya", "DosyaAdi", 200);
        Arayuz.SutunEkle(dgvPlanlar, "Hedef klasör", "HedefKlasor", 100);
        Arayuz.SutunEkle(dgvPlanlar, "Kural", "KuralAciklamasi", 100);
        _kuralServisi = kuralServisi;
        _duzenlemeServisi = duzenlemeServisi;
    }

    private void BtnGozat_Click(object? sender, EventArgs e)
    {
        using var pencere = new FolderBrowserDialog();
        if (pencere.ShowDialog(this) == DialogResult.OK)
            txtKlasor.Text = pencere.SelectedPath;
    }

    // Klasör değişirse eski önizleme geçersiz olur.
    private void TxtKlasor_TextChanged(object? sender, EventArgs e)
    {
        PlanlariTemizle();
    }

    private void BtnOnizle_Click(object? sender, EventArgs e)
    {
        try
        {
            PlanlariTemizle();
            _planlar = _duzenlemeServisi.Onizle(txtKlasor.Text.Trim());
            dgvPlanlar.DataSource = _planlar;
            btnUygula.Enabled = _planlar.Count > 0;
            lblMesaj.Text = _planlar.Count == 0
                ? "Kurallara uyan dosya bulunamadı."
                : $"{_planlar.Count} dosya taşınacak. Listeyi kontrol edip Uygula'ya basın.";
        }
        catch (Exception hata)
        {
            lblMesaj.Text = HataMesaji.Cevir(hata);
        }
    }

    private void BtnUygula_Click(object? sender, EventArgs e)
    {
        var cevap = MessageBox.Show(this, $"{_planlar.Count} dosya taşınsın mı?", "Onay",
            MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2);
        if (cevap != DialogResult.Yes)
        {
            lblMesaj.Text = "İşlem iptal edildi. Hiçbir dosya taşınmadı.";
            return;
        }

        try
        {
            IslemSonucu sonuc = _duzenlemeServisi.Uygula(txtKlasor.Text.Trim(), _planlar);
            PlanlariTemizle();
            lblMesaj.Text = sonuc.Mesaj;
        }
        catch (Exception hata)
        {
            PlanlariTemizle();
            lblMesaj.Text = HataMesaji.Cevir(hata) + " Geçmiş ekranından kontrol edin.";
        }
    }

    private void BtnKurallar_Click(object? sender, EventArgs e)
    {
        using var form = new KuralForm(_kuralServisi);
        form.ShowDialog(this);
        PlanlariTemizle(); // Kurallar değişmiş olabilir.
    }

    private void BtnGecmis_Click(object? sender, EventArgs e)
    {
        using var form = new GecmisForm(_duzenlemeServisi);
        form.ShowDialog(this);
        PlanlariTemizle();
    }

    private void PlanlariTemizle()
    {
        _planlar = new List<TasimaPlani>();
        dgvPlanlar.DataSource = null;
        btnUygula.Enabled = false;
        lblMesaj.Text = "Klasör seçip Önizle'ye basın.";
    }
}
