using System;
using System.Windows.Forms;

namespace Example13.Presentation
{
    public partial class Level2Form : Form
    {
        public Level2Form()
        {
            InitializeComponent();
        }

        private void BtnBack_Click(object sender, EventArgs e)
        {
            Hide();
            new Level1Form().Show();
        }

        private void BtnNext_Click(object sender, EventArgs e)
        {
            Hide();
            new Level3Form().Show();
        }
    }
}
