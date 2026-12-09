using MomentumCRM.UIComponents;
using MomentumCRM.Helpers;

namespace MomentumCRM.Forms
{
    partial class TierDialog
    {
        private System.Windows.Forms.TextBox txtName;
        private System.Windows.Forms.NumericUpDown numFee;
        private System.Windows.Forms.NumericUpDown numVideos;
        private System.Windows.Forms.CheckBox chkActive;

        // Dispose removed (handled by base FormDialog)

        private void InitializeComponent()
        {
            this.txtName = new System.Windows.Forms.TextBox();
            this.numFee = new System.Windows.Forms.NumericUpDown();
            this.numVideos = new System.Windows.Forms.NumericUpDown();
            this.chkActive = new System.Windows.Forms.CheckBox();
            ((System.ComponentModel.ISupportInitialize)(this.numFee)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numVideos)).BeginInit();
            this.SuspendLayout();

            // txtName
            this.txtName.MaxLength = 50;
            this.txtName.Width = 384;
            this.AddField("Tier name", this.txtName);

            // numFee
            this.numFee.DecimalPlaces = 2;
            this.numFee.Minimum = 0;
            this.numFee.Maximum = 99999999;
            this.numFee.Increment = 500;
            this.numFee.ThousandsSeparator = true;
            this.numFee.Width = 160;
            this.AddField("Monthly fee (PHP)", this.numFee);

            // numVideos
            this.numVideos.Minimum = 1;
            this.numVideos.Maximum = 100;
            this.numVideos.Value = 4;
            this.numVideos.Width = 100;
            this.AddField("Videos per month", this.numVideos);

            // chkActive
            this.chkActive.Text = "Active (can be chosen for new retainers)";
            this.chkActive.Checked = true;
            this.chkActive.AutoSize = true;
            this.AddField("Status", this.chkActive);

            // TierDialog
            this.Text = "Tier";
            this.ResumeLayout(false);
            this.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numFee)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numVideos)).EndInit();
        }
    }
}