namespace MomentumCRM.Forms
{
    partial class PromotionDialog
    {
        private System.Windows.Forms.TextBox txtName;
        private System.Windows.Forms.NumericUpDown numPercent;
        private System.Windows.Forms.DateTimePicker dtpStart;
        private System.Windows.Forms.DateTimePicker dtpEnd;
        private System.Windows.Forms.ComboBox cboTier;
        private System.Windows.Forms.CheckBox chkActive;

        private void InitializeComponent()
        {
            this.txtName = new System.Windows.Forms.TextBox();
            this.numPercent = new System.Windows.Forms.NumericUpDown();
            this.dtpStart = new System.Windows.Forms.DateTimePicker();
            this.dtpEnd = new System.Windows.Forms.DateTimePicker();
            this.cboTier = new System.Windows.Forms.ComboBox();
            this.chkActive = new System.Windows.Forms.CheckBox();
            ((System.ComponentModel.ISupportInitialize)(this.numPercent)).BeginInit();
            this.SuspendLayout();

            // txtName
            this.txtName.MaxLength = 100;
            this.txtName.Width = 384;
            this.AddField("Promotion name", this.txtName);

            // numPercent
            this.numPercent.DecimalPlaces = 2;
            this.numPercent.Minimum = 0;
            this.numPercent.Maximum = 100;
            this.numPercent.Increment = 1;
            this.numPercent.Value = 10;
            this.numPercent.Width = 120;
            this.AddField("Percent off", this.numPercent);

            // dtpStart
            this.dtpStart.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpStart.Width = 160;
            this.AddField("Start date", this.dtpStart);

            // dtpEnd
            this.dtpEnd.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpEnd.Width = 160;
            this.AddField("End date", this.dtpEnd);

            // cboTier
            this.cboTier.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboTier.Width = 384;
            this.cboTier.DisplayMember = "Name";
            this.cboTier.ValueMember = "RetainerTierId";
            this.AddField("Tier", this.cboTier);

            // chkActive
            this.chkActive.Text = "Active (can be applied to retainers)";
            this.chkActive.Checked = true;
            this.chkActive.AutoSize = true;
            this.AddField("Status", this.chkActive);

            // PromotionDialog
            this.Text = "Promotion";
            ((System.ComponentModel.ISupportInitialize)(this.numPercent)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}