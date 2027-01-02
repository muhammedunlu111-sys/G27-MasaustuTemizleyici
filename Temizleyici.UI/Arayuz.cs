using System.Drawing;
using System.Windows.Forms;

namespace Temizleyici.UI;

// Üç formda tekrar eden denetim ayarları tek yerde.
internal static class Arayuz
{
    public static void TabloAyarla(DataGridView tablo)
    {
        tablo.ReadOnly = true;
        tablo.AllowUserToAddRows = false;
        tablo.AllowUserToDeleteRows = false;
        tablo.RowHeadersVisible = false;
        tablo.MultiSelect = false;
        tablo.AutoGenerateColumns = false;
        tablo.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        tablo.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        tablo.BackgroundColor = Color.White;
    }

    // ozellik: listedeki nesnenin hangi özelliği bu sütunda görünecek.
    public static void SutunEkle(DataGridView tablo, string baslik, string ozellik, int genislik = 100)
    {
        tablo.Columns.Add(new DataGridViewTextBoxColumn
        {
            HeaderText = baslik,
            DataPropertyName = ozellik,
            FillWeight = genislik
        });
    }
}
