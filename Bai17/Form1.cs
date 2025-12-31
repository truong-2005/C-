using System;
using System.Windows.Forms;

namespace Example17
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            this.AutoScaleMode = AutoScaleMode.Font;
            this.StartPosition = FormStartPosition.CenterScreen;
        }

        // HÀM DÙNG CHUNG ĐỂ LẤY SỐ
        private bool GetNumbers(out double x, out double y)
        {
            if (!double.TryParse(txtX.Text, out x))
            {
                MessageBox.Show("Số x không hợp lệ");
                txtX.Focus();
                y = 0;
                return false;
            }

            if (!double.TryParse(txtY.Text, out y))
            {
                MessageBox.Show("Số y không hợp lệ");
                txtY.Focus();
                return false;
            }

            return true;
        }

        // CỘNG
        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (GetNumbers(out double x, out double y))
                txtResult.Text = (x + y).ToString();
        }

        // NHÂN
        private void btnMultiply_Click(object sender, EventArgs e)
        {
            if (GetNumbers(out double x, out double y))
                txtResult.Text = (x * y).ToString();
        }
        private void btnSubtract_Click(object sender, EventArgs e)
        {
            if (GetNumbers(out double x, out double y))
                txtResult.Text = (x - y).ToString();
        }

        private void btnDivide_Click(object sender, EventArgs e)
        {
            if (GetNumbers(out double x, out double y))
            {
                if (y == 0)
                {
                    MessageBox.Show("Không thể chia cho 0");
                    txtY.Focus();
                    return;
                }

                txtResult.Text = (x / y).ToString();
            }
        }


        // THOÁT
        private void btnExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
