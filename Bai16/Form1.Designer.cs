namespace Example16
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.Label lblYear;
        private System.Windows.Forms.Label lblPhone;
        private System.Windows.Forms.NumericUpDown numYear;
        private System.Windows.Forms.TextBox txtPhone;
        private System.Windows.Forms.Button btnOK;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            lblYear = new Label();
            lblPhone = new Label();
            numYear = new NumericUpDown();
            txtPhone = new TextBox();
            btnOK = new Button();
            ((System.ComponentModel.ISupportInitialize)numYear).BeginInit();
            SuspendLayout();
            // 
            // lblYear
            // 
            lblYear.AutoSize = true;
            lblYear.Location = new Point(20, 20);
            lblYear.Name = "lblYear";
            lblYear.Size = new Size(37, 20);
            lblYear.TabIndex = 0;
            lblYear.Text = "Year";
            // 
            // lblPhone
            // 
            lblPhone.AutoSize = true;
            lblPhone.Location = new Point(20, 55);
            lblPhone.Name = "lblPhone";
            lblPhone.Size = new Size(108, 20);
            lblPhone.TabIndex = 2;
            lblPhone.Text = "Phone Number";
            lblPhone.Click += lblPhone_Click;
            // 
            // numYear
            // 
            numYear.Location = new Point(110, 18);
            numYear.Maximum = new decimal(new int[] { 2100, 0, 0, 0 });
            numYear.Minimum = new decimal(new int[] { 1900, 0, 0, 0 });
            numYear.Name = "numYear";
            numYear.Size = new Size(120, 27);
            numYear.TabIndex = 1;
            numYear.Value = new decimal(new int[] { 2024, 0, 0, 0 });
            // 
            // txtPhone
            // 
            txtPhone.Location = new Point(138, 52);
            txtPhone.Name = "txtPhone";
            txtPhone.Size = new Size(150, 27);
            txtPhone.TabIndex = 3;
            // 
            // btnOK
            // 
            btnOK.Location = new Point(110, 90);
            btnOK.Name = "btnOK";
            btnOK.Size = new Size(80, 30);
            btnOK.TabIndex = 4;
            btnOK.Text = "OK";
            btnOK.Click += btnOK_Click;
            // 
            // Form1
            // 
            ClientSize = new Size(300, 140);
            Controls.Add(lblYear);
            Controls.Add(numYear);
            Controls.Add(lblPhone);
            Controls.Add(txtPhone);
            Controls.Add(btnOK);
            Name = "Form1";
            Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)numYear).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }
    }
}
