using System;
using System.Windows.Forms;
using Temizleyici.BLL;
using Temizleyici.Entities;

namespace Temizleyici.UI;

public partial class KuralForm : Form
{
    private readonly KuralServisi _servis;

    public KuralForm(KuralServisi servis)
    {
        InitializeComponent();
        // Tablo sütunları tasarımcı dosyasında değil, burada hazırlanır.
        Arayuz.TabloAyarla(dgvKurallar);
        Arayuz.SutunEkle(dgvKurallar, "Tür", "Tur", 70);
        Arayuz.SutunEkle(dgvKurallar, "Değer", "Deger", 100);
        Arayuz.SutunEkle(dgvKurallar, "Hedef klasör", "HedefKlasor", 120);
        Arayuz.SutunEkle(dgvKurallar, "Öncelik", "Oncelik", 60);
        Arayuz.SutunEkle(dgvKurallar, "Aktif", "Aktif", 50);
        _servis = servis;
        cmbTur.Items.AddRange(new object[] { UzantiKurali.TurAdi, AdKurali.TurAdi, EskiDosyaKurali.TurAdi });
        cmbTur.SelectedIndex = 0;
        Load += (_, _) => Yenile();
    }

    private DosyaKurali? Secili => dgvKurallar.CurrentRow?.Selected == true
        ? dgvKurallar.CurrentRow.Tag as DosyaKurali
        : null;

    private void Yenile()
    {
        try
        {
            dgvKurallar.Rows.Clear();
            foreach (DosyaKurali kural in _servis.Listele(txtArama.Text, chkPasifler.Checked))
            {
                int satir = dgvKurallar.Rows.Add(kural.Tur, kural.Deger, kural.HedefKlasor,
                    kural.Oncelik, kural.Aktif ? "Evet" : "Hayır");
                dgvKurallar.Rows[satir].Tag = kural; // Satırın arkasında kural nesnesi durur.
            }
            dgvKurallar.ClearSelection();
        }
        catch (Exception hata)
        {
            dgvKurallar.Rows.Clear();
            lblMesaj.Text = HataMesaji.Cevir(hata);
        }
    }

    private void Filtre_Degisti(object? sender, EventArgs e)
    {
        Yenile();
    }

    // Tabloda bir satıra tıklanınca alanlar doldurulur.
    private void DgvKurallar_CellClick(object? sender, DataGridViewCellEventArgs e)
    {
        DosyaKurali? kural = Secili;
        if (kural == null)
            return;
        cmbTur.SelectedItem = kural.Tur;
        txtDeger.Text = kural.Deger;
        txtHedef.Text = kural.HedefKlasor;
        numOncelik.Value = kural.Oncelik;
    }

    private void BtnEkle_Click(object? sender, EventArgs e)
    {
        Calistir(() => _servis.Ekle((string)cmbTur.SelectedItem!, txtDeger.Text,
            txtHedef.Text, (int)numOncelik.Value));
    }

    private void BtnGuncelle_Click(object? sender, EventArgs e)
    {
        DosyaKurali? kural = Secili;
        if (kural == null)
        {
            lblMesaj.Text = "Önce tablodan bir kural seçin.";
            return;
        }
        Calistir(() => _servis.Guncelle(kural.Id, (string)cmbTur.SelectedItem!, txtDeger.Text,
            txtHedef.Text, (int)numOncelik.Value, kural.Aktif));
    }

    private void BtnAktiflik_Click(object? sender, EventArgs e)
    {
        DosyaKurali? kural = Secili;
        if (kural == null)
        {
            lblMesaj.Text = "Önce tablodan bir kural seçin.";
            return;
        }
        Calistir(() => _servis.AktiflikDegistir(kural.Id, !kural.Aktif));
    }

    // Ekle, güncelle ve pasife al için ortak hata yakalama.
    private void Calistir(Func<IslemSonucu> islem)
    {
        try
        {
            IslemSonucu sonuc = islem();
            lblMesaj.Text = sonuc.Mesaj;
            if (sonuc.Basarili)
                Yenile();
        }
        catch (Exception hata)
        {
            lblMesaj.Text = HataMesaji.Cevir(hata);
        }
    }
}
