namespace MomentumCRM.Forms
{
    partial class RetentionHistoryDialog
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.Panel headerPanel;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblSubtitle;
        private MomentumCRM.UIComponents.StyledButton btnClose;
        private System.Windows.Forms.Panel bodyPanel;
        private System.Windows.Forms.FlowLayoutPanel filterBar;
        private System.Windows.Forms.Label lblSearch;
        private System.Windows.Forms.TextBox txtSearch;
        private System.Windows.Forms.ComboBox cboAction;
        private MomentumCRM.UIComponents.StyledButton btnRefresh;
        private System.Windows.Forms.Label lblSummary;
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
            this.btnClose = new MomentumCRM.UIComponents.StyledButton();
            this.bodyPanel = new System.Windows.Forms.Panel();
            this.filterBar = new System.Windows.Forms.FlowLayoutPanel();
            this.lblSearch = new System.Windows.Forms.Label();
            this.txtSearch = new System.Windows.Forms.TextBox();
            this.cboAction = new System.Windows.Forms.ComboBox();
            this.btnRefresh = new MomentumCRM.UIComponents.StyledButton();
            this.lblSummary = new System.Windows.Forms.Label();
            this.grid = new System.Windows.Forms.DataGridView();
            this.headerPanel.SuspendLayout();
            this.bodyPanel.SuspendLayout();
            this.filterBar.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.grid)).BeginInit();
            this.SuspendLayout();

            // headerPanel
            this.headerPanel.BackColor = System.Drawing.Color.FromArgb(244, 245, 248);
            this.headerPanel.Controls.Add(this.lblTitle);
            this.headerPanel.Controls.Add(this.lblSubtitle);
            this.headerPanel.Controls.Add(this.btnClose);
            this.headerPanel.Dock = System.Windows.Forms.DockStyle.Top;
            this.headerPanel.Size = new System.Drawing.Size(1100, 92);

            // lblTitle
            this.lblTitle.AutoSize = true;
            this.lblTitle.Location = new System.Drawing.Point(24, 16);
            this.lblTitle.Text = "Customer actions";
            this.lblTitle.UseMnemonic = false;

            // lblSubtitle
            this.lblSubtitle.AutoSize = true;
            this.lblSubtitle.Location = new System.Drawing.Point(26, 56);
            this.lblSubtitle.Text = "Promotions offered or taken back through Open Retention, and why.";
            this.lblSubtitle.UseMnemonic = false;

            // btnClose
            this.btnClose.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnClose.Kind = MomentumCRM.UIComponents.ButtonKind.Outline;
            this.btnClose.Location = new System.Drawing.Point(966, 24);
            this.btnClose.Size = new System.Drawing.Size(110, 42);
            this.btnClose.Text = "Close";

            // bodyPanel: filters, the count line and the table (the grid goes in first so it fills what is left)
            this.bodyPanel.Controls.Add(this.grid);
            this.bodyPanel.Controls.Add(this.lblSummary);
            this.bodyPanel.Controls.Add(this.filterBar);
            this.bodyPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.bodyPanel.Padding = new System.Windows.Forms.Padding(24, 0, 24, 24);

            // filterBar
            this.filterBar.AutoSize = true;
            this.filterBar.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.filterBar.Controls.Add(this.lblSearch);
            this.filterBar.Controls.Add(this.txtSearch);
            this.filterBar.Controls.Add(this.cboAction);
            this.filterBar.Controls.Add(this.btnRefresh);
            this.filterBar.Dock = System.Windows.Forms.DockStyle.Top;

            // lblSearch
            this.lblSearch.AutoSize = true;
            this.lblSearch.Margin = new System.Windows.Forms.Padding(0, 8, 6, 0);
            this.lblSearch.Text = "Search";
            this.lblSearch.UseMnemonic = false;

            // txtSearch
            this.txtSearch.Margin = new System.Windows.Forms.Padding(0, 4, 12, 0);
            this.txtSearch.MaxLength = 100;
            this.txtSearch.Size = new System.Drawing.Size(240, 27);

            // cboAction
            this.cboAction.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboAction.Margin = new System.Windows.Forms.Padding(0, 4, 12, 0);
            this.cboAction.Size = new System.Drawing.Size(150, 28);

            // btnRefresh
            this.btnRefresh.Kind = MomentumCRM.UIComponents.ButtonKind.Outline;
            this.btnRefresh.Margin = new System.Windows.Forms.Padding(0, 2, 0, 0);
            this.btnRefresh.Size = new System.Drawing.Size(100, 32);
            this.btnRefresh.Text = "Refresh";

            // lblSummary
            this.lblSummary.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblSummary.Padding = new System.Windows.Forms.Padding(0, 10, 0, 8);
            this.lblSummary.Size = new System.Drawing.Size(1000, 34);
            this.lblSummary.Text = "";
            this.lblSummary.UseMnemonic = false;

            // grid (the columns are made in the constructor)
            this.grid.AllowUserToAddRows = false;
            this.grid.AllowUserToDeleteRows = false;
            this.grid.AllowUserToResizeRows = false;
            this.grid.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.AllCells;
            this.grid.BackgroundColor = System.Drawing.Color.White;
            this.grid.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.grid.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.grid.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            this.grid.ColumnHeadersHeight = 38;
            this.grid.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.grid.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grid.EnableHeadersVisualStyles = false;
            this.grid.ReadOnly = true;
            this.grid.RowHeadersVisible = false;
            this.grid.RowTemplate.Height = 34;
            this.grid.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;

            // RetentionHistoryDialog
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.FromArgb(244, 245, 248);
            this.ClientSize = new System.Drawing.Size(1100, 680);
            this.Controls.Add(this.bodyPanel);
            this.Controls.Add(this.headerPanel);
            this.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.MinimizeBox = false;
            this.MinimumSize = new System.Drawing.Size(900, 520);
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Customer actions";

            this.headerPanel.ResumeLayout(false);
            this.headerPanel.PerformLayout();
            this.bodyPanel.ResumeLayout(false);
            this.bodyPanel.PerformLayout();
            this.filterBar.ResumeLayout(false);
            this.filterBar.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.grid)).EndInit();
            this.ResumeLayout(false);
        }
    }
}