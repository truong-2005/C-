namespace Example19
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.ComboBox cbFaculty;
        private System.Windows.Forms.Button btnClear;
        private System.Windows.Forms.Button btnOK;
        private System.Windows.Forms.Label lblFaculty;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.cbFaculty = new System.Windows.Forms.ComboBox();
            this.btnClear = new System.Windows.Forms.Button();
            this.btnOK = new System.Windows.Forms.Button();
            this.lblFaculty = new System.Windows.Forms.Label();
            this.SuspendLayout();

            // LABEL
            this.lblFaculty.AutoSize = true;
            this.lblFaculty.Location = new System.Drawing.Point(12, 15);
            this.lblFaculty.Text = "Ngành học:";

            // COMBOBOX
            this.cbFaculty.FormattingEnabled = true;
            this.cbFaculty.Items.AddRange(new object[] {
                "Công nghệ thông tin",
                "Ngoại ngữ",
                "Quản trị kinh doanh",
                "Cơ khí",
                "Điện",
                "Cơ khí động lực"
            });
            this.cbFaculty.Location = new System.Drawing.Point(90, 12);
            this.cbFaculty.Size = new System.Drawing.Size(200, 23);
            this.cbFaculty.SelectedIndexChanged += new System.EventHandler(this.cbFaculty_SelectedIndexChanged);

            // BUTTON CLEAR
            this.btnClear.Location = new System.Drawing.Point(90, 50);
            this.btnClear.Size = new System.Drawing.Size(80, 30);
            this.btnClear.Text = "Clear";
            this.btnClear.Click += new System.EventHandler(this.btnClear_Click);

            // BUTTON OK
            this.btnOK.Location = new System.Drawing.Point(210, 50);
            this.btnOK.Size = new System.Drawing.Size(80, 30);
            this.btnOK.Text = "OK";
            this.btnOK.Click += new System.EventHandler(this.btnOK_Click);

            // FORM
            this.ClientSize = new System.Drawing.Size(320, 100);
            this.Controls.Add(this.lblFaculty);
            this.Controls.Add(this.cbFaculty);
            this.Controls.Add(this.btnClear);
            this.Controls.Add(this.btnOK);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.Text = "ComboBox Article";
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}
