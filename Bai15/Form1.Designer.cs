namespace Example15
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.Label lblName;
        private System.Windows.Forms.TextBox txtName;
        private System.Windows.Forms.NumericUpDown numAge;
        private System.Windows.Forms.CheckBox checkBox1;
        private System.Windows.Forms.RadioButton radioButton1;
        private System.Windows.Forms.ComboBox comboBox1;
        private System.Windows.Forms.DateTimePicker dateTimePicker1;
        private System.Windows.Forms.ListBox listBox1;
        private System.Windows.Forms.Button btnOK;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.lblName = new System.Windows.Forms.Label();
            this.txtName = new System.Windows.Forms.TextBox();
            this.numAge = new System.Windows.Forms.NumericUpDown();
            this.checkBox1 = new System.Windows.Forms.CheckBox();
            this.radioButton1 = new System.Windows.Forms.RadioButton();
            this.comboBox1 = new System.Windows.Forms.ComboBox();
            this.dateTimePicker1 = new System.Windows.Forms.DateTimePicker();
            this.listBox1 = new System.Windows.Forms.ListBox();
            this.btnOK = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.numAge)).BeginInit();
            this.SuspendLayout();

            // LABEL NAME
            this.lblName.AutoSize = true;
            this.lblName.Location = new System.Drawing.Point(20, 20);
            this.lblName.Text = "Name";

            // TEXTBOX NAME
            this.txtName.Location = new System.Drawing.Point(80, 17);
            this.txtName.Size = new System.Drawing.Size(150, 23);
            this.txtName.Text = " ";

            // NUMERIC AGE
            this.numAge.Location = new System.Drawing.Point(250, 17);
            this.numAge.Size = new System.Drawing.Size(60, 23);

            // CHECKBOX
            this.checkBox1.Location = new System.Drawing.Point(20, 55);
            this.checkBox1.Text = "checkBox1";

            // RADIOBUTTON
            this.radioButton1.Location = new System.Drawing.Point(130, 55);
            this.radioButton1.Text = "radioButton1";

            // COMBOBOX
            this.comboBox1.Location = new System.Drawing.Point(20, 85);
            this.comboBox1.Size = new System.Drawing.Size(290, 23);

            // DATETIMEPICKER
            this.dateTimePicker1.Location = new System.Drawing.Point(20, 120);
            this.dateTimePicker1.Size = new System.Drawing.Size(290, 23);

            // LISTBOX
            this.listBox1.Location = new System.Drawing.Point(20, 155);
            this.listBox1.Size = new System.Drawing.Size(120, 100);
            this.listBox1.Items.AddRange(new object[]
            {
                "A", "B", "C", "D", "E", "F"
            });

            // BUTTON OK
            this.btnOK.Location = new System.Drawing.Point(140, 270);
            this.btnOK.Size = new System.Drawing.Size(80, 30);
            this.btnOK.Text = "OK";
            this.btnOK.Click += new System.EventHandler(this.btnOK_Click);

            // FORM
            this.ClientSize = new System.Drawing.Size(360, 320);
            this.Controls.Add(this.lblName);
            this.Controls.Add(this.txtName);
            this.Controls.Add(this.numAge);
            this.Controls.Add(this.checkBox1);
            this.Controls.Add(this.radioButton1);
            this.Controls.Add(this.comboBox1);
            this.Controls.Add(this.dateTimePicker1);
            this.Controls.Add(this.listBox1);
            this.Controls.Add(this.btnOK);
            this.Text = "Form1";

            ((System.ComponentModel.ISupportInitialize)(this.numAge)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}
