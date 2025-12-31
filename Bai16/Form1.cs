using System;
using System.Linq;
using System.Windows.Forms;

namespace Example16
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnOK_Click(object sender, EventArgs e)
        {
            int year = (int)numYear.Value;

            if (string.IsNullOrWhiteSpace(txtPhone.Text))
            {
                MessageBox.Show("Vui lòng nhập số điện thoại");
                txtPhone.Focus();
                return;
            }

            if (!txtPhone.Text.All(char.IsDigit))
            {
                MessageBox.Show("Số điện thoại chỉ được nhập số");
                txtPhone.Focus();
                return;
            }

            MessageBox.Show(
                $"Year: {year}\nPhone: {txtPhone.Text}",
                "Thông tin hợp lệ"
            );
        }

        private void lblPhone_Click(object sender, EventArgs e)
        {

        }
    }
}
