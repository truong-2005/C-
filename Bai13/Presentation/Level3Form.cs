using System;
using System.Windows.Forms;

namespace Example13.Presentation
{
    public partial class Level3Form : Form
    {
        public Level3Form()
        {
            InitializeComponent();
        }

        private void BtnBack_Click(object sender, EventArgs e)
        {
            Hide();
            new Level2Form().Show();
        }

        private void BtnExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
