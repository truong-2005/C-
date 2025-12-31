namespace Example03
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.DateTimePicker dtpFull;
        private System.Windows.Forms.DateTimePicker dtpDate;
        private System.Windows.Forms.DateTimePicker dtpTime;
        private System.Windows.Forms.DateTimePicker dtpShort;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.dtpFull = new System.Windows.Forms.DateTimePicker();
            this.dtpDate = new System.Windows.Forms.DateTimePicker();
            this.dtpTime = new System.Windows.Forms.DateTimePicker();
            this.dtpShort = new System.Windows.Forms.DateTimePicker();
            this.SuspendLayout();

            // dtpFull - Thứ + ngày
            this.dtpFull.Location = new System.Drawing.Point(20, 20);
            this.dtpFull.Size = new System.Drawing.Size(250, 23);
            this.dtpFull.Format = System.Windows.Forms.DateTimePickerFormat.Long;

            // dtpDate - dd/MM/yyyy
            this.dtpDate.Location = new System.Drawing.Point(20, 60);
            this.dtpDate.Size = new System.Drawing.Size(250, 23);
            this.dtpDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpDate.CustomFormat = "dd/MM/yyyy";

            // dtpTime - giờ
            this.dtpTime.Location = new System.Drawing.Point(20, 100);
            this.dtpTime.Size = new System.Drawing.Size(250, 23);
            this.dtpTime.Format = System.Windows.Forms.DateTimePickerFormat.Time;
            this.dtpTime.ShowUpDown = true;

            // dtpShort - ngày ngắn
            this.dtpShort.Location = new System.Drawing.Point(20, 140);
            this.dtpShort.Size = new System.Drawing.Size(250, 23);
            this.dtpShort.Format = System.Windows.Forms.DateTimePickerFormat.Short;

            // Form1
            this.ClientSize = new System.Drawing.Size(300, 190);
            this.Controls.Add(this.dtpFull);
            this.Controls.Add(this.dtpDate);
            this.Controls.Add(this.dtpTime);
            this.Controls.Add(this.dtpShort);
            this.Name = "Form1";
            this.Text = "DateTimePicker";
            this.ResumeLayout(false);
        }
    }
}
