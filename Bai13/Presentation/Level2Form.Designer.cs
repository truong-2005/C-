using System;
using System.Drawing;
using System.Windows.Forms;

namespace Example13.Presentation
{
    partial class Level2Form
    {
        private System.ComponentModel.IContainer components = null;
        private Label lblLevel;
        private Button btnNext;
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
            btnNext = new Button();
            btnBack = new Button();
            SuspendLayout();

            // Form
            BackColor = Color.DarkBlue;
            ClientSize = new Size(900, 600);
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Level 2";

            // Label
            lblLevel.Text = "LEVEL 2";
            lblLevel.Font = new Font("Arial Black", 40F, FontStyle.Bold);
            lblLevel.ForeColor = Color.White;
            lblLevel.Dock = DockStyle.Top;
            lblLevel.Height = 200;
            lblLevel.TextAlign = ContentAlignment.MiddleCenter;

            // Button Back
            btnBack.Text = "BACK";
            btnBack.Font = new Font("Arial", 14F, FontStyle.Bold);
            btnBack.Size = new Size(150, 60);
            btnBack.Location = new Point(200, 400);
            btnBack.Click += BtnBack_Click;

            // Button Next
            btnNext.Text = "NEXT";
            btnNext.Font = new Font("Arial", 14F, FontStyle.Bold);
            btnNext.Size = new Size(150, 60);
            btnNext.Location = new Point(550, 400);
            btnNext.Click += BtnNext_Click;

            Controls.Add(btnBack);
            Controls.Add(btnNext);
            Controls.Add(lblLevel);
            ResumeLayout(false);
        }
    }
}
