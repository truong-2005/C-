using System;
using System.Windows.Forms;

namespace Example02
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnTinh_Click(object sender, EventArgs e)
        {
            // Kiểm tra họ tên
            if (string.IsNullOrWhiteSpace(txtName.Text))
            {
                MessageBox.Show("Vui lòng nhập họ tên!");
                txtName.Focus();
                return;
            }

            string xungHo = radNam.Checked ? "Ông" : "Bà";
            int giam = 0;

            if (chkGiamGia.Checked)
            {
                int.TryParse(txtGiamGia.Text, out giam);
            }

            txtResult.Text = $"{xungHo} {txtName.Text} được giảm {giam}%";
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void txtGiamGia_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
