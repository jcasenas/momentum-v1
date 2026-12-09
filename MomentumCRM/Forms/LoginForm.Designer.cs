using MomentumCRM.UIComponents;
using MomentumCRM.Helpers;

using MomentumCRM.UIComponents;

namespace MomentumCRM.Forms
{
    partial class LoginForm
    {
        private System.ComponentModel.IContainer components = null;

        private CardPanel card;
        private LogoMark logo;
        private System.Windows.Forms.Label lblBrand;
        private System.Windows.Forms.Label lblWelcome;
        private System.Windows.Forms.Label lblTagline;
        private System.Windows.Forms.Label lblUsernameCaption;
        private System.Windows.Forms.TextBox txtUsername;
        private System.Windows.Forms.Label lblPasswordCaption;
        private System.Windows.Forms.TextBox txtPassword;
        private StyledButton btnLogin;
        private System.Windows.Forms.Label lblMessage;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();

            this.card = new CardPanel();
            this.logo = new LogoMark();
            this.lblBrand = new System.Windows.Forms.Label();
            this.lblWelcome = new System.Windows.Forms.Label();
            this.lblTagline = new System.Windows.Forms.Label();
            this.lblUsernameCaption = new System.Windows.Forms.Label();
            this.txtUsername = new System.Windows.Forms.TextBox();
            this.lblPasswordCaption = new System.Windows.Forms.Label();
            this.txtPassword = new System.Windows.Forms.TextBox();
            this.btnLogin = new StyledButton();
            this.lblMessage = new System.Windows.Forms.Label();

            // card
            this.card.Location = new System.Drawing.Point(30, 30);
            this.card.Size = new System.Drawing.Size(380, 480);

            // logo
            this.logo.Location = new System.Drawing.Point(32, 32);

            // lblBrand (Hardcoded Font & Color)
            this.lblBrand.Text = "Momentum";
            this.lblBrand.AutoSize = true;
            this.lblBrand.Location = new System.Drawing.Point(78, 38);
            this.lblBrand.Font = new System.Drawing.Font("Segoe UI", 14f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblBrand.ForeColor = System.Drawing.ColorTranslator.FromHtml("#0A122C");
            this.lblBrand.BackColor = System.Drawing.Color.Transparent;

            // lblWelcome (Hardcoded Font & Color)
            this.lblWelcome.Text = "Welcome back";
            this.lblWelcome.AutoSize = true;
            this.lblWelcome.Location = new System.Drawing.Point(32, 104);
            this.lblWelcome.Font = new System.Drawing.Font("Segoe UI", 21f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblWelcome.ForeColor = System.Drawing.ColorTranslator.FromHtml("#0A122C");
            this.lblWelcome.BackColor = System.Drawing.Color.Transparent;

            // lblTagline (Hardcoded Font & Color)
            this.lblTagline.Text = "Log in to your agency workspace.";
            this.lblTagline.AutoSize = true;
            this.lblTagline.Location = new System.Drawing.Point(34, 148);
            this.lblTagline.Font = new System.Drawing.Font("Segoe UI", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.lblTagline.ForeColor = System.Drawing.ColorTranslator.FromHtml("#68759C");
            this.lblTagline.BackColor = System.Drawing.Color.Transparent;

            // lblUsernameCaption (Hardcoded Font & Color)
            this.lblUsernameCaption.Text = "Username";
            this.lblUsernameCaption.AutoSize = true;
            this.lblUsernameCaption.Location = new System.Drawing.Point(32, 198);
            this.lblUsernameCaption.Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.lblUsernameCaption.ForeColor = System.Drawing.ColorTranslator.FromHtml("#68759C");
            this.lblUsernameCaption.BackColor = System.Drawing.Color.Transparent;

            // txtUsername (Hardcoded Font)
            this.txtUsername.Location = new System.Drawing.Point(32, 222);
            this.txtUsername.Width = 316;
            this.txtUsername.Font = new System.Drawing.Font("Segoe UI", 11f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);

            // lblPasswordCaption (Hardcoded Font & Color)
            this.lblPasswordCaption.Text = "Password";
            this.lblPasswordCaption.AutoSize = true;
            this.lblPasswordCaption.Location = new System.Drawing.Point(32, 268);
            this.lblPasswordCaption.Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.lblPasswordCaption.ForeColor = System.Drawing.ColorTranslator.FromHtml("#68759C");
            this.lblPasswordCaption.BackColor = System.Drawing.Color.Transparent;

            // txtPassword (Hardcoded Font)
            this.txtPassword.Location = new System.Drawing.Point(32, 292);
            this.txtPassword.Width = 316;
            this.txtPassword.UseSystemPasswordChar = true;
            this.txtPassword.Font = new System.Drawing.Font("Segoe UI", 11f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);

            // btnLogin
            this.btnLogin.Text = "Log in";
            this.btnLogin.Location = new System.Drawing.Point(32, 352);
            this.btnLogin.Size = new System.Drawing.Size(316, 44);
            this.btnLogin.Kind = ButtonKind.Primary;

            // lblMessage (Hardcoded Font & Color)
            this.lblMessage.Location = new System.Drawing.Point(32, 412);
            this.lblMessage.AutoSize = true;
            this.lblMessage.MaximumSize = new System.Drawing.Size(316, 0);
            this.lblMessage.ForeColor = System.Drawing.ColorTranslator.FromHtml("#B4363C");
            this.lblMessage.BackColor = System.Drawing.Color.Transparent;
            this.lblMessage.Font = new System.Drawing.Font("Segoe UI", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);

            this.card.Controls.Add(this.logo);
            this.card.Controls.Add(this.lblBrand);
            this.card.Controls.Add(this.lblWelcome);
            this.card.Controls.Add(this.lblTagline);
            this.card.Controls.Add(this.lblUsernameCaption);
            this.card.Controls.Add(this.txtUsername);
            this.card.Controls.Add(this.lblPasswordCaption);
            this.card.Controls.Add(this.txtPassword);
            this.card.Controls.Add(this.btnLogin);
            this.card.Controls.Add(this.lblMessage);

            // Form (Hardcoded Font & Color)
            this.Text = "Momentum";
            this.ClientSize = new System.Drawing.Size(440, 540);
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.BackColor = System.Drawing.ColorTranslator.FromHtml("#F4F5F8");
            this.Font = new System.Drawing.Font("Segoe UI", 10.5f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.Controls.Add(this.card);
        }
    }
}