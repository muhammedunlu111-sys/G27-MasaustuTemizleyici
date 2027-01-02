using System.Drawing;
using System.Windows.Forms;

namespace Temizleyici.UI;

partial class GecmisForm
{
    private TextBox txtArama;
    private DataGridView dgvOturumlar;
    private DataGridView dgvKayitlar;
    private Button btnGeriAl;
    private Label lblMesaj;

    private void InitializeComponent()
    {
        txtArama = new TextBox();
        dgvOturumlar = new DataGridView();
        dgvKayitlar = new DataGridView();
        btnGeriAl = new Button();
        lblMesaj = new Label();
        SuspendLayout();

        txtArama.Location = new Point(12, 12);
        txtArama.Size = new Size(360, 23);
        txtArama.PlaceholderText = "Klasör veya dosya adı ara";
        txtArama.TextChanged += TxtArama_TextChanged;

        dgvOturumlar.Location = new Point(12, 44);
        dgvOturumlar.Size = new Size(776, 160);
        dgvOturumlar.SelectionChanged += DgvOturumlar_SelectionChanged;

        dgvKayitlar.Location = new Point(12, 214);
        dgvKayitlar.Size = new Size(776, 196);

        btnGeriAl.Location = new Point(12, 420);
        btnGeriAl.Size = new Size(160, 32);
        btnGeriAl.Text = "Seçili işlemi geri al";
        btnGeriAl.Click += BtnGeriAl_Click;

        lblMesaj.Location = new Point(184, 427);
        lblMesaj.Size = new Size(604, 40);

        ClientSize = new Size(800, 470);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        StartPosition = FormStartPosition.CenterParent;
        Text = "İşlem geçmişi";
        Controls.AddRange(new Control[] { txtArama, dgvOturumlar, dgvKayitlar, btnGeriAl, lblMesaj });
        // Windows ölçeklendirmesi büyükse (%125, %150...) form da birlikte büyür.
        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
        ResumeLayout(false);
        PerformLayout();
    }
}
