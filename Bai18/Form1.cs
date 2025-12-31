using System;
using System.Data;
using System.Windows.Forms;

namespace Example18
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        // NHẬP SỐ
        private void Number_Click(object sender, EventArgs e)
        {
            Button btn = sender as Button;
            txtDisplay.Text += btn.Text;
        }

        // NHẬP PHÉP TOÁN
        private void Operator_Click(object sender, EventArgs e)
        {
            Button btn = sender as Button;
            txtDisplay.Text += btn.Text;
        }

        // DẤU CHẤM
        private void Dot_Click(object sender, EventArgs e)
        {
            txtDisplay.Text += ".";
        }

        // TÍNH TOÁN
        private void btnEqual_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtDisplay.Text))
                {
                    MessageBox.Show("Chưa nhập biểu thức");
                    return;
                }

                // Không cho kết thúc bằng toán tử
                char last = txtDisplay.Text[^1];
                if (last == '+' || last == '*' || last == '.')
                {
                    MessageBox.Show("Biểu thức không hợp lệ");
                    return;
                }

                var result = new DataTable().Compute(txtDisplay.Text, null);
                txtDisplay.Text = result.ToString();
            }
            catch
            {
                MessageBox.Show("Lỗi tính toán!");
                txtDisplay.Clear();
            }
        }

    }
}
