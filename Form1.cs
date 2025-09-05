using System;
using System.Windows.Forms;

namespace pethotelrevisi
{
    public partial class Form1 : Form
    {
        private const int harga_per_hari = 45000;

        public Form1()
        {
            InitializeComponent();

            // Tidak perlu isi cbdays dari kode karena sudah di-designer

            // Event handler
            cbdays.SelectedIndexChanged += hitungtotal;
            txtbayar.TextChanged += hitungkembali;
        }

        private void hitungtotal(object sender, EventArgs e)
        {
            if (cbdays.SelectedItem == null)
            {
                txttotal.Text = "0";
                txtkembali.Text = "0";
                return;
            }

            if (int.TryParse(cbdays.SelectedItem.ToString(), out int hari))
            {
                int total = hari * harga_per_hari;
                txttotal.Text = total.ToString();

                // Hitung kembalian langsung kalau bayar sudah diisi
                hitungkembali(null, null);
            }
            else
            {
                txttotal.Text = "0";
                txtkembali.Text = "0";
            }
        }

        private void hitungkembali(object sender, EventArgs e)
        {
            if (int.TryParse(txtbayar.Text, out int bayar) && int.TryParse(txttotal.Text, out int total))
            {
                int kembali = bayar - total;

                // Tampilkan kembalian walau minus
                txtkembali.Text = kembali.ToString();
            }
            else
            {
                txtkembali.Text = "0";
            }
        }
    }
}
