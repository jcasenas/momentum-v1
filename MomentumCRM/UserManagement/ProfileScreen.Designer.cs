namespace MomentumCRM.UserControls
{
    partial class ProfileScreen
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.Panel headerPanel;
        private System.Windows.Forms.Label lblEyebrow;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblSubtitle;

        private System.Windows.Forms.Panel scrollPanel;
        private System.Windows.Forms.Panel cardPanel;
        private MomentumCRM.UIComponents.AvatarBox avatar;
        private System.Windows.Forms.Label lblName;
        private System.Windows.Forms.Label lblRole;
        private System.Windows.Forms.TableLayoutPanel details;
        private System.Windows.Forms.Label lblCapFullName;
        private System.Windows.Forms.Label lblValFullName;
        private System.Windows.Forms.Label lblCapRole;
        private System.Windows.Forms.Label lblValRole;
        private System.Windows.Forms.Label lblCapUsername;
        private System.Windows.Forms.Label lblValUsername;
        private System.Windows.Forms.Label lblCapEmail;
        private System.Windows.Forms.Label lblValEmail;
        private System.Windows.Forms.Label lblCapMobile;
        private System.Windows.Forms.Label lblValMobile;
        private System.Windows.Forms.Label lblCapBranch;
        private System.Windows.Forms.Label lblValBranch;
        private System.Windows.Forms.Label lblCapAgency;
        private System.Windows.Forms.Label lblValAgency;
        private MomentumCRM.UIComponents.StyledButton btnPassword;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.headerPanel = new System.Windows.Forms.Panel();
            this.lblEyebrow = new System.Windows.Forms.Label();
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblSubtitle = new System.Windows.Forms.Label();
            this.scrollPanel = new System.Windows.Forms.Panel();
            this.cardPanel = new System.Windows.Forms.Panel();
            this.avatar = new MomentumCRM.UIComponents.AvatarBox();
            this.lblName = new System.Windows.Forms.Label();
            this.lblRole = new System.Windows.Forms.Label();
            this.details = new System.Windows.Forms.TableLayoutPanel();
            this.lblCapFullName = new System.Windows.Forms.Label();
            this.lblValFullName = new System.Windows.Forms.Label();
            this.lblCapRole = new System.Windows.Forms.Label();
            this.lblValRole = new System.Windows.Forms.Label();
            this.lblCapUsername = new System.Windows.Forms.Label();
            this.lblValUsername = new System.Windows.Forms.Label();
            this.lblCapEmail = new System.Windows.Forms.Label();
            this.lblValEmail = new System.Windows.Forms.Label();
            this.lblCapMobile = new System.Windows.Forms.Label();
            this.lblValMobile = new System.Windows.Forms.Label();
            this.lblCapBranch = new System.Windows.Forms.Label();
            this.lblValBranch = new System.Windows.Forms.Label();
            this.lblCapAgency = new System.Windows.Forms.Label();
            this.lblValAgency = new System.Windows.Forms.Label();
            this.btnPassword = new MomentumCRM.UIComponents.StyledButton();
            this.headerPanel.SuspendLayout();
            this.scrollPanel.SuspendLayout();
            this.cardPanel.SuspendLayout();
            this.details.SuspendLayout();
            this.SuspendLayout();

            // headerPanel
            this.headerPanel.BackColor = System.Drawing.Color.FromArgb(244, 245, 248);
            this.headerPanel.Controls.Add(this.lblEyebrow);
            this.headerPanel.Controls.Add(this.lblTitle);
            this.headerPanel.Controls.Add(this.lblSubtitle);
            this.headerPanel.Dock = System.Windows.Forms.DockStyle.Top;
            this.headerPanel.Size = new System.Drawing.Size(1000, 110);

            // lblEyebrow
            this.lblEyebrow.AutoSize = true;
            this.lblEyebrow.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblEyebrow.ForeColor = System.Drawing.Color.FromArgb(48, 92, 222);
            this.lblEyebrow.Location = new System.Drawing.Point(24, 20);
            this.lblEyebrow.Text = "ACCOUNT";

            // lblTitle
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 21F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(10, 18, 44);
            this.lblTitle.Location = new System.Drawing.Point(20, 38);
            this.lblTitle.Text = "My Profile";
            this.lblTitle.UseMnemonic = false;

            // lblSubtitle
            this.lblSubtitle.AutoSize = true;
            this.lblSubtitle.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.lblSubtitle.ForeColor = System.Drawing.Color.FromArgb(104, 117, 156);
            this.lblSubtitle.Location = new System.Drawing.Point(24, 82);
            this.lblSubtitle.Text = "Your details in this agency and your password.";

            // scrollPanel: scrolls when the window is short
            this.scrollPanel.AutoScroll = true;
            this.scrollPanel.BackColor = System.Drawing.Color.FromArgb(244, 245, 248);
            this.scrollPanel.Controls.Add(this.cardPanel);
            this.scrollPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.scrollPanel.Padding = new System.Windows.Forms.Padding(0, 0, 0, 16);

            // cardPanel
            this.cardPanel.BackColor = System.Drawing.Color.White;
            this.cardPanel.Controls.Add(this.avatar);
            this.cardPanel.Controls.Add(this.lblName);
            this.cardPanel.Controls.Add(this.lblRole);
            this.cardPanel.Controls.Add(this.details);
            this.cardPanel.Controls.Add(this.btnPassword);
            this.cardPanel.Dock = System.Windows.Forms.DockStyle.Top;
            this.cardPanel.Size = new System.Drawing.Size(1000, 560);

            // avatar
            this.avatar.BackColor = System.Drawing.Color.White;
            this.avatar.Location = new System.Drawing.Point(32, 28);
            this.avatar.Size = new System.Drawing.Size(72, 72);

            // lblName
            this.lblName.AutoSize = true;
            this.lblName.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblName.ForeColor = System.Drawing.Color.FromArgb(10, 18, 44);
            this.lblName.Location = new System.Drawing.Point(120, 36);
            this.lblName.UseMnemonic = false;

            // lblRole
            this.lblRole.AutoSize = true;
            this.lblRole.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblRole.ForeColor = System.Drawing.Color.FromArgb(104, 117, 156);
            this.lblRole.Location = new System.Drawing.Point(121, 70);
            this.lblRole.UseMnemonic = false;

            // details: caption on the left, value on the right, one row per detail
            this.details.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.details.BackColor = System.Drawing.Color.White;
            this.details.ColumnCount = 2;
            this.details.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 200F));
            this.details.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.details.Controls.Add(this.lblCapFullName, 0, 0);
            this.details.Controls.Add(this.lblValFullName, 1, 0);
            this.details.Controls.Add(this.lblCapRole, 0, 1);
            this.details.Controls.Add(this.lblValRole, 1, 1);
            this.details.Controls.Add(this.lblCapUsername, 0, 2);
            this.details.Controls.Add(this.lblValUsername, 1, 2);
            this.details.Controls.Add(this.lblCapEmail, 0, 3);
            this.details.Controls.Add(this.lblValEmail, 1, 3);
            this.details.Controls.Add(this.lblCapMobile, 0, 4);
            this.details.Controls.Add(this.lblValMobile, 1, 4);
            this.details.Controls.Add(this.lblCapBranch, 0, 5);
            this.details.Controls.Add(this.lblValBranch, 1, 5);
            this.details.Controls.Add(this.lblCapAgency, 0, 6);
            this.details.Controls.Add(this.lblValAgency, 1, 6);
            this.details.Location = new System.Drawing.Point(32, 130);
            this.details.RowCount = 7;
            this.details.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 52F));
            this.details.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 52F));
            this.details.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 52F));
            this.details.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 52F));
            this.details.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 52F));
            this.details.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 52F));
            this.details.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 52F));
            this.details.Size = new System.Drawing.Size(936, 364);

            // lblCapFullName
            this.lblCapFullName.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblCapFullName.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblCapFullName.ForeColor = System.Drawing.Color.FromArgb(104, 117, 156);
            this.lblCapFullName.Margin = new System.Windows.Forms.Padding(0);
            this.lblCapFullName.Text = "FULL NAME";
            this.lblCapFullName.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblCapFullName.UseMnemonic = false;

            // lblValFullName
            this.lblValFullName.AutoEllipsis = true;
            this.lblValFullName.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblValFullName.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.lblValFullName.ForeColor = System.Drawing.Color.FromArgb(10, 18, 44);
            this.lblValFullName.Margin = new System.Windows.Forms.Padding(0);
            this.lblValFullName.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblValFullName.UseMnemonic = false;

            // lblCapRole
            this.lblCapRole.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblCapRole.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblCapRole.ForeColor = System.Drawing.Color.FromArgb(104, 117, 156);
            this.lblCapRole.Margin = new System.Windows.Forms.Padding(0);
            this.lblCapRole.Text = "ROLE";
            this.lblCapRole.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblCapRole.UseMnemonic = false;

            // lblValRole
            this.lblValRole.AutoEllipsis = true;
            this.lblValRole.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblValRole.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.lblValRole.ForeColor = System.Drawing.Color.FromArgb(10, 18, 44);
            this.lblValRole.Margin = new System.Windows.Forms.Padding(0);
            this.lblValRole.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblValRole.UseMnemonic = false;

            // lblCapUsername
            this.lblCapUsername.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblCapUsername.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblCapUsername.ForeColor = System.Drawing.Color.FromArgb(104, 117, 156);
            this.lblCapUsername.Margin = new System.Windows.Forms.Padding(0);
            this.lblCapUsername.Text = "USERNAME";
            this.lblCapUsername.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblCapUsername.UseMnemonic = false;

            // lblValUsername
            this.lblValUsername.AutoEllipsis = true;
            this.lblValUsername.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblValUsername.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.lblValUsername.ForeColor = System.Drawing.Color.FromArgb(10, 18, 44);
            this.lblValUsername.Margin = new System.Windows.Forms.Padding(0);
            this.lblValUsername.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblValUsername.UseMnemonic = false;

            // lblCapEmail
            this.lblCapEmail.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblCapEmail.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblCapEmail.ForeColor = System.Drawing.Color.FromArgb(104, 117, 156);
            this.lblCapEmail.Margin = new System.Windows.Forms.Padding(0);
            this.lblCapEmail.Text = "EMAIL";
            this.lblCapEmail.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblCapEmail.UseMnemonic = false;

            // lblValEmail
            this.lblValEmail.AutoEllipsis = true;
            this.lblValEmail.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblValEmail.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.lblValEmail.ForeColor = System.Drawing.Color.FromArgb(10, 18, 44);
            this.lblValEmail.Margin = new System.Windows.Forms.Padding(0);
            this.lblValEmail.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblValEmail.UseMnemonic = false;

            // lblCapMobile
            this.lblCapMobile.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblCapMobile.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblCapMobile.ForeColor = System.Drawing.Color.FromArgb(104, 117, 156);
            this.lblCapMobile.Margin = new System.Windows.Forms.Padding(0);
            this.lblCapMobile.Text = "MOBILE NUMBER";
            this.lblCapMobile.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblCapMobile.UseMnemonic = false;

            // lblValMobile
            this.lblValMobile.AutoEllipsis = true;
            this.lblValMobile.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblValMobile.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.lblValMobile.ForeColor = System.Drawing.Color.FromArgb(10, 18, 44);
            this.lblValMobile.Margin = new System.Windows.Forms.Padding(0);
            this.lblValMobile.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblValMobile.UseMnemonic = false;

            // lblCapBranch
            this.lblCapBranch.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblCapBranch.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblCapBranch.ForeColor = System.Drawing.Color.FromArgb(104, 117, 156);
            this.lblCapBranch.Margin = new System.Windows.Forms.Padding(0);
            this.lblCapBranch.Text = "BRANCH";
            this.lblCapBranch.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblCapBranch.UseMnemonic = false;

            // lblValBranch
            this.lblValBranch.AutoEllipsis = true;
            this.lblValBranch.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblValBranch.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.lblValBranch.ForeColor = System.Drawing.Color.FromArgb(10, 18, 44);
            this.lblValBranch.Margin = new System.Windows.Forms.Padding(0);
            this.lblValBranch.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblValBranch.UseMnemonic = false;

            // lblCapAgency
            this.lblCapAgency.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblCapAgency.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblCapAgency.ForeColor = System.Drawing.Color.FromArgb(104, 117, 156);
            this.lblCapAgency.Margin = new System.Windows.Forms.Padding(0);
            this.lblCapAgency.Text = "AGENCY";
            this.lblCapAgency.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblCapAgency.UseMnemonic = false;

            // lblValAgency
            this.lblValAgency.AutoEllipsis = true;
            this.lblValAgency.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblValAgency.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.lblValAgency.ForeColor = System.Drawing.Color.FromArgb(10, 18, 44);
            this.lblValAgency.Margin = new System.Windows.Forms.Padding(0);
            this.lblValAgency.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblValAgency.UseMnemonic = false;

            // btnPassword
            this.btnPassword.Kind = MomentumCRM.UIComponents.ButtonKind.Outline;
            this.btnPassword.Location = new System.Drawing.Point(32, 520);
            this.btnPassword.Size = new System.Drawing.Size(190, 40);
            this.btnPassword.Text = "Change password";

            // ProfileScreen. The scroll area goes in first (it fills what is left), then the heading above it.
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(244, 245, 248);
            this.Controls.Add(this.scrollPanel);
            this.Controls.Add(this.headerPanel);
            this.Size = new System.Drawing.Size(1000, 600);

            this.headerPanel.ResumeLayout(false);
            this.headerPanel.PerformLayout();
            this.details.ResumeLayout(false);
            this.cardPanel.ResumeLayout(false);
            this.cardPanel.PerformLayout();
            this.scrollPanel.ResumeLayout(false);
            this.ResumeLayout(false);
        }
    }
}