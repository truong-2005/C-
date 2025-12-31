using System;
using System.Windows.Forms;

namespace Example15
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();

            // CHO PHÉP PHÓNG TO – THU NHỎ – ĐÓNG
            this.FormBorderStyle = FormBorderStyle.Sizable;
            this.MaximizeBox = true;
            this.MinimizeBox = true;
            this.ControlBox = true;
        }

        private void btnOK_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtName.Text))
            {
                MessageBox.Show(
                    "Vui lòng nhập họ và tên",
                    "Lỗi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                txtName.Focus();
                return;
            }

            MessageBox.Show(
                "Họ và tên: " + txtName.Text,
                "Thông báo",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
            );
        }
    }
}
