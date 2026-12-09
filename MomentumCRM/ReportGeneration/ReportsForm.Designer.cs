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
            this.controlsRow.SuspendLayout();
            this.titleBlock.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.grid)).BeginInit();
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

            // ReportsForm. The grid goes in first (it fills what is left), then the two blocks above it.
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.FromArgb(244, 245, 248);
            this.ClientSize = new System.Drawing.Size(1164, 722);
            this.Controls.Add(this.grid);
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
            ((System.ComponentModel.ISupportInitialize)(this.grid)).EndInit();
            this.ResumeLayout(false);
        }
    }
}