namespace MomentumCRM.Forms
{
    partial class ReviewDialog
    {
        private System.Windows.Forms.TextBox txtNote;

        private void InitializeComponent()
        {
            this.txtNote = new System.Windows.Forms.TextBox();
            this.SuspendLayout();

            // txtNote
            this.txtNote.MaxLength = 500;
            this.txtNote.Multiline = true;
            this.txtNote.Width = 384;
            this.txtNote.Height = 90;

            // ReviewDialog
            this.Text = "Review request";
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}