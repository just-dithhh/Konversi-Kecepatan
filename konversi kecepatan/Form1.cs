using System;
using System.Windows.Forms;

namespace konversi_kecepatan
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent(); // ini dipanggil dari Designer
        }

        private void btnHitung_Click(object sender, EventArgs e)
        {
            txtHasil.Clear();

            // Validasi input
            if (!double.TryParse(txtKecepatan.Text, out var kecepatan))
            {
                MessageBox.Show("Kecepatan harus angka.", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // Jari-jari saat ini belum dipakai (sesuai desain kamu ada input jari-jari)
            // kalau mau dipakai buat kecepatan sudut, bisa ditambah
            _ = double.TryParse(txtJariJari.Text, out var jariJari);

            double hasil;

            if (rbKm.Checked)
            {
                hasil = kecepatan; // default sudah km/jam
                txtHasil.Text = $"Kecepatan: {hasil:F2} km/jam";
            }
            else if (rbMil.Checked)
            {
                hasil = kecepatan / 1.609; // konversi ke mil/jam
                txtHasil.Text = $"Kecepatan: {hasil:F2} mil/jam";
            }
            else if (rbKnot.Checked)
            {
                hasil = kecepatan / 1.852; // konversi ke knot
                txtHasil.Text = $"Kecepatan: {hasil:F2} knot";
            }
            else
            {
                MessageBox.Show("Pilih satuan konversi dulu.", "Peringatan",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void txtHasil_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
