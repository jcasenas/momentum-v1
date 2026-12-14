namespace MomentumCRM.UserControls
{
    partial class SubscriptionTermsScreen
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.Panel headerPanel;
        private System.Windows.Forms.Label lblEyebrow;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblSubtitle;

        private System.Windows.Forms.Panel kpiStrip;

        private System.Windows.Forms.Panel cardPanel;
        private System.Windows.Forms.Label lblCardTitle;
        private System.Windows.Forms.Label lblCardCount;
        private System.Windows.Forms.Panel tabsPanel;
        private System.Windows.Forms.Button btnTabHistory;
        private System.Windows.Forms.Button btnTabTerms;
        private System.Windows.Forms.Panel termsPanel;
        private System.Windows.Forms.Label lblTermsCaption;
        private System.Windows.Forms.TextBox txtTerms;
        private System.Windows.Forms.DataGridView grid;
        private System.Windows.Forms.Label lblFooter;
        private System.Windows.Forms.Button btnPlans;
        private System.Windows.Forms.Button btnCancelPlan;
        private System.Windows.Forms.Button btnWithdraw;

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
            this.kpiStrip = new System.Windows.Forms.Panel();
            this.cardPanel = new System.Windows.Forms.Panel();
            this.grid = new System.Windows.Forms.DataGridView();
            this.lblFooter = new System.Windows.Forms.Label();
            this.btnPlans = new System.Windows.Forms.Button();
            this.btnCancelPlan = new System.Windows.Forms.Button();
            this.btnWithdraw = new System.Windows.Forms.Button();
            this.termsPanel = new System.Windows.Forms.Panel();
            this.txtTerms = new System.Windows.Forms.TextBox();
            this.lblTermsCaption = new System.Windows.Forms.Label();
            this.lblCardTitle = new System.Windows.Forms.Label();
            this.lblCardCount = new System.Windows.Forms.Label();
            this.tabsPanel = new System.Windows.Forms.Panel();
            this.btnTabHistory = new System.Windows.Forms.Button();
            this.btnTabTerms = new System.Windows.Forms.Button();
            this.headerPanel.SuspendLayout();
            this.cardPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.grid)).BeginInit();
            this.termsPanel.SuspendLayout();
            this.tabsPanel.SuspendLayout();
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
            this.lblEyebrow.Text = "SYSTEM";

            // lblTitle
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 21F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(10, 18, 44);
            this.lblTitle.Location = new System.Drawing.Point(20, 38);
            this.lblTitle.Text = "Subscription & Terms";

            // lblSubtitle
            this.lblSubtitle.AutoSize = true;
            this.lblSubtitle.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.lblSubtitle.ForeColor = System.Drawing.Color.FromArgb(104, 117, 156);
            this.lblSubtitle.Location = new System.Drawing.Point(24, 82);
            this.lblSubtitle.Text = "Review your plan, what it includes, and who has accepted the terms and conditions.";

            // kpiStrip
            this.kpiStrip.Dock = System.Windows.Forms.DockStyle.Top;
            this.kpiStrip.Height = 100;
            this.kpiStrip.BackColor = System.Drawing.Color.FromArgb(244, 245, 248);
            this.kpiStrip.Padding = new System.Windows.Forms.Padding(0, 0, 0, 16);

            // cardPanel
            this.cardPanel.BackColor = System.Drawing.Color.FromArgb(14, 28, 67);
            this.cardPanel.Controls.Add(this.grid);
            this.cardPanel.Controls.Add(this.lblFooter);
            this.cardPanel.Controls.Add(this.termsPanel);
            this.cardPanel.Controls.Add(this.lblCardTitle);
            this.cardPanel.Controls.Add(this.lblCardCount);
            this.cardPanel.Controls.Add(this.tabsPanel);
            this.cardPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cardPanel.Padding = new System.Windows.Forms.Padding(0, 120, 0, 0);

            // lblCardTitle
            this.lblCardTitle.AutoSize = true;
            this.lblCardTitle.BackColor = System.Drawing.Color.Transparent;
            this.lblCardTitle.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblCardTitle.ForeColor = System.Drawing.Color.White;
            this.lblCardTitle.Location = new System.Drawing.Point(24, 16);
            this.lblCardTitle.Text = "Your agency";

            // lblCardCount
            this.lblCardCount.AutoSize = true;
            this.lblCardCount.BackColor = System.Drawing.Color.Transparent;
            this.lblCardCount.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblCardCount.ForeColor = System.Drawing.Color.FromArgb(193, 206, 245);
            this.lblCardCount.Location = new System.Drawing.Point(24, 42);
            this.lblCardCount.Text = "0 subscriptions";

            // tabsPanel
            this.tabsPanel.BackColor = System.Drawing.Color.Transparent;
            this.tabsPanel.Controls.Add(this.btnTabHistory);
            this.tabsPanel.Controls.Add(this.btnTabTerms);
            this.tabsPanel.Location = new System.Drawing.Point(16, 68);
            this.tabsPanel.Size = new System.Drawing.Size(560, 40);

            // btnTabHistory
            this.btnTabHistory.BackColor = System.Drawing.Color.Transparent;
            this.btnTabHistory.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnTabHistory.FlatAppearance.BorderSize = 0;
            this.btnTabHistory.UseMnemonic = false;
            this.btnTabHistory.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnTabHistory.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnTabHistory.ForeColor = System.Drawing.Color.White;
            this.btnTabHistory.Location = new System.Drawing.Point(0, 0);
            this.btnTabHistory.Size = new System.Drawing.Size(180, 40);
            this.btnTabHistory.Text = "Subscription History";

            // btnTabTerms
            this.btnTabTerms.BackColor = System.Drawing.Color.Transparent;
            this.btnTabTerms.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnTabTerms.FlatAppearance.BorderSize = 0;
            this.btnTabTerms.UseMnemonic = false;
            this.btnTabTerms.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnTabTerms.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.btnTabTerms.ForeColor = System.Drawing.Color.LightGray;
            this.btnTabTerms.Location = new System.Drawing.Point(185, 0);
            this.btnTabTerms.Size = new System.Drawing.Size(180, 40);
            this.btnTabTerms.Text = "Terms & Conditions";

            // termsPanel
            this.termsPanel.BackColor = System.Drawing.Color.White;
            this.termsPanel.Controls.Add(this.txtTerms);
            this.termsPanel.Controls.Add(this.lblTermsCaption);
            this.termsPanel.Dock = System.Windows.Forms.DockStyle.Top;
            this.termsPanel.Height = 210;
            this.termsPanel.Padding = new System.Windows.Forms.Padding(20, 14, 20, 14);
            this.termsPanel.Visible = false;

            // lblTermsCaption
            this.lblTermsCaption.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblTermsCaption.Height = 26;
            this.lblTermsCaption.Font = new System.Drawing.Font("Segoe UI", 9F);

            // txtTerms
            this.txtTerms.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtTerms.Multiline = true;
            this.txtTerms.ReadOnly = true;
            this.txtTerms.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtTerms.BackColor = System.Drawing.Color.White;

            // lblFooter
            this.lblFooter.BackColor = System.Drawing.Color.White;
            this.lblFooter.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.lblFooter.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblFooter.ForeColor = System.Drawing.Color.FromArgb(104, 117, 156);
            this.lblFooter.Padding = new System.Windows.Forms.Padding(20, 0, 0, 0);
            this.lblFooter.Size = new System.Drawing.Size(1000, 44);
            this.lblFooter.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblFooter.AutoEllipsis = true;
            this.lblFooter.Controls.Add(this.btnPlans);
            this.lblFooter.Controls.Add(this.btnCancelPlan);
            this.lblFooter.Controls.Add(this.btnWithdraw);

            // btnPlans: see the plans and ask for an upgrade or a downgrade
            this.btnPlans.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnPlans.BackColor = System.Drawing.Color.FromArgb(48, 92, 222);
            this.btnPlans.FlatAppearance.BorderSize = 0;
            this.btnPlans.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPlans.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnPlans.ForeColor = System.Drawing.Color.White;
            this.btnPlans.Location = new System.Drawing.Point(628, 6);
            this.btnPlans.Size = new System.Drawing.Size(170, 32);
            this.btnPlans.Text = "View plans / change";
            this.btnPlans.UseVisualStyleBackColor = false;

            // btnCancelPlan: ask to cancel at the end of the paid period
            this.btnCancelPlan.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnCancelPlan.BackColor = System.Drawing.Color.White;
            this.btnCancelPlan.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(200, 45, 55);
            this.btnCancelPlan.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCancelPlan.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnCancelPlan.ForeColor = System.Drawing.Color.FromArgb(200, 45, 55);
            this.btnCancelPlan.Location = new System.Drawing.Point(808, 6);
            this.btnCancelPlan.Size = new System.Drawing.Size(172, 32);
            this.btnCancelPlan.Text = "Request cancellation";
            this.btnCancelPlan.UseVisualStyleBackColor = false;

            // btnWithdraw: only while a request is waiting
            this.btnWithdraw.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnWithdraw.BackColor = System.Drawing.Color.White;
            this.btnWithdraw.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(104, 117, 156);
            this.btnWithdraw.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnWithdraw.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnWithdraw.ForeColor = System.Drawing.Color.FromArgb(104, 117, 156);
            this.btnWithdraw.Location = new System.Drawing.Point(488, 6);
            this.btnWithdraw.Size = new System.Drawing.Size(130, 32);
            this.btnWithdraw.Text = "Withdraw request";
            this.btnWithdraw.UseVisualStyleBackColor = false;
            this.btnWithdraw.Visible = false;

            // grid
            this.grid.AllowUserToAddRows = false;
            this.grid.AllowUserToDeleteRows = false;
            this.grid.AllowUserToResizeColumns = false;
            this.grid.AllowUserToResizeRows = false;
            this.grid.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.grid.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.None;
            this.grid.BackgroundColor = System.Drawing.Color.White;
            this.grid.DefaultCellStyle.BackColor = System.Drawing.Color.White;
            this.grid.DefaultCellStyle.ForeColor = System.Drawing.Color.Black;
            this.grid.DefaultCellStyle.SelectionBackColor = System.Drawing.Color.FromArgb(238, 242, 252);
            this.grid.DefaultCellStyle.SelectionForeColor = System.Drawing.Color.Black;
            this.grid.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.grid.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            this.grid.ColumnHeadersDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(14, 28, 67);
            this.grid.ColumnHeadersDefaultCellStyle.ForeColor = System.Drawing.Color.FromArgb(193, 206, 245);
            this.grid.ColumnHeadersDefaultCellStyle.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.grid.ColumnHeadersDefaultCellStyle.Padding = new System.Windows.Forms.Padding(12, 0, 0, 0);
            this.grid.ColumnHeadersHeight = 42;
            this.grid.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grid.EnableHeadersVisualStyles = false;
            this.grid.Location = new System.Drawing.Point(0, 180);
            this.grid.MultiSelect = false;
            this.grid.ReadOnly = true;
            this.grid.RowHeadersVisible = false;
            this.grid.RowTemplate.Height = 58;
            this.grid.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.grid.Size = new System.Drawing.Size(1000, 266);

            // SubscriptionTermsScreen
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(244, 245, 248);
            this.Controls.Add(this.cardPanel);
            this.Controls.Add(this.kpiStrip);
            this.Controls.Add(this.headerPanel);
            this.Size = new System.Drawing.Size(1000, 600);

            this.headerPanel.ResumeLayout(false);
            this.headerPanel.PerformLayout();
            this.cardPanel.ResumeLayout(false);
            this.cardPanel.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.grid)).EndInit();
            this.termsPanel.ResumeLayout(false);
            this.termsPanel.PerformLayout();
            this.tabsPanel.ResumeLayout(false);
            this.ResumeLayout(false);
        }
    }
}