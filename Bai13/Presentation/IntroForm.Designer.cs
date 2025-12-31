using System.Drawing;
using System.Windows.Forms;

namespace Example13.Presentation
{
    partial class IntroForm
    {
        private System.ComponentModel.IContainer components = null;
        private Label lblTitle;
        private Label lblStart;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null)
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            lblTitle = new Label();
            lblStart = new Label();
            SuspendLayout();

            // Form
            AutoScaleMode = AutoScaleMode.None;
            BackColor = Color.Black;
            ClientSize = new Size(900, 600);
            FormBorderStyle = FormBorderStyle.None;
            StartPosition = FormStartPosition.CenterScreen;
            KeyPreview = true;
            KeyDown += IntroForm_KeyDown;

            // Title
            lblTitle.Text = "EGG CATCHER\nEX-AID";
            lblTitle.ForeColor = Color.Gold;
            lblTitle.Font = new Font("Arial Black", 36F, FontStyle.Bold);
            lblTitle.AutoSize = false;
            lblTitle.TextAlign = ContentAlignment.MiddleCenter;
            lblTitle.Dock = DockStyle.Top;
            lblTitle.Height = 250;

            // Start
            lblStart.Text = "PRESS ENTER TO START";
            lblStart.ForeColor = Color.White;
            lblStart.Font = new Font("Arial", 20F, FontStyle.Bold);
            lblStart.TextAlign = ContentAlignment.MiddleCenter;
            lblStart.Dock = DockStyle.Bottom;
            lblStart.Height = 150;

            Controls.Add(lblStart);
            Controls.Add(lblTitle);
            ResumeLayout(false);
        }
    }
}
