using System;
using System.Windows.Forms;

namespace Example19
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        // Khi chọn ngành
        private void cbFaculty_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbFaculty.SelectedIndex != -1)
            {
                MessageBox.Show(
                    "Bạn đã chọn ngành: " + cbFaculty.SelectedItem.ToString(),
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );
            }
        }

        // Clear
        private void btnClear_Click(object sender, EventArgs e)
        {
            cbFaculty.SelectedIndex = -1;
        }

        // OK
        private void btnOK_Click(object sender, EventArgs e)
        {
            if (cbFaculty.SelectedIndex == -1)
            {
                MessageBox.Show("Vui lòng chọn ngành", "Lỗi");
                return;
            }

            MessageBox.Show("Ngành đã chọn: " + cbFaculty.Text);
        }
    }
}
