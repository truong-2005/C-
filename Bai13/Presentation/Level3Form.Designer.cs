using System;
using System.Drawing;
using System.Windows.Forms;

namespace Example13.Presentation
{
    partial class Level3Form
    {
        private System.ComponentModel.IContainer components = null;
        private Label lblLevel;
        private Button btnExit;
        private Button btnBack;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null)
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            lblLevel = new Label();
            btnExit = new Button();
            btnBack = new Button();
            SuspendLayout();

            // Form
            BackColor = Color.Goldenrod;
            ClientSize = new Size(900, 600);
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Level 3";

            // Label
            lblLevel.Text = "LEVEL 3";
            lblLevel.Font = new Font("Arial Black", 40F, FontStyle.Bold);
            lblLevel.ForeColor = Color.Black;
            lblLevel.Dock = DockStyle.Top;
            lblLevel.Height = 200;
            lblLevel.TextAlign = ContentAlignment.MiddleCenter;

            // Button Back
            btnBack.Text = "BACK";
            btnBack.Font = new Font("Arial", 14F, FontStyle.Bold);
            btnBack.Size = new Size(150, 60);
            btnBack.Location = new Point(200, 400);
            btnBack.Click += BtnBack_Click;

            // Button Exit
            btnExit.Text = "EXIT";
            btnExit.Font = new Font("Arial", 14F, FontStyle.Bold);
            btnExit.Size = new Size(150, 60);
            btnExit.Location = new Point(550, 400);
            btnExit.Click += BtnExit_Click;

            Controls.Add(btnBack);
            Controls.Add(btnExit);
            Controls.Add(lblLevel);
            ResumeLayout(false);
        }
    }
}
