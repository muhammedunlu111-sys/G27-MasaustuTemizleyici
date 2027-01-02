using System.Drawing;
using System.Windows.Forms;

namespace Temizleyici.UI;

partial class AnaForm
{
    private TextBox txtKlasor;
    private Button btnGozat;
    private Button btnOnizle;
    private Button btnUygula;
    private Button btnKurallar;
    private Button btnGecmis;
    private DataGridView dgvPlanlar;
    private Label lblMesaj;

    private void InitializeComponent()
    {
        txtKlasor = new TextBox();
        btnGozat = new Button();
        btnOnizle = new Button();
        btnUygula = new Button();
        btnKurallar = new Button();
        btnGecmis = new Button();
        dgvPlanlar = new DataGridView();
        lblMesaj = new Label();
        SuspendLayout();

        txtKlasor.Location = new Point(12, 16);
        txtKlasor.Size = new Size(640, 23);
        txtKlasor.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        txtKlasor.PlaceholderText = "Düzenlenecek klasör";
        txtKlasor.TextChanged += TxtKlasor_TextChanged;

        btnGozat.Location = new Point(664, 12);
        btnGozat.Size = new Size(124, 30);
        btnGozat.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        btnGozat.Text = "Gözat...";
        btnGozat.Click += BtnGozat_Click;

        btnOnizle.Location = new Point(12, 52);
        btnOnizle.Size = new Size(120, 32);
        btnOnizle.Text = "Önizle";
        btnOnizle.Click += BtnOnizle_Click;

        btnUygula.Location = new Point(140, 52);
        btnUygula.Size = new Size(120, 32);
        btnUygula.Text = "Uygula";
        btnUygula.Enabled = false;
        btnUygula.Click += BtnUygula_Click;

        btnKurallar.Location = new Point(540, 52);
        btnKurallar.Size = new Size(120, 32);
        btnKurallar.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        btnKurallar.Text = "Kurallar";
        btnKurallar.Click += BtnKurallar_Click;

        btnGecmis.Location = new Point(668, 52);
        btnGecmis.Size = new Size(120, 32);
        btnGecmis.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        btnGecmis.Text = "Geçmiş";
        btnGecmis.Click += BtnGecmis_Click;

        dgvPlanlar.Location = new Point(12, 96);
        dgvPlanlar.Size = new Size(776, 312);
        dgvPlanlar.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;

        lblMesaj.Location = new Point(12, 418);
        lblMesaj.Size = new Size(776, 24);
        lblMesaj.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        lblMesaj.Text = "Klasör seçip Önizle'ye basın.";

        ClientSize = new Size(800, 450);
        MinimumSize = new Size(700, 420);
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Masaüstü Temizleyici";
        Controls.AddRange(new Control[] { txtKlasor, btnGozat, btnOnizle, btnUygula,
            btnKurallar, btnGecmis, dgvPlanlar, lblMesaj });
        // Windows ölçeklendirmesi büyükse (%125, %150...) form da birlikte büyür.
        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
        ResumeLayout(false);
        PerformLayout();
    }
}
