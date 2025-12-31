namespace Example17
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.Label lblX;
        private System.Windows.Forms.Label lblY;
        private System.Windows.Forms.Label lblResult;
        private System.Windows.Forms.TextBox txtX;
        private System.Windows.Forms.TextBox txtY;
        private System.Windows.Forms.TextBox txtResult;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.Button btnMultiply;
        private System.Windows.Forms.Button btnExit;
        private System.Windows.Forms.Button btnSubtract;
        private System.Windows.Forms.Button btnDivide;


        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.lblX = new System.Windows.Forms.Label();
            this.lblY = new System.Windows.Forms.Label();
            this.lblResult = new System.Windows.Forms.Label();
            this.txtX = new System.Windows.Forms.TextBox();
            this.txtY = new System.Windows.Forms.TextBox();
            this.txtResult = new System.Windows.Forms.TextBox();
            this.btnAdd = new System.Windows.Forms.Button();
            this.btnMultiply = new System.Windows.Forms.Button();
            this.btnExit = new System.Windows.Forms.Button();
            this.txtX.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            this.txtY.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            this.txtResult.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;


            this.SuspendLayout();

            // LABEL X
            this.lblX.AutoSize = true;
            this.lblX.Location = new System.Drawing.Point(20, 20);
            this.lblX.Text = "Số x";

            // TEXTBOX X
            this.txtX.Location = new System.Drawing.Point(90, 17);
            this.txtX.Size = new System.Drawing.Size(180, 23);

            // LABEL Y
            this.lblY.AutoSize = true;
            this.lblY.Location = new System.Drawing.Point(20, 55);
            this.lblY.Text = "Số y";

            // TEXTBOX Y
            this.txtY.Location = new System.Drawing.Point(90, 52);
            this.txtY.Size = new System.Drawing.Size(180, 23);

            // LABEL RESULT
            this.lblResult.AutoSize = true;
            this.lblResult.Location = new System.Drawing.Point(20, 90);
            this.lblResult.Text = "Kết quả";

            // TEXTBOX RESULT
            this.txtResult.Location = new System.Drawing.Point(90, 87);
            this.txtResult.Size = new System.Drawing.Size(180, 23);
            this.txtResult.ReadOnly = true;

            // BUTTON ADD
            this.btnAdd.Location = new System.Drawing.Point(20, 130);
            this.btnAdd.Size = new System.Drawing.Size(75, 30);
            this.btnAdd.Text = "Cộng";
            this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);

            // BUTTON MULTIPLY
            this.btnMultiply.Location = new System.Drawing.Point(110, 130);
            this.btnMultiply.Size = new System.Drawing.Size(75, 30);
            this.btnMultiply.Text = "Nhân";
            this.btnMultiply.Click += new System.EventHandler(this.btnMultiply_Click);

            // BUTTON TRỪ
            this.btnSubtract = new System.Windows.Forms.Button();
            this.btnSubtract.Location = new System.Drawing.Point(20, 170);
            this.btnSubtract.Size = new System.Drawing.Size(75, 30);
            this.btnSubtract.Text = "Trừ";
            this.btnSubtract.Click += new System.EventHandler(this.btnSubtract_Click);

            // BUTTON CHIA
            this.btnDivide = new System.Windows.Forms.Button();
            this.btnDivide.Location = new System.Drawing.Point(110, 170);
            this.btnDivide.Size = new System.Drawing.Size(75, 30);
            this.btnDivide.Text = "Chia";
            this.btnDivide.Click += new System.EventHandler(this.btnDivide_Click);



            // BUTTON EXIT
            this.btnExit.Location = new System.Drawing.Point(195, 130);
            this.btnExit.Size = new System.Drawing.Size(75, 30);
            this.btnExit.Text = "Thoát";
            this.btnExit.Click += new System.EventHandler(this.btnExit_Click);

            // FORM
            this.ClientSize = new System.Drawing.Size(360, 260);
            this.MinimumSize = new System.Drawing.Size(360, 260);
            this.Controls.Add(this.lblX);
            this.Controls.Add(this.txtX);
            this.Controls.Add(this.lblY);
            this.Controls.Add(this.txtY);
            this.Controls.Add(this.lblResult);
            this.Controls.Add(this.txtResult);
            this.Controls.Add(this.btnAdd);
            this.Controls.Add(this.btnMultiply);
            this.Controls.Add(this.btnExit);
            this.Controls.Add(this.btnSubtract);
            this.Controls.Add(this.btnDivide);
            this.txtX.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            this.txtY.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            this.txtResult.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            this.btnAdd.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            this.btnSubtract.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            this.btnMultiply.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            this.btnDivide.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            this.btnExit.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;


            this.Text = "Calculator";

            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}
