namespace MomentumCRM.Forms
{
    partial class RetainerDialog
    {
        private System.Windows.Forms.ComboBox cboCustomer;
        private System.Windows.Forms.ComboBox cboTier;
        private System.Windows.Forms.ComboBox cboPromotion;
        private System.Windows.Forms.DateTimePicker dtpStart;
        private System.Windows.Forms.DateTimePicker dtpEnd;
        private System.Windows.Forms.ComboBox cboStatus;

        private void InitializeComponent()
        {
            this.cboCustomer = new System.Windows.Forms.ComboBox();
            this.cboTier = new System.Windows.Forms.ComboBox();
            this.cboPromotion = new System.Windows.Forms.ComboBox();
            this.dtpStart = new System.Windows.Forms.DateTimePicker();
            this.dtpEnd = new System.Windows.Forms.DateTimePicker();
            this.cboStatus = new System.Windows.Forms.ComboBox();
            this.SuspendLayout();

            // cboCustomer
            this.cboCustomer.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboCustomer.Width = 384;
            this.cboCustomer.DisplayMember = "Name";
            this.cboCustomer.ValueMember = "CustomerId";
            this.AddField("Customer", this.cboCustomer);

            // cboTier
            this.cboTier.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboTier.Width = 384;
            this.cboTier.DisplayMember = "Name";
            this.cboTier.ValueMember = "RetainerTierId";
            this.AddField("Tier", this.cboTier);

            // cboPromotion
            this.cboPromotion.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboPromotion.Width = 384;
            this.AddField("Promotion (optional)", this.cboPromotion);

            // dtpStart
            this.dtpStart.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpStart.Width = 160;
            this.AddField("Start date", this.dtpStart);

            // dtpEnd
            this.dtpEnd.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpEnd.Width = 160;
            this.dtpEnd.ShowCheckBox = true;
            this.dtpEnd.Checked = false;
            this.AddField("End date (leave unticked if ongoing)", this.dtpEnd);

            // cboStatus
            this.cboStatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboStatus.Width = 384;
            this.AddField("Status", this.cboStatus);

            // RetainerDialog
            this.Text = "Retainer";
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}