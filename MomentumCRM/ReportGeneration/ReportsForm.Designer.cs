namespace MomentumCRM.Forms
{
    partial class ReportsForm
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.FlowLayoutPanel controlsRow;
        private System.Windows.Forms.Label lblReport;
        private System.Windows.Forms.ComboBox cboReport;
        private System.Windows.Forms.Label lblFrom;
        private System.Windows.Forms.DateTimePicker dtpFrom;
        private System.Windows.Forms.Label lblTo;
        private System.Windows.Forms.DateTimePicker dtpTo;
        private MomentumCRM.UIComponents.StyledButton btnRun;
        private MomentumCRM.UIComponents.StyledButton btnExport;
        private System.Windows.Forms.Panel titleBlock;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblSubtitle;
        private System.Windows.Forms.Label lblSummary;
        private System.Windows.Forms.DataGridView grid;
        private System.Windows.Forms.Panel historyPanel;
        private System.Windows.Forms.FlowLayoutPanel historyHeader;
        private System.Windows.Forms.Label lblHistory;
        private System.Windows.Forms.TextBox txtHistorySearch;
        private MomentumCRM.UIComponents.StyledButton btnOpen;
        private MomentumCRM.UIComponents.StyledButton btnRegenerate;
        private System.Windows.Forms.Label lblHistoryCount;
        private System.Windows.Forms.DataGridView gridHistory;
        private System.Windows.Forms.DataGridViewTextBoxColumn colWhen;
        private System.Windows.Forms.DataGridViewTextBoxColumn colReport;
        private System.Windows.Forms.DataGridViewTextBoxColumn colPeriod;
        private System.Windows.Forms.DataGridViewTextBoxColumn colRows;
        private System.Windows.Forms.DataGridViewTextBoxColumn colBy;
        private System.Windows.Forms.DataGridViewTextBoxColumn colFile;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.controlsRow = new System.Windows.Forms.FlowLayoutPanel();
            this.lblReport = new System.Windows.Forms.Label();
            this.cboReport = new System.Windows.Forms.ComboBox();
            this.lblFrom = new System.Windows.Forms.Label();
            this.dtpFrom = new System.Windows.Forms.DateTimePicker();
            this.lblTo = new System.Windows.Forms.Label();
            this.dtpTo = new System.Windows.Forms.DateTimePicker();
            this.btnRun = new MomentumCRM.UIComponents.StyledButton();
            this.btnExport = new MomentumCRM.UIComponents.StyledButton();
            this.titleBlock = new System.Windows.Forms.Panel();
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblSubtitle = new System.Windows.Forms.Label();
            this.lblSummary = new System.Windows.Forms.Label();
            this.grid = new System.Windows.Forms.DataGridView();
            this.historyPanel = new System.Windows.Forms.Panel();
            this.historyHeader = new System.Windows.Forms.FlowLayoutPanel();
            this.lblHistory = new System.Windows.Forms.Label();
            this.txtHistorySearch = new System.Windows.Forms.TextBox();
            this.btnOpen = new MomentumCRM.UIComponents.StyledButton();
            this.btnRegenerate = new MomentumCRM.UIComponents.StyledButton();
            this.lblHistoryCount = new System.Windows.Forms.Label();
            this.gridHistory = new System.Windows.Forms.DataGridView();
            this.colWhen = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colReport = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colPeriod = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colRows = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colBy = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colFile = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.controlsRow.SuspendLayout();
            this.titleBlock.SuspendLayout();
            this.historyPanel.SuspendLayout();
            this.historyHeader.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.grid)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridHistory)).BeginInit();
            this.SuspendLayout();

            // controlsRow
            this.controlsRow.BackColor = System.Drawing.Color.White;
            this.controlsRow.Controls.Add(this.lblReport);
            this.controlsRow.Controls.Add(this.cboReport);
            this.controlsRow.Controls.Add(this.lblFrom);
            this.controlsRow.Controls.Add(this.dtpFrom);
            this.controlsRow.Controls.Add(this.lblTo);
            this.controlsRow.Controls.Add(this.dtpTo);
            this.controlsRow.Controls.Add(this.btnRun);
            this.controlsRow.Controls.Add(this.btnExport);
            this.controlsRow.Dock = System.Windows.Forms.DockStyle.Top;
            this.controlsRow.Padding = new System.Windows.Forms.Padding(24, 18, 24, 0);
            this.controlsRow.Size = new System.Drawing.Size(1000, 70);
            this.controlsRow.WrapContents = false;

            // lblReport
            this.lblReport.AutoSize = true;
            this.lblReport.Margin = new System.Windows.Forms.Padding(10, 7, 4, 0);
            this.lblReport.Text = "Report";

            // cboReport
            this.cboReport.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboReport.Size = new System.Drawing.Size(230, 28);

            // lblFrom
            this.lblFrom.AutoSize = true;
            this.lblFrom.Margin = new System.Windows.Forms.Padding(10, 7, 4, 0);
            this.lblFrom.Text = "From";

            // dtpFrom
            this.dtpFrom.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpFrom.Size = new System.Drawing.Size(120, 28);

            // lblTo
            this.lblTo.AutoSize = true;
            this.lblTo.Margin = new System.Windows.Forms.Padding(10, 7, 4, 0);
            this.lblTo.Text = "To";

            // dtpTo
            this.dtpTo.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpTo.Size = new System.Drawing.Size(120, 28);

            // btnRun
            this.btnRun.Kind = MomentumCRM.UIComponents.ButtonKind.Primary;
            this.btnRun.Margin = new System.Windows.Forms.Padding(16, 0, 6, 0);
            this.btnRun.Size = new System.Drawing.Size(130, 36);
            this.btnRun.Text = "Run report";

            // btnExport
            this.btnExport.Enabled = false;
            this.btnExport.Kind = MomentumCRM.UIComponents.ButtonKind.Outline;
            this.btnExport.Size = new System.Drawing.Size(130, 36);
            this.btnExport.Text = "Export PDF";

            // titleBlock
            this.titleBlock.BackColor = System.Drawing.Color.FromArgb(244, 245, 248);
            this.titleBlock.Controls.Add(this.lblTitle);
            this.titleBlock.Controls.Add(this.lblSubtitle);
            this.titleBlock.Controls.Add(this.lblSummary);
            this.titleBlock.Dock = System.Windows.Forms.DockStyle.Top;
            this.titleBlock.Size = new System.Drawing.Size(1000, 100);

            // lblTitle
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(10, 18, 44);
            this.lblTitle.Location = new System.Drawing.Point(24, 12);
            this.lblTitle.UseMnemonic = false;

            // lblSubtitle
            this.lblSubtitle.AutoSize = true;
            this.lblSubtitle.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblSubtitle.ForeColor = System.Drawing.Color.FromArgb(104, 117, 156);
            this.lblSubtitle.Location = new System.Drawing.Point(26, 44);
            this.lblSubtitle.UseMnemonic = false;

            // lblSummary
            this.lblSummary.AutoSize = true;
            this.lblSummary.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblSummary.ForeColor = System.Drawing.Color.FromArgb(10, 18, 44);
            this.lblSummary.Location = new System.Drawing.Point(26, 68);
            this.lblSummary.UseMnemonic = false;

            // grid (the columns are made when a report is run)
            this.grid.AllowUserToAddRows = false;
            this.grid.AllowUserToDeleteRows = false;
            this.grid.BackgroundColor = System.Drawing.Color.White;
            this.grid.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.grid.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            this.grid.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.grid.ColumnHeadersHeight = 38;
            this.grid.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grid.EnableHeadersVisualStyles = false;
            this.grid.ReadOnly = true;
            this.grid.RowHeadersVisible = false;
            this.grid.RowTemplate.Height = 32;
            this.grid.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;

            // historyPanel: the export history along the bottom of the window
            this.historyPanel.BackColor = System.Drawing.Color.White;
            this.historyPanel.Controls.Add(this.gridHistory);
            this.historyPanel.Controls.Add(this.historyHeader);
            this.historyPanel.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.historyPanel.Size = new System.Drawing.Size(1000, 220);

            // historyHeader
            this.historyHeader.Controls.Add(this.lblHistory);
            this.historyHeader.Controls.Add(this.txtHistorySearch);
            this.historyHeader.Controls.Add(this.btnOpen);
            this.historyHeader.Controls.Add(this.btnRegenerate);
            this.historyHeader.Controls.Add(this.lblHistoryCount);
            this.historyHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.historyHeader.Padding = new System.Windows.Forms.Padding(24, 8, 24, 0);
            this.historyHeader.Size = new System.Drawing.Size(1000, 50);
            this.historyHeader.WrapContents = false;

            // lblHistory
            this.lblHistory.AutoSize = true;
            this.lblHistory.Margin = new System.Windows.Forms.Padding(0, 8, 16, 0);
            this.lblHistory.Text = "Recent exports";

            // txtHistorySearch
            this.txtHistorySearch.Margin = new System.Windows.Forms.Padding(0, 4, 12, 0);
            this.txtHistorySearch.Size = new System.Drawing.Size(230, 27);

            // btnOpen
            this.btnOpen.Enabled = false;
            this.btnOpen.Kind = MomentumCRM.UIComponents.ButtonKind.Outline;
            this.btnOpen.Margin = new System.Windows.Forms.Padding(0, 0, 6, 0);
            this.btnOpen.Size = new System.Drawing.Size(90, 34);
            this.btnOpen.Text = "Open";

            // btnRegenerate
            this.btnRegenerate.Enabled = false;
            this.btnRegenerate.Kind = MomentumCRM.UIComponents.ButtonKind.Outline;
            this.btnRegenerate.Margin = new System.Windows.Forms.Padding(0);
            this.btnRegenerate.Size = new System.Drawing.Size(120, 34);
            this.btnRegenerate.Text = "Re-generate";

            // lblHistoryCount
            this.lblHistoryCount.AutoSize = true;
            this.lblHistoryCount.Margin = new System.Windows.Forms.Padding(14, 9, 0, 0);

            // gridHistory
            this.gridHistory.AllowUserToAddRows = false;
            this.gridHistory.AllowUserToDeleteRows = false;
            this.gridHistory.AllowUserToResizeRows = false;
            this.gridHistory.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.gridHistory.BackgroundColor = System.Drawing.Color.White;
            this.gridHistory.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.gridHistory.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.gridHistory.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            this.gridHistory.ColumnHeadersHeight = 32;
            this.gridHistory.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.gridHistory.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
                this.colWhen, this.colReport, this.colPeriod, this.colRows, this.colBy, this.colFile });
            this.gridHistory.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gridHistory.EnableHeadersVisualStyles = false;
            this.gridHistory.MultiSelect = false;
            this.gridHistory.ReadOnly = true;
            this.gridHistory.RowHeadersVisible = false;
            this.gridHistory.RowTemplate.Height = 30;
            this.gridHistory.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;

            // colWhen
            this.colWhen.FillWeight = 20F;
            this.colWhen.HeaderText = "WHEN";
            this.colWhen.Name = "colWhen";
            this.colWhen.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;

            // colReport
            this.colReport.FillWeight = 22F;
            this.colReport.HeaderText = "REPORT";
            this.colReport.Name = "colReport";
            this.colReport.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;

            // colPeriod
            this.colPeriod.FillWeight = 24F;
            this.colPeriod.HeaderText = "PERIOD";
            this.colPeriod.Name = "colPeriod";
            this.colPeriod.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;

            // colRows
            this.colRows.FillWeight = 8F;
            this.colRows.HeaderText = "ROWS";
            this.colRows.Name = "colRows";
            this.colRows.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;

            // colBy
            this.colBy.FillWeight = 14F;
            this.colBy.HeaderText = "BY";
            this.colBy.Name = "colBy";
            this.colBy.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;

            // colFile
            this.colFile.FillWeight = 18F;
            this.colFile.HeaderText = "FILE";
            this.colFile.Name = "colFile";
            this.colFile.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;

            // ReportsForm. The grid goes in first (it fills what is left), then the history along the bottom, then the two blocks above it.
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.FromArgb(244, 245, 248);
            this.ClientSize = new System.Drawing.Size(1164, 722);
            this.Controls.Add(this.grid);
            this.Controls.Add(this.historyPanel);
            this.Controls.Add(this.titleBlock);
            this.Controls.Add(this.controlsRow);
            this.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.MinimumSize = new System.Drawing.Size(900, 600);
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Reports";

            this.controlsRow.ResumeLayout(false);
            this.controlsRow.PerformLayout();
            this.titleBlock.ResumeLayout(false);
            this.titleBlock.PerformLayout();
            this.historyHeader.ResumeLayout(false);
            this.historyHeader.PerformLayout();
            this.historyPanel.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.grid)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridHistory)).EndInit();
            this.ResumeLayout(false);
        }
    }
}