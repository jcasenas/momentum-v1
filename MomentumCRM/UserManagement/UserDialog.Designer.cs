using System.Drawing;
using System.Windows.Forms;

namespace MomentumCRM.Forms
{
    partial class UserDialog
    {
        private System.Windows.Forms.TextBox txtFullName;
        private System.Windows.Forms.TextBox txtEmail;
        private System.Windows.Forms.TextBox txtMobile;
        private System.Windows.Forms.FlowLayoutPanel usernameRow;
        private System.Windows.Forms.Label lblPrefix;
        private System.Windows.Forms.TextBox txtUsername;
        private System.Windows.Forms.TextBox txtPassword;
        private System.Windows.Forms.TextBox txtConfirm;
        private System.Windows.Forms.ComboBox cboRole;
        private System.Windows.Forms.ComboBox cboStaffType;
        private System.Windows.Forms.ComboBox cboBranch;
        private System.Windows.Forms.CheckBox chkActive;

        private void InitializeComponent()
        {
            this.txtFullName = new System.Windows.Forms.TextBox();
            this.txtEmail = new System.Windows.Forms.TextBox();
            this.txtMobile = new System.Windows.Forms.TextBox();
            this.usernameRow = new System.Windows.Forms.FlowLayoutPanel();
            this.lblPrefix = new System.Windows.Forms.Label();
            this.txtUsername = new System.Windows.Forms.TextBox();
            this.txtPassword = new System.Windows.Forms.TextBox();
            this.txtConfirm = new System.Windows.Forms.TextBox();
            this.cboRole = new System.Windows.Forms.ComboBox();
            this.cboStaffType = new System.Windows.Forms.ComboBox();
            this.cboBranch = new System.Windows.Forms.ComboBox();
            this.chkActive = new System.Windows.Forms.CheckBox();
            this.SuspendLayout();

            // txtFullName
            this.txtFullName.MaxLength = 100;
            this.txtFullName.Width = 384;
            this.AddField("Full name", this.txtFullName);

            // txtEmail
            this.txtEmail.MaxLength = 150;
            this.txtEmail.Width = 384;
            this.AddField("Email (optional)", this.txtEmail);

            // txtMobile (formatted by PhoneInput.Attach in the dialog)
            this.txtMobile.Width = 384;
            this.AddField("Mobile number (optional)", this.txtMobile);

            // lblPrefix
            this.lblPrefix.Text = "prefix."; // Static text for Designer safety
            this.lblPrefix.AutoSize = true;
            this.lblPrefix.ForeColor = System.Drawing.ColorTranslator.FromHtml("#68759C");
            this.lblPrefix.Margin = new Padding(3, 7, 0, 0);

            // txtUsername
            this.txtUsername.MaxLength = 30;
            this.txtUsername.Width = 320;

            // usernameRow
            this.usernameRow.AutoSize = true;
            this.usernameRow.WrapContents = false;
            this.usernameRow.Margin = new Padding(0);
            this.usernameRow.Controls.Add(this.lblPrefix);
            this.usernameRow.Controls.Add(this.txtUsername);
            this.AddField("Username", this.usernameRow);

            // txtPassword
            this.txtPassword.MaxLength = 100;
            this.txtPassword.Width = 384;
            this.txtPassword.UseSystemPasswordChar = true;
            this.AddField("Password (at least 6 characters)", this.txtPassword);

            // txtConfirm
            this.txtConfirm.MaxLength = 100;
            this.txtConfirm.Width = 384;
            this.txtConfirm.UseSystemPasswordChar = true;
            this.AddField("Confirm password", this.txtConfirm);

            // cboRole
            this.cboRole.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboRole.Width = 384;
            this.AddField("Role", this.cboRole);

            // cboStaffType
            this.cboStaffType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboStaffType.Width = 384;
            this.AddField("Staff type (Staff only)", this.cboStaffType);

            // cboBranch
            this.cboBranch.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboBranch.Width = 384;
            this.cboBranch.DisplayMember = "Name";
            this.cboBranch.ValueMember = "BranchId";
            this.AddField("Branch (Admins don't need one)", this.cboBranch);

            // chkActive
            this.chkActive.Text = "Active (can log in)";
            this.chkActive.Checked = true;
            this.chkActive.AutoSize = true;
            this.AddField("Status", this.chkActive);

            // UserDialog
            this.Text = "User";
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}