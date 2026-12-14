namespace MomentumCRM.Forms
{
    partial class AgencyPreviewForm
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.Panel sidebar;
        private System.Windows.Forms.Panel topBar;
        private System.Windows.Forms.Panel banner;
        private System.Windows.Forms.Panel content;
        private System.Windows.Forms.Label lblTenant;
        private System.Windows.Forms.Label lblPlan;
        private System.Windows.Forms.ComboBox cboPlan;
        private System.Windows.Forms.Label lblBranch;
        private System.Windows.Forms.ComboBox cboBranch;
        private System.Windows.Forms.Button btnClose;
        private System.Windows.Forms.Label lblBanner;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.sidebar = new System.Windows.Forms.Panel();
            this.topBar = new System.Windows.Forms.Panel();
            this.lblTenant = new System.Windows.Forms.Label();
            this.lblPlan = new System.Windows.Forms.Label();
            this.cboPlan = new System.Windows.Forms.ComboBox();
            this.lblBranch = new System.Windows.Forms.Label();
            this.cboBranch = new System.Windows.Forms.ComboBox();
            this.btnClose = new System.Windows.Forms.Button();
            this.banner = new System.Windows.Forms.Panel();
            this.lblBanner = new System.Windows.Forms.Label();
            this.content = new System.Windows.Forms.Panel();
            this.topBar.SuspendLayout();
            this.banner.SuspendLayout();
            this.SuspendLayout();
            //
            // sidebar
            //
            this.sidebar.BackColor = System.Drawing.Color.FromArgb(14, 26, 56);
            this.sidebar.Dock = System.Windows.Forms.DockStyle.Left;
            this.sidebar.Name = "sidebar";
            this.sidebar.Size = new System.Drawing.Size(240, 780);
            this.sidebar.TabIndex = 3;
            //
            // topBar
            //
            this.topBar.BackColor = System.Drawing.Color.White;
            this.topBar.Controls.Add(this.btnClose);
            this.topBar.Controls.Add(this.cboBranch);
            this.topBar.Controls.Add(this.lblBranch);
            this.topBar.Controls.Add(this.cboPlan);
            this.topBar.Controls.Add(this.lblPlan);
            this.topBar.Controls.Add(this.lblTenant);
            this.topBar.Dock = System.Windows.Forms.DockStyle.Top;
            this.topBar.Name = "topBar";
            this.topBar.Size = new System.Drawing.Size(1040, 64);
            this.topBar.TabIndex = 2;
            //
            // lblTenant
            //
            this.lblTenant.AutoSize = true;
            this.lblTenant.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.lblTenant.Location = new System.Drawing.Point(20, 18);
            this.lblTenant.Name = "lblTenant";
            this.lblTenant.Text = "Sample Agency";
            //
            // lblPlan
            //
            this.lblPlan.AutoSize = true;
            this.lblPlan.Location = new System.Drawing.Point(250, 24);
            this.lblPlan.Name = "lblPlan";
            this.lblPlan.Text = "Plan";
            //
            // cboPlan
            //
            this.cboPlan.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboPlan.Location = new System.Drawing.Point(290, 20);
            this.cboPlan.Name = "cboPlan";
            this.cboPlan.Size = new System.Drawing.Size(180, 25);
            //
            // lblBranch
            //
            this.lblBranch.AutoSize = true;
            this.lblBranch.Location = new System.Drawing.Point(490, 24);
            this.lblBranch.Name = "lblBranch";
            this.lblBranch.Text = "Branch";
            this.lblBranch.Visible = false;
            //
            // cboBranch
            //
            this.cboBranch.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboBranch.Location = new System.Drawing.Point(545, 20);
            this.cboBranch.Name = "cboBranch";
            this.cboBranch.Size = new System.Drawing.Size(180, 25);
            this.cboBranch.Visible = false;
            //
            // btnClose
            //
            this.btnClose.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnClose.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClose.Location = new System.Drawing.Point(890, 12);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(130, 40);
            this.btnClose.Text = "Close preview";
            this.btnClose.UseVisualStyleBackColor = true;
            //
            // banner
            //
            this.banner.BackColor = System.Drawing.Color.FromArgb(255, 244, 214);
            this.banner.Controls.Add(this.lblBanner);
            this.banner.Dock = System.Windows.Forms.DockStyle.Top;
            this.banner.Name = "banner";
            this.banner.Size = new System.Drawing.Size(1040, 36);
            this.banner.TabIndex = 1;
            //
            // lblBanner
            //
            this.lblBanner.AutoSize = true;
            this.lblBanner.ForeColor = System.Drawing.Color.FromArgb(120, 80, 0);
            this.lblBanner.Location = new System.Drawing.Point(20, 9);
            this.lblBanner.Name = "lblBanner";
            this.lblBanner.Text = "Sample data only.";
            //
            // content
            //
            this.content.BackColor = System.Drawing.Color.FromArgb(244, 246, 251);
            this.content.Dock = System.Windows.Forms.DockStyle.Fill;
            this.content.Name = "content";
            this.content.TabIndex = 0;
            //
            // AgencyPreviewForm
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1280, 780);
            this.Controls.Add(this.content);
            this.Controls.Add(this.banner);
            this.Controls.Add(this.topBar);
            this.Controls.Add(this.sidebar);
            this.Name = "AgencyPreviewForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Agency preview";
            this.topBar.ResumeLayout(false);
            this.topBar.PerformLayout();
            this.banner.ResumeLayout(false);
            this.banner.PerformLayout();
            this.ResumeLayout(false);
        }
    }
}