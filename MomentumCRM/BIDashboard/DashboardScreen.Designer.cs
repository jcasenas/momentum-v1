namespace MomentumCRM.UserControls
{
    partial class DashboardScreen
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.Panel headerPanel;
        private System.Windows.Forms.Label lblEyebrow;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblSubtitle;
        private System.Windows.Forms.DateTimePicker dtpFrom;
        private System.Windows.Forms.Label lblTo;
        private System.Windows.Forms.DateTimePicker dtpTo;
        private System.Windows.Forms.Button btnActions;
        private System.Windows.Forms.Button btnReports;
        private System.Windows.Forms.Panel scrollPanel;
        private System.Windows.Forms.Panel statsHost;
        private MomentumCRM.UIComponents.StatStrip stats;
        private System.Windows.Forms.Panel headingPanel;
        private System.Windows.Forms.Label lblOverview;
        private System.Windows.Forms.Label lblOverviewSub;
        private System.Windows.Forms.TableLayoutPanel table;
        private MomentumCRM.UIComponents.ChartCard output;
        private MomentumCRM.UIComponents.ChartCard lapse;
        private MomentumCRM.UIComponents.ChartCard pipeline;
        private MomentumCRM.UIComponents.ChartCard revenue;
        private MomentumCRM.UIComponents.ChartCard contracts;
        private MomentumCRM.UIComponents.ChartCard portfolio;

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
            this.dtpFrom = new System.Windows.Forms.DateTimePicker();
            this.lblTo = new System.Windows.Forms.Label();
            this.dtpTo = new System.Windows.Forms.DateTimePicker();
            this.btnActions = new System.Windows.Forms.Button();
            this.btnReports = new System.Windows.Forms.Button();
            this.scrollPanel = new System.Windows.Forms.Panel();
            this.statsHost = new System.Windows.Forms.Panel();
            this.stats = new MomentumCRM.UIComponents.StatStrip();
            this.headingPanel = new System.Windows.Forms.Panel();
            this.lblOverview = new System.Windows.Forms.Label();
            this.lblOverviewSub = new System.Windows.Forms.Label();
            this.table = new System.Windows.Forms.TableLayoutPanel();
            this.output = new MomentumCRM.UIComponents.ChartCard();
            this.lapse = new MomentumCRM.UIComponents.ChartCard();
            this.pipeline = new MomentumCRM.UIComponents.ChartCard();
            this.revenue = new MomentumCRM.UIComponents.ChartCard();
            this.contracts = new MomentumCRM.UIComponents.ChartCard();
            this.portfolio = new MomentumCRM.UIComponents.ChartCard();
            this.headerPanel.SuspendLayout();
            this.scrollPanel.SuspendLayout();
            this.statsHost.SuspendLayout();
            this.headingPanel.SuspendLayout();
            this.table.SuspendLayout();
            this.SuspendLayout();

            // headerPanel
            this.headerPanel.BackColor = System.Drawing.Color.FromArgb(244, 245, 248);
            this.headerPanel.Controls.Add(this.lblEyebrow);
            this.headerPanel.Controls.Add(this.lblTitle);
            this.headerPanel.Controls.Add(this.lblSubtitle);
            this.headerPanel.Controls.Add(this.dtpFrom);
            this.headerPanel.Controls.Add(this.lblTo);
            this.headerPanel.Controls.Add(this.dtpTo);
            this.headerPanel.Controls.Add(this.btnActions);
            this.headerPanel.Controls.Add(this.btnReports);
            this.headerPanel.Dock = System.Windows.Forms.DockStyle.Top;
            this.headerPanel.Size = new System.Drawing.Size(1000, 110);

            // lblEyebrow
            this.lblEyebrow.AutoSize = true;
            this.lblEyebrow.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblEyebrow.ForeColor = System.Drawing.Color.FromArgb(48, 92, 222);
            this.lblEyebrow.Location = new System.Drawing.Point(24, 20);
            this.lblEyebrow.Text = "ADMIN WORKSPACE";
            this.lblEyebrow.UseMnemonic = false;

            // lblTitle
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 21F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(10, 18, 44);
            this.lblTitle.Location = new System.Drawing.Point(20, 38);
            this.lblTitle.Text = "Dashboard";
            this.lblTitle.UseMnemonic = false;

            // lblSubtitle
            this.lblSubtitle.AutoSize = true;
            this.lblSubtitle.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.lblSubtitle.ForeColor = System.Drawing.Color.FromArgb(104, 117, 156);
            this.lblSubtitle.Location = new System.Drawing.Point(24, 82);
            this.lblSubtitle.Text = "Monitor customer operations, production, and revenue across Momentum.";
            this.lblSubtitle.UseMnemonic = false;

            // dtpFrom: the start of the date range (the time-based charts follow From and To)
            this.dtpFrom.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.dtpFrom.CustomFormat = "MMM d, yyyy";
            this.dtpFrom.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.dtpFrom.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpFrom.Location = new System.Drawing.Point(684, 34);
            this.dtpFrom.Size = new System.Drawing.Size(130, 26);

            // lblTo
            this.lblTo.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblTo.AutoSize = true;
            this.lblTo.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblTo.ForeColor = System.Drawing.Color.FromArgb(104, 117, 156);
            this.lblTo.Location = new System.Drawing.Point(819, 38);
            this.lblTo.Text = "to";
            this.lblTo.UseMnemonic = false;

            // dtpTo: the end of the date range
            this.dtpTo.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.dtpTo.CustomFormat = "MMM d, yyyy";
            this.dtpTo.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.dtpTo.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpTo.Location = new System.Drawing.Point(838, 34);
            this.dtpTo.Size = new System.Drawing.Size(130, 26);

            // btnActions: opens the customer actions history (outline button, left of Reports)
            this.btnActions.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnActions.BackColor = System.Drawing.Color.White;
            this.btnActions.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(48, 92, 222);
            this.btnActions.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnActions.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            this.btnActions.ForeColor = System.Drawing.Color.FromArgb(48, 92, 222);
            this.btnActions.Location = new System.Drawing.Point(398, 33);
            this.btnActions.Size = new System.Drawing.Size(150, 30);
            this.btnActions.Text = "Customer actions";
            this.btnActions.UseVisualStyleBackColor = false;

            // btnReports: opens the Reports window (outline button, left of the date range)
            this.btnReports.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnReports.BackColor = System.Drawing.Color.White;
            this.btnReports.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(48, 92, 222);
            this.btnReports.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnReports.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            this.btnReports.ForeColor = System.Drawing.Color.FromArgb(48, 92, 222);
            this.btnReports.Location = new System.Drawing.Point(558, 33);
            this.btnReports.Size = new System.Drawing.Size(114, 30);
            this.btnReports.Text = "Reports";
            this.btnReports.UseVisualStyleBackColor = false;

            // scrollPanel: the page scrolls, the header stays
            this.scrollPanel.AutoScroll = true;
            this.scrollPanel.BackColor = System.Drawing.Color.FromArgb(244, 245, 248);
            this.scrollPanel.Controls.Add(this.table);
            this.scrollPanel.Controls.Add(this.headingPanel);
            this.scrollPanel.Controls.Add(this.statsHost);
            this.scrollPanel.Dock = System.Windows.Forms.DockStyle.Fill;

            // statsHost
            this.statsHost.BackColor = System.Drawing.Color.FromArgb(244, 245, 248);
            this.statsHost.Controls.Add(this.stats);
            this.statsHost.Dock = System.Windows.Forms.DockStyle.Top;
            this.statsHost.Padding = new System.Windows.Forms.Padding(0, 0, 16, 16);   // same 16 on the right as the chart cards
            this.statsHost.Size = new System.Drawing.Size(1000, 120);

            // stats
            this.stats.Dock = System.Windows.Forms.DockStyle.Fill;

            // headingPanel
            this.headingPanel.BackColor = System.Drawing.Color.FromArgb(244, 245, 248);
            this.headingPanel.Controls.Add(this.lblOverview);
            this.headingPanel.Controls.Add(this.lblOverviewSub);
            this.headingPanel.Dock = System.Windows.Forms.DockStyle.Top;
            this.headingPanel.Size = new System.Drawing.Size(1000, 64);

            // lblOverview
            this.lblOverview.AutoSize = true;
            this.lblOverview.Font = new System.Drawing.Font("Segoe UI", 15F, System.Drawing.FontStyle.Bold);
            this.lblOverview.ForeColor = System.Drawing.Color.FromArgb(10, 18, 44);
            this.lblOverview.Location = new System.Drawing.Point(0, 4);
            this.lblOverview.Text = "Business overview";
            this.lblOverview.UseMnemonic = false;

            // lblOverviewSub
            this.lblOverviewSub.AutoSize = true;
            this.lblOverviewSub.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblOverviewSub.ForeColor = System.Drawing.Color.FromArgb(104, 117, 156);
            this.lblOverviewSub.Location = new System.Drawing.Point(2, 34);
            this.lblOverviewSub.Text = "Operational performance and portfolio health.";
            this.lblOverviewSub.UseMnemonic = false;

            // table: six columns, three rows of charts
            this.table.ColumnCount = 6;
            this.table.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 16.66667F));
            this.table.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 16.66667F));
            this.table.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 16.66667F));
            this.table.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 16.66667F));
            this.table.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 16.66667F));
            this.table.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 16.66667F));
            this.table.RowCount = 3;
            this.table.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 340F));
            this.table.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 340F));
            this.table.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 340F));
            // row 1: revenue | contracts expiring, row 2: payment lapse | customers by status, row 3: output | bottlenecks
            this.table.Controls.Add(this.revenue, 0, 0);
            this.table.Controls.Add(this.contracts, 3, 0);
            this.table.Controls.Add(this.lapse, 0, 1);
            this.table.Controls.Add(this.portfolio, 3, 1);
            this.table.Controls.Add(this.output, 0, 2);
            this.table.Controls.Add(this.pipeline, 3, 2);
            this.table.SetColumnSpan(this.output, 3);
            this.table.SetColumnSpan(this.lapse, 3);
            this.table.SetColumnSpan(this.pipeline, 3);
            this.table.SetColumnSpan(this.revenue, 3);
            this.table.SetColumnSpan(this.contracts, 3);
            this.table.SetColumnSpan(this.portfolio, 3);
            this.table.Dock = System.Windows.Forms.DockStyle.Top;
            this.table.Size = new System.Drawing.Size(1000, 1020);

            // the chart cards (their kind and titles are set in the constructor)
            this.output.Dock = System.Windows.Forms.DockStyle.Fill;
            this.output.Margin = new System.Windows.Forms.Padding(0, 0, 16, 16);
            this.lapse.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lapse.Margin = new System.Windows.Forms.Padding(0, 0, 16, 16);
            this.pipeline.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pipeline.Margin = new System.Windows.Forms.Padding(0, 0, 16, 16);
            this.revenue.Dock = System.Windows.Forms.DockStyle.Fill;
            this.revenue.Margin = new System.Windows.Forms.Padding(0, 0, 16, 16);
            this.contracts.Dock = System.Windows.Forms.DockStyle.Fill;
            this.contracts.Margin = new System.Windows.Forms.Padding(0, 0, 16, 16);
            this.portfolio.Dock = System.Windows.Forms.DockStyle.Fill;
            this.portfolio.Margin = new System.Windows.Forms.Padding(0, 0, 16, 16);

            // DashboardScreen
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(244, 245, 248);
            this.Controls.Add(this.scrollPanel);
            this.Controls.Add(this.headerPanel);
            this.Size = new System.Drawing.Size(1000, 700);

            this.headerPanel.ResumeLayout(false);
            this.headerPanel.PerformLayout();
            this.statsHost.ResumeLayout(false);
            this.headingPanel.ResumeLayout(false);
            this.headingPanel.PerformLayout();
            this.table.ResumeLayout(false);
            this.scrollPanel.ResumeLayout(false);
            this.ResumeLayout(false);
        }
    }
}