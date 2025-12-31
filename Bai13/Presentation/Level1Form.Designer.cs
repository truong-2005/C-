using System.Drawing;
using System.Windows.Forms;

namespace Example13.Presentation
{
    partial class Level1Form
    {
        private System.ComponentModel.IContainer components = null;
        private Label lblLevel;
        private Button btnNext;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null)
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            lblLevel = new Label();
            btnNext = new Button();
            SuspendLayout();

            // Form
            BackColor = Color.DarkGreen;
            ClientSize = new Size(900, 600);
            StartPosition = FormStartPosition.CenterScreen;

            // Label
            lblLevel.Text = "LEVEL 1";
            lblLevel.ForeColor = Color.White;
            lblLevel.Font = new Font("Arial Black", 40F, FontStyle.Bold);
            lblLevel.Dock = DockStyle.Top;
            lblLevel.Height = 200;
            lblLevel.TextAlign = ContentAlignment.MiddleCenter;

            // Button
            btnNext.Text = "NEXT";
            btnNext.Font = new Font("Arial", 16F, FontStyle.Bold);
            btnNext.Size = new Size(150, 60);
            btnNext.Location = new Point(375, 400);
            btnNext.Click += BtnNext_Click;

            Controls.Add(btnNext);
            Controls.Add(lblLevel);
            ResumeLayout(false);
        }
    }
}
