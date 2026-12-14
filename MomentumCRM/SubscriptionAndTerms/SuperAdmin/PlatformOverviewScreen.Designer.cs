namespace MomentumCRM.UserControls
{
    partial class PlatformOverviewScreen
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.Panel headerPanel;
        private System.Windows.Forms.Label lblEyebrow;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblSubtitle;
        private System.Windows.Forms.Panel scrollPanel;
        private System.Windows.Forms.Panel statsHost;
        private MomentumCRM.UIComponents.StatStrip stats;
        private System.Windows.Forms.TableLayoutPanel table;
        private MomentumCRM.UIComponents.ChartCard byPlan;
        private MomentumCRM.UIComponents.ChartCard seats;
        private MomentumCRM.UIComponents.ChartCard ending;
        private MomentumCRM.UIComponents.ChartCard status;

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
            this.statsHost = new System.Windows.Forms.Panel();
            this.stats = new MomentumCRM.UIComponents.StatStrip();
            this.table = new System.Windows.Forms.TableLayoutPanel();
            this.byPlan = new MomentumCRM.UIComponents.ChartCard();
            this.seats = new MomentumCRM.UIComponents.ChartCard();
            this.ending = new MomentumCRM.UIComponents.ChartCard();
            this.status = new MomentumCRM.UIComponents.ChartCard();
            this.headerPanel.SuspendLayout();
            this.scrollPanel.SuspendLayout();
            this.statsHost.SuspendLayout();
            this.table.SuspendLayout();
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
            this.lblEyebrow.Text = "PLATFORM";
            this.lblEyebrow.UseMnemonic = false;

            // lblTitle
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 21F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(10, 18, 44);
            this.lblTitle.Location = new System.Drawing.Point(20, 38);
            this.lblTitle.Text = "Overview";
            this.lblTitle.UseMnemonic = false;

            // lblSubtitle
            this.lblSubtitle.AutoSize = true;
            this.lblSubtitle.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.lblSubtitle.ForeColor = System.Drawing.Color.FromArgb(104, 117, 156);
            this.lblSubtitle.Location = new System.Drawing.Point(24, 82);
            this.lblSubtitle.Text = "How Momentum is doing across every agency.";
            this.lblSubtitle.UseMnemonic = false;


            // scrollPanel: the page scrolls, the header stays
            this.scrollPanel.AutoScroll = true;
            this.scrollPanel.BackColor = System.Drawing.Color.FromArgb(244, 245, 248);
            this.scrollPanel.Controls.Add(this.table);
            this.scrollPanel.Controls.Add(this.statsHost);
            this.scrollPanel.Dock = System.Windows.Forms.DockStyle.Fill;

            // statsHost
            this.statsHost.BackColor = System.Drawing.Color.FromArgb(244, 245, 248);
            this.statsHost.Controls.Add(this.stats);
            this.statsHost.Dock = System.Windows.Forms.DockStyle.Top;
            this.statsHost.Padding = new System.Windows.Forms.Padding(0, 0, 0, 16);
            this.statsHost.Size = new System.Drawing.Size(1000, 120);

            // stats
            this.stats.Dock = System.Windows.Forms.DockStyle.Fill;




            // table: six columns, three rows of charts
            this.table.ColumnCount = 6;
            for (int i = 0; i < 6; i++)
                this.table.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 16.66667F));
            this.table.RowCount = 2;
            this.table.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 340F));
            this.table.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 280F));
            this.table.Controls.Add(this.byPlan, 0, 0);
            this.table.Controls.Add(this.seats, 2, 0);
            this.table.Controls.Add(this.ending, 0, 1);
            this.table.Controls.Add(this.status, 3, 1);
            this.table.SetColumnSpan(this.byPlan, 2);
            this.table.SetColumnSpan(this.seats, 4);
            this.table.SetColumnSpan(this.ending, 3);
            this.table.SetColumnSpan(this.status, 3);
            this.table.Dock = System.Windows.Forms.DockStyle.Top;
            this.table.Size = new System.Drawing.Size(1000, 650);

            // the chart cards (their kind and titles are set in the constructor)
            this.byPlan.Dock = System.Windows.Forms.DockStyle.Fill;
            this.byPlan.Margin = new System.Windows.Forms.Padding(0, 0, 16, 16);
            this.seats.Dock = System.Windows.Forms.DockStyle.Fill;
            this.seats.Margin = new System.Windows.Forms.Padding(0, 0, 16, 16);
            this.ending.Dock = System.Windows.Forms.DockStyle.Fill;
            this.ending.Margin = new System.Windows.Forms.Padding(0, 0, 16, 16);
            this.status.Dock = System.Windows.Forms.DockStyle.Fill;
            this.status.Margin = new System.Windows.Forms.Padding(0, 0, 16, 16);

            // PlatformOverviewScreen
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.FromArgb(244, 245, 248);
            this.Controls.Add(this.scrollPanel);
            this.Controls.Add(this.headerPanel);
            this.Size = new System.Drawing.Size(1000, 700);

            this.headerPanel.ResumeLayout(false);
            this.headerPanel.PerformLayout();
            this.statsHost.ResumeLayout(false);
            this.table.ResumeLayout(false);
            this.scrollPanel.ResumeLayout(false);
            this.ResumeLayout(false);
        }
    }
}