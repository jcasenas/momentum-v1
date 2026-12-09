namespace MomentumCRM.Forms
{
    partial class PaymentDialog
    {
        private System.Windows.Forms.ComboBox cboRetainer;
        private System.Windows.Forms.DateTimePicker dtpMonth;
        private System.Windows.Forms.NumericUpDown numAmount;
        private System.Windows.Forms.DateTimePicker dtpPaid;

        private void InitializeComponent()
        {
            this.cboRetainer = new System.Windows.Forms.ComboBox();
            this.dtpMonth = new System.Windows.Forms.DateTimePicker();
            this.numAmount = new System.Windows.Forms.NumericUpDown();
            this.dtpPaid = new System.Windows.Forms.DateTimePicker();
            ((System.ComponentModel.ISupportInitialize)(this.numAmount)).BeginInit();
            this.SuspendLayout();

            // cboRetainer
            this.cboRetainer.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboRetainer.Width = 384;
            this.AddField("Retainer", this.cboRetainer);

            // dtpMonth
            this.dtpMonth.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpMonth.CustomFormat = "MMMM yyyy";
            this.dtpMonth.ShowUpDown = true;
            this.dtpMonth.Width = 160;
            this.AddField("For month", this.dtpMonth);

            // numAmount
            this.numAmount.DecimalPlaces = 2;
            this.numAmount.Minimum = 0;
            this.numAmount.Maximum = 99999999;
            this.numAmount.Increment = 500;
            this.numAmount.ThousandsSeparator = true;
            this.numAmount.Width = 160;
            this.AddField("Amount (PHP)", this.numAmount);

            // dtpPaid
            this.dtpPaid.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpPaid.Width = 160;
            this.dtpPaid.MaxDate = new System.DateTime(2030, 12, 31); // Fixed date for Designer safety
            this.AddField("Date paid", this.dtpPaid);

            // PaymentDialog
            this.Text = "Record payment";
            ((System.ComponentModel.ISupportInitialize)(this.numAmount)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}