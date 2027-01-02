using System.Drawing;
using System.Windows.Forms;

namespace Temizleyici.UI;

partial class KuralForm
{
    private TextBox txtArama;
    private CheckBox chkPasifler;
    private DataGridView dgvKurallar;
    private Label lblTur;
    private ComboBox cmbTur;
    private Label lblDeger;
    private TextBox txtDeger;
    private Label lblHedef;
    private TextBox txtHedef;
    private Label lblOncelik;
    private NumericUpDown numOncelik;
    private Button btnEkle;
    private Button btnGuncelle;
    private Button btnAktiflik;
    private Label lblMesaj;

    private void InitializeComponent()
    {
        txtArama = new TextBox();
        chkPasifler = new CheckBox();
        dgvKurallar = new DataGridView();
        lblTur = new Label();
        cmbTur = new ComboBox();
        lblDeger = new Label();
        txtDeger = new TextBox();
        lblHedef = new Label();
        txtHedef = new TextBox();
        lblOncelik = new Label();
        numOncelik = new NumericUpDown();
        btnEkle = new Button();
        btnGuncelle = new Button();
        btnAktiflik = new Button();
        lblMesaj = new Label();
        SuspendLayout();

        txtArama.Location = new Point(12, 12);
        txtArama.Size = new Size(300, 23);
        txtArama.PlaceholderText = "Değer veya hedef klasör ara";
        txtArama.TextChanged += Filtre_Degisti;

        chkPasifler.Location = new Point(330, 12);
        chkPasifler.Size = new Size(200, 24);
        chkPasifler.Text = "Pasifleri de göster";
        chkPasifler.CheckedChanged += Filtre_Degisti;

        dgvKurallar.Location = new Point(12, 44);
        dgvKurallar.Size = new Size(676, 236);
        dgvKurallar.CellClick += DgvKurallar_CellClick;

        lblTur.Location = new Point(12, 292);
        lblTur.Size = new Size(120, 20);
        lblTur.Text = "Tür";
        cmbTur.Location = new Point(12, 314);
        cmbTur.Size = new Size(120, 23);
        cmbTur.DropDownStyle = ComboBoxStyle.DropDownList;

        lblDeger.Location = new Point(144, 292);
        lblDeger.Size = new Size(200, 20);
        lblDeger.Text = "Değer (uzantı, kelime, gün)";
        txtDeger.Location = new Point(144, 314);
        txtDeger.Size = new Size(200, 23);

        lblHedef.Location = new Point(356, 292);
        lblHedef.Size = new Size(200, 20);
        lblHedef.Text = "Hedef klasör";
        txtHedef.Location = new Point(356, 314);
        txtHedef.Size = new Size(200, 23);

        lblOncelik.Location = new Point(568, 292);
        lblOncelik.Size = new Size(120, 20);
        lblOncelik.Text = "Öncelik (1 önce)";
        numOncelik.Location = new Point(568, 314);
        numOncelik.Size = new Size(120, 23);
        numOncelik.Minimum = 1;
        numOncelik.Maximum = 100;
        numOncelik.Value = 10;

        btnEkle.Location = new Point(12, 350);
        btnEkle.Size = new Size(120, 32);
        btnEkle.Text = "Ekle";
        btnEkle.Click += BtnEkle_Click;

        btnGuncelle.Location = new Point(144, 350);
        btnGuncelle.Size = new Size(120, 32);
        btnGuncelle.Text = "Güncelle";
        btnGuncelle.Click += BtnGuncelle_Click;

        btnAktiflik.Location = new Point(276, 350);
        btnAktiflik.Size = new Size(160, 32);
        btnAktiflik.Text = "Pasife al / Aktif et";
        btnAktiflik.Click += BtnAktiflik_Click;

        lblMesaj.Location = new Point(12, 392);
        lblMesaj.Size = new Size(676, 40);

        ClientSize = new Size(700, 440);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        StartPosition = FormStartPosition.CenterParent;
        Text = "Kurallar";
        Controls.AddRange(new Control[] { txtArama, chkPasifler, dgvKurallar, lblTur, cmbTur,
            lblDeger, txtDeger, lblHedef, txtHedef, lblOncelik, numOncelik,
            btnEkle, btnGuncelle, btnAktiflik, lblMesaj });
        // Windows ölçeklendirmesi büyükse (%125, %150...) form da birlikte büyür.
        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
        ResumeLayout(false);
        PerformLayout();
    }
}
