namespace MomentumCRM.UserControls
{
    partial class SettingsScreen
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.Panel headerPanel;
        private System.Windows.Forms.Label lblEyebrow;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblSubtitle;
        private System.Windows.Forms.Button btnTestAll;
        private System.Windows.Forms.CheckBox chkPreview;
        private System.Windows.Forms.Button btnPreview;

        private System.Windows.Forms.Panel cardPanel;
        private System.Windows.Forms.Label lblCardTitle;
        private System.Windows.Forms.Label lblCardCount;
        private System.Windows.Forms.Panel filterRow;
        private System.Windows.Forms.TextBox txtSearch;
        private System.Windows.Forms.DataGridView grid;
        private System.Windows.Forms.Label lblFooter;

        private System.Windows.Forms.DataGridViewTextBoxColumn colAgency;
        private System.Windows.Forms.DataGridViewTextBoxColumn colServer;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDatabase;
        private System.Windows.Forms.DataGridViewTextBoxColumn colSource;
        private System.Windows.Forms.DataGridViewTextBoxColumn colResult;
        private System.Windows.Forms.DataGridViewTextBoxColumn colActions;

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
            this.btnTestAll = new System.Windows.Forms.Button();
            this.chkPreview = new System.Windows.Forms.CheckBox();
            this.btnPreview = new System.Windows.Forms.Button();
            this.cardPanel = new System.Windows.Forms.Panel();
            this.grid = new System.Windows.Forms.DataGridView();
            this.colAgency = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colServer = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDatabase = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colSource = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colResult = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colActions = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.lblFooter = new System.Windows.Forms.Label();
            this.filterRow = new System.Windows.Forms.Panel();
            this.txtSearch = new System.Windows.Forms.TextBox();
            this.lblCardTitle = new System.Windows.Forms.Label();
            this.lblCardCount = new System.Windows.Forms.Label();
            this.headerPanel.SuspendLayout();
            this.cardPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.grid)).BeginInit();
            this.filterRow.SuspendLayout();
            this.SuspendLayout();

            // headerPanel
            this.headerPanel.BackColor = System.Drawing.Color.FromArgb(244, 245, 248);
            this.headerPanel.Controls.Add(this.lblEyebrow);
            this.headerPanel.Controls.Add(this.lblTitle);
            this.headerPanel.Controls.Add(this.lblSubtitle);
            this.headerPanel.Controls.Add(this.btnTestAll);
            this.headerPanel.Controls.Add(this.chkPreview);
            this.headerPanel.Controls.Add(this.btnPreview);
            this.headerPanel.Dock = System.Windows.Forms.DockStyle.Top;
            this.headerPanel.Size = new System.Drawing.Size(1000, 110);

            // lblEyebrow
            this.lblEyebrow.AutoSize = true;
            this.lblEyebrow.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblEyebrow.ForeColor = System.Drawing.Color.FromArgb(48, 92, 222);
            this.lblEyebrow.Location = new System.Drawing.Point(24, 20);
            this.lblEyebrow.Text = "PLATFORM";

            // lblTitle
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 21F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(10, 18, 44);
            this.lblTitle.Location = new System.Drawing.Point(20, 38);
            this.lblTitle.Text = "Settings";
            this.lblTitle.UseMnemonic = false;

            // lblSubtitle
            this.lblSubtitle.AutoSize = true;
            this.lblSubtitle.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.lblSubtitle.ForeColor = System.Drawing.Color.FromArgb(104, 117, 156);
            this.lblSubtitle.Location = new System.Drawing.Point(24, 82);
            this.lblSubtitle.Text = "See how each agency's database is reached, then test it or change the connection.";

            // btnTestAll
            this.btnTestAll.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnTestAll.BackColor = System.Drawing.Color.FromArgb(48, 92, 222);
            this.btnTestAll.FlatAppearance.BorderSize = 0;
            this.btnTestAll.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnTestAll.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            this.btnTestAll.ForeColor = System.Drawing.Color.White;
            this.btnTestAll.Location = new System.Drawing.Point(758, 24);
            this.btnTestAll.Size = new System.Drawing.Size(210, 44);
            this.btnTestAll.Text = "Test all connections";

            // chkPreview: turns on the agency preview (a mock of what an agency Admin sees, with sample data)
            this.chkPreview.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.chkPreview.AutoSize = false;
            this.chkPreview.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.chkPreview.Location = new System.Drawing.Point(400, 34);
            this.chkPreview.Size = new System.Drawing.Size(210, 28);
            this.chkPreview.Text = "Agency preview mode";
            this.chkPreview.UseVisualStyleBackColor = true;

            // btnPreview: opens the preview (only shown while the preview mode is on)
            this.btnPreview.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnPreview.BackColor = System.Drawing.Color.White;
            this.btnPreview.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(48, 92, 222);
            this.btnPreview.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPreview.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            this.btnPreview.ForeColor = System.Drawing.Color.FromArgb(48, 92, 222);
            this.btnPreview.Location = new System.Drawing.Point(620, 24);
            this.btnPreview.Size = new System.Drawing.Size(128, 44);
            this.btnPreview.Text = "Open preview";
            this.btnPreview.UseVisualStyleBackColor = false;
            this.btnPreview.Visible = false;

            // cardPanel
            this.cardPanel.BackColor = System.Drawing.Color.FromArgb(14, 28, 67);
            this.cardPanel.Controls.Add(this.grid);
            this.cardPanel.Controls.Add(this.lblFooter);
            this.cardPanel.Controls.Add(this.filterRow);
            this.cardPanel.Controls.Add(this.lblCardTitle);
            this.cardPanel.Controls.Add(this.lblCardCount);
            this.cardPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cardPanel.Padding = new System.Windows.Forms.Padding(0, 90, 0, 0);

            // lblCardTitle
            this.lblCardTitle.AutoSize = true;
            this.lblCardTitle.BackColor = System.Drawing.Color.Transparent;
            this.lblCardTitle.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblCardTitle.ForeColor = System.Drawing.Color.White;
            this.lblCardTitle.Location = new System.Drawing.Point(24, 16);
            this.lblCardTitle.Text = "Database connections";

            // lblCardCount
            this.lblCardCount.AutoSize = true;
            this.lblCardCount.BackColor = System.Drawing.Color.Transparent;
            this.lblCardCount.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblCardCount.ForeColor = System.Drawing.Color.FromArgb(193, 206, 245);
            this.lblCardCount.Location = new System.Drawing.Point(24, 42);
            this.lblCardCount.Text = "0 of 0 agencies";

            // filterRow
            this.filterRow.BackColor = System.Drawing.Color.White;
            this.filterRow.Controls.Add(this.txtSearch);
            this.filterRow.Dock = System.Windows.Forms.DockStyle.Top;
            this.filterRow.Location = new System.Drawing.Point(0, 90);
            this.filterRow.Size = new System.Drawing.Size(1000, 60);

            // txtSearch
            this.txtSearch.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtSearch.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.txtSearch.Location = new System.Drawing.Point(24, 17);
            this.txtSearch.Size = new System.Drawing.Size(360, 26);

            // lblFooter
            this.lblFooter.BackColor = System.Drawing.Color.White;
            this.lblFooter.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.lblFooter.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblFooter.ForeColor = System.Drawing.Color.FromArgb(104, 117, 156);
            this.lblFooter.Padding = new System.Windows.Forms.Padding(20, 0, 0, 0);
            this.lblFooter.Size = new System.Drawing.Size(1000, 44);
            this.lblFooter.Text = "Showing 0 of 0 agencies";
            this.lblFooter.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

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
            this.grid.ColumnHeadersDefaultCellStyle.SelectionBackColor = System.Drawing.Color.FromArgb(14, 28, 67);
            this.grid.ColumnHeadersDefaultCellStyle.SelectionForeColor = System.Drawing.Color.FromArgb(193, 206, 245);
            this.grid.ColumnHeadersDefaultCellStyle.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.grid.ColumnHeadersDefaultCellStyle.Padding = new System.Windows.Forms.Padding(12, 0, 0, 0);
            this.grid.ColumnHeadersHeight = 42;
            this.grid.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.grid.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
                this.colAgency, this.colServer, this.colDatabase, this.colSource, this.colResult, this.colActions});
            this.grid.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grid.EnableHeadersVisualStyles = false;
            this.grid.Location = new System.Drawing.Point(0, 150);
            this.grid.MultiSelect = false;
            this.grid.ReadOnly = true;
            this.grid.RowHeadersVisible = false;
            this.grid.RowTemplate.Height = 62;
            this.grid.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.grid.Size = new System.Drawing.Size(1000, 296);

            // colAgency
            this.colAgency.FillWeight = 22F;
            this.colAgency.HeaderText = "Agency";
            this.colAgency.Name = "agency";
            this.colAgency.ReadOnly = true;
            this.colAgency.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;

            // colServer
            this.colServer.FillWeight = 20F;
            this.colServer.HeaderText = "Server";
            this.colServer.Name = "server";
            this.colServer.ReadOnly = true;
            this.colServer.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;

            // colDatabase
            this.colDatabase.FillWeight = 14F;
            this.colDatabase.HeaderText = "Database";
            this.colDatabase.Name = "database";
            this.colDatabase.ReadOnly = true;
            this.colDatabase.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;

            // colSource
            this.colSource.FillWeight = 15F;
            this.colSource.HeaderText = "Connection from";
            this.colSource.Name = "source";
            this.colSource.ReadOnly = true;
            this.colSource.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;

            // colResult
            this.colResult.FillWeight = 24F;
            this.colResult.HeaderText = "Last test";
            this.colResult.Name = "result";
            this.colResult.ReadOnly = true;
            this.colResult.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;

            // colActions
            this.colActions.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
            this.colActions.HeaderText = "Actions";
            this.colActions.Name = "actions";
            this.colActions.ReadOnly = true;
            this.colActions.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.colActions.Width = 190;

            // SettingsScreen
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(244, 245, 248);
            this.Controls.Add(this.cardPanel);
            this.Controls.Add(this.headerPanel);
            this.Size = new System.Drawing.Size(1000, 600);

            this.headerPanel.ResumeLayout(false);
            this.headerPanel.PerformLayout();
            this.cardPanel.ResumeLayout(false);
            this.cardPanel.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.grid)).EndInit();
            this.filterRow.ResumeLayout(false);
            this.filterRow.PerformLayout();
            this.ResumeLayout(false);
        }
    }
}