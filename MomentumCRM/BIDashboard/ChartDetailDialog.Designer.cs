namespace MomentumCRM.Forms
{
    partial class ChartDetailDialog
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.Panel headerPanel;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblSubtitle;
        private MomentumCRM.UIComponents.StyledButton btnRetention;
        private MomentumCRM.UIComponents.StyledButton btnOpen;
        private MomentumCRM.UIComponents.StyledButton btnClose;
        private System.Windows.Forms.TableLayoutPanel bodyTable;
        private System.Windows.Forms.Panel leftPanel;
        private System.Windows.Forms.TableLayoutPanel leftTable;
        private MomentumCRM.UIComponents.ChartCard chart;
        private System.Windows.Forms.Label lblInsightHeading;
        private System.Windows.Forms.Label lblInsights;
        private System.Windows.Forms.Label lblNumbersHeading;
        private System.Windows.Forms.ListView list;
        private System.Windows.Forms.Panel rightCard;
        private System.Windows.Forms.TableLayoutPanel rightTable;
        private System.Windows.Forms.Label lblTableTitle;
        private System.Windows.Forms.Label lblSummary;
        private System.Windows.Forms.FlowLayoutPanel filterBar;
        private System.Windows.Forms.Label lblSearch;
        private System.Windows.Forms.TextBox txtSearch;
        private System.Windows.Forms.ComboBox cboFilter1;
        private System.Windows.Forms.ComboBox cboFilter2;
        private System.Windows.Forms.ComboBox cboFilter3;
        private MomentumCRM.UIComponents.StyledButton btnClearFilters;
        private System.Windows.Forms.DataGridView grid;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.headerPanel = new System.Windows.Forms.Panel();
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblSubtitle = new System.Windows.Forms.Label();
            this.btnRetention = new MomentumCRM.UIComponents.StyledButton();
            this.btnOpen = new MomentumCRM.UIComponents.StyledButton();
            this.btnClose = new MomentumCRM.UIComponents.StyledButton();
            this.bodyTable = new System.Windows.Forms.TableLayoutPanel();
            this.leftPanel = new System.Windows.Forms.Panel();
            this.leftTable = new System.Windows.Forms.TableLayoutPanel();
            this.chart = new MomentumCRM.UIComponents.ChartCard();
            this.lblInsightHeading = new System.Windows.Forms.Label();
            this.lblInsights = new System.Windows.Forms.Label();
            this.lblNumbersHeading = new System.Windows.Forms.Label();
            this.list = new System.Windows.Forms.ListView();
            this.rightCard = new System.Windows.Forms.Panel();
            this.rightTable = new System.Windows.Forms.TableLayoutPanel();
            this.lblTableTitle = new System.Windows.Forms.Label();
            this.lblSummary = new System.Windows.Forms.Label();
            this.filterBar = new System.Windows.Forms.FlowLayoutPanel();
            this.lblSearch = new System.Windows.Forms.Label();
            this.txtSearch = new System.Windows.Forms.TextBox();
            this.cboFilter1 = new System.Windows.Forms.ComboBox();
            this.cboFilter2 = new System.Windows.Forms.ComboBox();
            this.cboFilter3 = new System.Windows.Forms.ComboBox();
            this.btnClearFilters = new MomentumCRM.UIComponents.StyledButton();
            this.grid = new System.Windows.Forms.DataGridView();
            this.headerPanel.SuspendLayout();
            this.bodyTable.SuspendLayout();
            this.leftPanel.SuspendLayout();
            this.leftTable.SuspendLayout();
            this.rightCard.SuspendLayout();
            this.rightTable.SuspendLayout();
            this.filterBar.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.grid)).BeginInit();
            this.SuspendLayout();

            // headerPanel
            this.headerPanel.BackColor = System.Drawing.Color.FromArgb(244, 245, 248);
            this.headerPanel.Controls.Add(this.lblTitle);
            this.headerPanel.Controls.Add(this.lblSubtitle);
            this.headerPanel.Controls.Add(this.btnRetention);
            this.headerPanel.Controls.Add(this.btnOpen);
            this.headerPanel.Controls.Add(this.btnClose);
            this.headerPanel.Dock = System.Windows.Forms.DockStyle.Top;
            this.headerPanel.Size = new System.Drawing.Size(1240, 92);

            // lblTitle
            this.lblTitle.AutoSize = true;
            this.lblTitle.Location = new System.Drawing.Point(24, 16);
            this.lblTitle.Text = "Chart";
            this.lblTitle.UseMnemonic = false;

            // lblSubtitle
            this.lblSubtitle.AutoSize = true;
            this.lblSubtitle.Location = new System.Drawing.Point(26, 56);
            this.lblSubtitle.Text = "The chart, what it means and the records behind it.";
            this.lblSubtitle.UseMnemonic = false;

            // btnRetention: offers a promotion to the customers this chart shows are at risk (Admin only, set per chart)
            this.btnRetention.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnRetention.Kind = MomentumCRM.UIComponents.ButtonKind.Primary;
            this.btnRetention.Location = new System.Drawing.Point(796, 24);
            this.btnRetention.Size = new System.Drawing.Size(160, 42);
            this.btnRetention.Text = "Open Retention";
            this.btnRetention.Visible = false;

            // btnOpen
            this.btnOpen.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnOpen.Kind = MomentumCRM.UIComponents.ButtonKind.Primary;
            this.btnOpen.Location = new System.Drawing.Point(966, 24);
            this.btnOpen.Size = new System.Drawing.Size(130, 42);
            this.btnOpen.Text = "Open";

            // btnClose
            this.btnClose.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnClose.Kind = MomentumCRM.UIComponents.ButtonKind.Outline;
            this.btnClose.Location = new System.Drawing.Point(1106, 24);
            this.btnClose.Size = new System.Drawing.Size(110, 42);
            this.btnClose.Text = "Close";

            // bodyTable: the chart and the text on the left, the table on the right
            this.bodyTable.ColumnCount = 2;
            this.bodyTable.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 470F));
            this.bodyTable.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.bodyTable.RowCount = 1;
            this.bodyTable.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.bodyTable.Controls.Add(this.leftPanel, 0, 0);
            this.bodyTable.Controls.Add(this.rightCard, 1, 0);
            this.bodyTable.Dock = System.Windows.Forms.DockStyle.Fill;
            this.bodyTable.Padding = new System.Windows.Forms.Padding(24, 0, 24, 24);

            // leftPanel (scrolls when the window is short)
            this.leftPanel.AutoScroll = true;
            this.leftPanel.Controls.Add(this.leftTable);
            this.leftPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.leftPanel.Margin = new System.Windows.Forms.Padding(0);

            // leftTable: chart, "What it means", the text, "The numbers behind it", the list
            this.leftTable.AutoSize = true;
            this.leftTable.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.leftTable.ColumnCount = 1;
            this.leftTable.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.leftTable.RowCount = 5;
            this.leftTable.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 330F));
            this.leftTable.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.leftTable.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.leftTable.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.leftTable.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 240F));
            this.leftTable.Controls.Add(this.chart, 0, 0);
            this.leftTable.Controls.Add(this.lblInsightHeading, 0, 1);
            this.leftTable.Controls.Add(this.lblInsights, 0, 2);
            this.leftTable.Controls.Add(this.lblNumbersHeading, 0, 3);
            this.leftTable.Controls.Add(this.list, 0, 4);
            this.leftTable.Dock = System.Windows.Forms.DockStyle.Top;
            this.leftTable.Size = new System.Drawing.Size(446, 700);

            // chart
            this.chart.Dock = System.Windows.Forms.DockStyle.Fill;
            this.chart.Margin = new System.Windows.Forms.Padding(0, 0, 0, 16);

            // lblInsightHeading
            this.lblInsightHeading.AutoSize = true;
            this.lblInsightHeading.Margin = new System.Windows.Forms.Padding(2, 0, 3, 6);
            this.lblInsightHeading.Text = "What it means";

            // lblInsights
            this.lblInsights.AutoSize = true;
            this.lblInsights.MaximumSize = new System.Drawing.Size(430, 0);
            this.lblInsights.Margin = new System.Windows.Forms.Padding(2, 0, 3, 16);
            this.lblInsights.Text = "Insights appear here.";
            this.lblInsights.UseMnemonic = false;

            // lblNumbersHeading
            this.lblNumbersHeading.AutoSize = true;
            this.lblNumbersHeading.Margin = new System.Windows.Forms.Padding(2, 0, 3, 6);
            this.lblNumbersHeading.Text = "The numbers behind it";

            // list
            this.list.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.list.Dock = System.Windows.Forms.DockStyle.Fill;
            this.list.FullRowSelect = true;
            this.list.HeaderStyle = System.Windows.Forms.ColumnHeaderStyle.Nonclickable;
            this.list.Margin = new System.Windows.Forms.Padding(0, 0, 0, 0);
            this.list.View = System.Windows.Forms.View.Details;

            // rightCard: a white card around the table
            this.rightCard.BackColor = System.Drawing.Color.White;
            this.rightCard.Controls.Add(this.rightTable);
            this.rightCard.Dock = System.Windows.Forms.DockStyle.Fill;
            this.rightCard.Margin = new System.Windows.Forms.Padding(0);
            this.rightCard.Padding = new System.Windows.Forms.Padding(20, 16, 20, 16);

            // rightTable: heading, count line, grid
            this.rightTable.ColumnCount = 1;
            this.rightTable.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.rightTable.RowCount = 4;
            this.rightTable.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.rightTable.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.rightTable.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.rightTable.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.rightTable.Controls.Add(this.lblTableTitle, 0, 0);
            this.rightTable.Controls.Add(this.lblSummary, 0, 1);
            this.rightTable.Controls.Add(this.filterBar, 0, 2);
            this.rightTable.Controls.Add(this.grid, 0, 3);
            this.rightTable.Dock = System.Windows.Forms.DockStyle.Fill;

            // lblTableTitle
            this.lblTableTitle.AutoSize = true;
            this.lblTableTitle.Margin = new System.Windows.Forms.Padding(0, 0, 0, 2);
            this.lblTableTitle.Text = "Supporting records";
            this.lblTableTitle.UseMnemonic = false;

            // lblSummary
            this.lblSummary.AutoSize = true;
            this.lblSummary.Margin = new System.Windows.Forms.Padding(0, 0, 0, 10);
            this.lblSummary.Text = "";
            this.lblSummary.UseMnemonic = false;

            // filterBar: search and up to three drop-downs (which columns they filter is set per chart), shown when records arrive
            this.filterBar.AutoSize = true;
            this.filterBar.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.filterBar.Controls.Add(this.lblSearch);
            this.filterBar.Controls.Add(this.txtSearch);
            this.filterBar.Controls.Add(this.cboFilter1);
            this.filterBar.Controls.Add(this.cboFilter2);
            this.filterBar.Controls.Add(this.cboFilter3);
            this.filterBar.Controls.Add(this.btnClearFilters);
            this.filterBar.Dock = System.Windows.Forms.DockStyle.Top;
            this.filterBar.Margin = new System.Windows.Forms.Padding(0, 0, 0, 8);
            this.filterBar.Visible = false;

            // lblSearch
            this.lblSearch.AutoSize = true;
            this.lblSearch.Margin = new System.Windows.Forms.Padding(0, 8, 6, 0);
            this.lblSearch.Text = "Search";
            this.lblSearch.UseMnemonic = false;

            // txtSearch
            this.txtSearch.Margin = new System.Windows.Forms.Padding(0, 4, 12, 0);
            this.txtSearch.MaxLength = 100;
            this.txtSearch.Size = new System.Drawing.Size(190, 27);

            // cboFilter1
            this.cboFilter1.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboFilter1.Margin = new System.Windows.Forms.Padding(0, 4, 10, 0);
            this.cboFilter1.Size = new System.Drawing.Size(150, 28);
            this.cboFilter1.Visible = false;

            // cboFilter2
            this.cboFilter2.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboFilter2.Margin = new System.Windows.Forms.Padding(0, 4, 10, 0);
            this.cboFilter2.Size = new System.Drawing.Size(150, 28);
            this.cboFilter2.Visible = false;

            // cboFilter3
            this.cboFilter3.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboFilter3.Margin = new System.Windows.Forms.Padding(0, 4, 10, 0);
            this.cboFilter3.Size = new System.Drawing.Size(150, 28);
            this.cboFilter3.Visible = false;

            // btnClearFilters
            this.btnClearFilters.Kind = MomentumCRM.UIComponents.ButtonKind.Outline;
            this.btnClearFilters.Margin = new System.Windows.Forms.Padding(0, 2, 0, 0);
            this.btnClearFilters.Size = new System.Drawing.Size(100, 32);
            this.btnClearFilters.Text = "Clear";
            this.btnClearFilters.Visible = false;

            // grid (the columns are made when the records arrive)
            this.grid.AllowUserToAddRows = false;
            this.grid.AllowUserToDeleteRows = false;
            this.grid.BackgroundColor = System.Drawing.Color.White;
            this.grid.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.grid.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.grid.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            this.grid.ColumnHeadersHeight = 38;
            this.grid.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.grid.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grid.EnableHeadersVisualStyles = false;
            this.grid.Margin = new System.Windows.Forms.Padding(0);
            this.grid.ReadOnly = true;
            this.grid.RowHeadersVisible = false;
            this.grid.RowTemplate.Height = 32;

            // ChartDetailDialog
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.FromArgb(244, 245, 248);
            this.ClientSize = new System.Drawing.Size(1240, 780);
            this.Controls.Add(this.bodyTable);
            this.Controls.Add(this.headerPanel);
            this.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.MaximizeBox = true;
            this.MinimizeBox = false;
            this.MinimumSize = new System.Drawing.Size(1000, 640);
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Chart";

            this.headerPanel.ResumeLayout(false);
            this.headerPanel.PerformLayout();
            this.bodyTable.ResumeLayout(false);
            this.leftPanel.ResumeLayout(false);
            this.leftPanel.PerformLayout();
            this.leftTable.ResumeLayout(false);
            this.leftTable.PerformLayout();
            this.rightCard.ResumeLayout(false);
            this.rightTable.ResumeLayout(false);
            this.rightTable.PerformLayout();
            this.filterBar.ResumeLayout(false);
            this.filterBar.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.grid)).EndInit();
            this.ResumeLayout(false);
        }
    }
}