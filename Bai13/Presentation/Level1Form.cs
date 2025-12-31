using System;
using System.Windows.Forms;

namespace Example13.Presentation
{
    public partial class Level1Form : Form
    {
        public Level1Form()
        {
            InitializeComponent();
        }

        private void BtnNext_Click(object? sender, EventArgs e)
        {
            Hide();
            new Level2Form().Show();
        }
    }
}
