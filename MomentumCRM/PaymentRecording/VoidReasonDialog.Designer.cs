namespace MomentumCRM.Forms
{
    partial class VoidReasonDialog
    {
        private System.Windows.Forms.TextBox txtReason;

        private void InitializeComponent()
        {
            this.txtReason = new System.Windows.Forms.TextBox();
            this.SuspendLayout();

            // txtReason
            this.txtReason.Multiline = true;
            this.txtReason.MaxLength = 300;
            this.txtReason.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtReason.Size = new System.Drawing.Size(384, 96);

            // VoidReasonDialog
            this.Text = "Void payment";
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}