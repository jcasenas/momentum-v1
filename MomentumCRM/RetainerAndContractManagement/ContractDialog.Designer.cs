namespace MomentumCRM.Forms
{
    partial class ContractDialog
    {
        private System.Windows.Forms.ComboBox cboCustomer;
        private System.Windows.Forms.DateTimePicker dtpSigned;
        private System.Windows.Forms.DateTimePicker dtpExpiry;
        private System.Windows.Forms.ComboBox cboStatus;

        private void InitializeComponent()
        {
            this.cboCustomer = new System.Windows.Forms.ComboBox();
            this.dtpSigned = new System.Windows.Forms.DateTimePicker();
            this.dtpExpiry = new System.Windows.Forms.DateTimePicker();
            this.cboStatus = new System.Windows.Forms.ComboBox();
            this.SuspendLayout();

            // cboCustomer
            this.cboCustomer.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboCustomer.Width = 384;
            this.cboCustomer.DisplayMember = "Name";
            this.cboCustomer.ValueMember = "CustomerId";
            this.AddField("Customer", this.cboCustomer);

            // dtpSigned
            this.dtpSigned.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpSigned.Width = 160;
            this.AddField("Signed date", this.dtpSigned);

            // dtpExpiry
            this.dtpExpiry.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpExpiry.Width = 160;
            this.AddField("Expiry date", this.dtpExpiry);

            // cboStatus
            this.cboStatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboStatus.Width = 384;
            this.AddField("Status", this.cboStatus);

            // ContractDialog
            this.Text = "Contract";
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}