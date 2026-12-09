using MomentumCRM.UIComponents;
using MomentumCRM.Helpers;

namespace MomentumCRM.Forms
{
    partial class PasswordDialog
    {
        private System.Windows.Forms.TextBox txtPassword;
        private System.Windows.Forms.TextBox txtConfirm;

        // Dispose removed (handled by base FormDialog)

        private void InitializeComponent()
        {
            this.txtPassword = new System.Windows.Forms.TextBox();
            this.txtConfirm = new System.Windows.Forms.TextBox();
            this.SuspendLayout();

            // txtPassword
            this.txtPassword.MaxLength = 100;
            this.txtPassword.Width = 384;
            this.txtPassword.UseSystemPasswordChar = true;
            this.AddField("New password (at least 6 characters)", this.txtPassword);

            // txtConfirm
            this.txtConfirm.MaxLength = 100;
            this.txtConfirm.Width = 384;
            this.txtConfirm.UseSystemPasswordChar = true;
            this.AddField("Confirm password", this.txtConfirm);

            // PasswordDialog
            this.Text = "Reset password";
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}