namespace Example18
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.TextBox txtDisplay;
        private System.Windows.Forms.Button btn0;
        private System.Windows.Forms.Button btn1;
        private System.Windows.Forms.Button btn2;
        private System.Windows.Forms.Button btn3;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.Button btnMul;
        private System.Windows.Forms.Button btnDot;
        private System.Windows.Forms.Button btnEqual;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null)
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.txtDisplay = new System.Windows.Forms.TextBox();
            this.btn0 = new System.Windows.Forms.Button();
            this.btn1 = new System.Windows.Forms.Button();
            this.btn2 = new System.Windows.Forms.Button();
            this.btn3 = new System.Windows.Forms.Button();
            this.btnAdd = new System.Windows.Forms.Button();
            this.btnMul = new System.Windows.Forms.Button();
            this.btnDot = new System.Windows.Forms.Button();
            this.btnEqual = new System.Windows.Forms.Button();
            this.SuspendLayout();

            // DISPLAY
            this.txtDisplay.Font = new System.Drawing.Font("Segoe UI", 18F);
            this.txtDisplay.Location = new System.Drawing.Point(12, 12);
            this.txtDisplay.Size = new System.Drawing.Size(260, 39);
            this.txtDisplay.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;

            // BUTTONS NUMBER
            this.btn0.Location = new System.Drawing.Point(12, 70);
            this.btn0.Size = new System.Drawing.Size(60, 50);
            this.btn0.Text = "0";
            this.btn0.Click += new System.EventHandler(this.Number_Click);

            this.btn1.Location = new System.Drawing.Point(78, 70);
            this.btn1.Size = new System.Drawing.Size(60, 50);
            this.btn1.Text = "1";
            this.btn1.Click += new System.EventHandler(this.Number_Click);

            this.btn2.Location = new System.Drawing.Point(144, 70);
            this.btn2.Size = new System.Drawing.Size(60, 50);
            this.btn2.Text = "2";
            this.btn2.Click += new System.EventHandler(this.Number_Click);

            this.btn3.Location = new System.Drawing.Point(210, 70);
            this.btn3.Size = new System.Drawing.Size(60, 50);
            this.btn3.Text = "3";
            this.btn3.Click += new System.EventHandler(this.Number_Click);

            // OPERATORS
            this.btnAdd.Location = new System.Drawing.Point(12, 130);
            this.btnAdd.Size = new System.Drawing.Size(60, 50);
            this.btnAdd.Text = "+";
            this.btnAdd.Click += new System.EventHandler(this.Operator_Click);

            this.btnMul.Location = new System.Drawing.Point(78, 130);
            this.btnMul.Size = new System.Drawing.Size(60, 50);
            this.btnMul.Text = "*";
            this.btnMul.Click += new System.EventHandler(this.Operator_Click);

            this.btnDot.Location = new System.Drawing.Point(144, 130);
            this.btnDot.Size = new System.Drawing.Size(60, 50);
            this.btnDot.Text = ".";
            this.btnDot.Click += new System.EventHandler(this.Dot_Click);

            this.btnEqual.Location = new System.Drawing.Point(210, 130);
            this.btnEqual.Size = new System.Drawing.Size(60, 50);
            this.btnEqual.Text = "=";
            this.btnEqual.Click += new System.EventHandler(this.btnEqual_Click);

            // FORM
            this.ClientSize = new System.Drawing.Size(284, 200);
            this.Controls.Add(this.txtDisplay);
            this.Controls.Add(this.btn0);
            this.Controls.Add(this.btn1);
            this.Controls.Add(this.btn2);
            this.Controls.Add(this.btn3);
            this.Controls.Add(this.btnAdd);
            this.Controls.Add(this.btnMul);
            this.Controls.Add(this.btnDot);
            this.Controls.Add(this.btnEqual);
            this.Text = "Simple Calculator";

            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}
