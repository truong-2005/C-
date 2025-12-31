namespace Example02
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.TextBox txtName;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.RadioButton radNam;
        private System.Windows.Forms.RadioButton radNu;
        private System.Windows.Forms.CheckBox chkGiamGia;
        private System.Windows.Forms.TextBox txtGiamGia;
        private System.Windows.Forms.TextBox txtResult;
        private System.Windows.Forms.Button btnTinh;
        private System.Windows.Forms.Button btnThoat;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            txtName = new TextBox();
            groupBox1 = new GroupBox();
            radNu = new RadioButton();
            radNam = new RadioButton();
            chkGiamGia = new CheckBox();
            txtGiamGia = new TextBox();
            txtResult = new TextBox();
            btnTinh = new Button();
            btnThoat = new Button();
            groupBox1.SuspendLayout();
            SuspendLayout();
            // 
            // txtName
            // 
            txtName.Location = new Point(20, 20);
            txtName.Name = "txtName";
            txtName.Size = new Size(260, 27);
            txtName.TabIndex = 0;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(radNu);
            groupBox1.Controls.Add(radNam);
            groupBox1.Location = new Point(20, 60);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(260, 60);
            groupBox1.TabIndex = 1;
            groupBox1.TabStop = false;
            groupBox1.Text = "Giới tính";
            // 
            // radNu
            // 
            radNu.Location = new Point(140, 25);
            radNu.Name = "radNu";
            radNu.Size = new Size(104, 24);
            radNu.TabIndex = 0;
            radNu.Text = "Nữ";
            // 
            // radNam
            // 
            radNam.Checked = true;
            radNam.Location = new Point(20, 25);
            radNam.Name = "radNam";
            radNam.Size = new Size(104, 24);
            radNam.TabIndex = 1;
            radNam.TabStop = true;
            radNam.Text = "Nam";
            // 
            // chkGiamGia
            // 
            chkGiamGia.Location = new Point(20, 140);
            chkGiamGia.Name = "chkGiamGia";
            chkGiamGia.Size = new Size(104, 24);
            chkGiamGia.TabIndex = 2;
            chkGiamGia.Text = "Giảm giá";
            // 
            // txtGiamGia
            // 
            txtGiamGia.Location = new Point(130, 138);
            txtGiamGia.Name = "txtGiamGia";
            txtGiamGia.Size = new Size(60, 27);
            txtGiamGia.TabIndex = 3;
            txtGiamGia.Text = "0";
            txtGiamGia.TextChanged += txtGiamGia_TextChanged;
            // 
            // txtResult
            // 
            txtResult.Location = new Point(20, 180);
            txtResult.Multiline = true;
            txtResult.Name = "txtResult";
            txtResult.Size = new Size(260, 60);
            txtResult.TabIndex = 4;
            // 
            // btnTinh
            // 
            btnTinh.Location = new Point(40, 260);
            btnTinh.Name = "btnTinh";
            btnTinh.Size = new Size(75, 23);
            btnTinh.TabIndex = 5;
            btnTinh.Text = "Tính tiền";
            btnTinh.Click += btnTinh_Click;
            // 
            // btnThoat
            // 
            btnThoat.Location = new Point(160, 260);
            btnThoat.Name = "btnThoat";
            btnThoat.Size = new Size(75, 23);
            btnThoat.TabIndex = 6;
            btnThoat.Text = "Thoát";
            btnThoat.Click += btnThoat_Click;
            // 
            // Form1
            // 
            ClientSize = new Size(300, 320);
            Controls.Add(txtName);
            Controls.Add(groupBox1);
            Controls.Add(chkGiamGia);
            Controls.Add(txtGiamGia);
            Controls.Add(txtResult);
            Controls.Add(btnTinh);
            Controls.Add(btnThoat);
            Name = "Form1";
            Text = "Form1";
            groupBox1.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }
    }
}
