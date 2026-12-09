namespace MomentumCRM.UserControls
{
    partial class ProductionScreen
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.Panel headerPanel;
        private System.Windows.Forms.Label lblEyebrow;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblSubtitle;
        private System.Windows.Forms.Button btnAdd;

        private System.Windows.Forms.Panel cardPanel;
        private System.Windows.Forms.Label lblCardTitle;
        private System.Windows.Forms.Label lblCardCount;
        private System.Windows.Forms.Panel filterRow;
        private System.Windows.Forms.TextBox txtSearch;
        private System.Windows.Forms.ComboBox cboStatus;
        private System.Windows.Forms.DataGridView grid;
        private System.Windows.Forms.Label lblFooter;

        private System.Windows.Forms.DataGridViewTextBoxColumn colCustomer;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDeliverable;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTeam;
        private System.Windows.Forms.DataGridViewTextBoxColumn colStatus;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDue;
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
            this.btnAdd = new System.Windows.Forms.Button();
            this.cardPanel = new System.Windows.Forms.Panel();
            this.grid = new System.Windows.Forms.DataGridView();
            this.colCustomer = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDeliverable = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colTeam = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colStatus = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDue = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colActions = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.lblFooter = new System.Windows.Forms.Label();
            this.filterRow = new System.Windows.Forms.Panel();
            this.txtSearch = new System.Windows.Forms.TextBox();
            this.cboStatus = new System.Windows.Forms.ComboBox();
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
            this.headerPanel.Controls.Add(this.btnAdd);
            this.headerPanel.Dock = System.Windows.Forms.DockStyle.Top;
            this.headerPanel.Size = new System.Drawing.Size(1000, 110);

            // lblEyebrow
            this.lblEyebrow.AutoSize = true;
            this.lblEyebrow.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblEyebrow.ForeColor = System.Drawing.Color.FromArgb(48, 92, 222);
            this.lblEyebrow.Location = new System.Drawing.Point(24, 20);
            this.lblEyebrow.Text = "PRODUCTION WORKFLOW";

            // lblTitle
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 21F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(10, 18, 44);
            this.lblTitle.Location = new System.Drawing.Point(20, 38);
            this.lblTitle.Text = "Production";
            this.lblTitle.UseMnemonic = false;

            // lblSubtitle
            this.lblSubtitle.AutoSize = true;
            this.lblSubtitle.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.lblSubtitle.ForeColor = System.Drawing.Color.FromArgb(104, 117, 156);
            this.lblSubtitle.Location = new System.Drawing.Point(24, 82);
            this.lblSubtitle.Text = "Follow every deliverable from assignment to scheduled.";

            // btnAdd
            this.btnAdd.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnAdd.BackColor = System.Drawing.Color.FromArgb(48, 92, 222);
            this.btnAdd.FlatAppearance.BorderSize = 0;
            this.btnAdd.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAdd.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            this.btnAdd.ForeColor = System.Drawing.Color.White;
            this.btnAdd.Location = new System.Drawing.Point(778, 24);
            this.btnAdd.Size = new System.Drawing.Size(190, 44);
            this.btnAdd.Text = "+ Add deliverable";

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
            this.lblCardTitle.Text = "Deliverables";

            // lblCardCount
            this.lblCardCount.AutoSize = true;
            this.lblCardCount.BackColor = System.Drawing.Color.Transparent;
            this.lblCardCount.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblCardCount.ForeColor = System.Drawing.Color.FromArgb(193, 206, 245);
            this.lblCardCount.Location = new System.Drawing.Point(24, 42);
            this.lblCardCount.Text = "0 of 0 deliverables";

            // filterRow
            this.filterRow.BackColor = System.Drawing.Color.White;
            this.filterRow.Controls.Add(this.txtSearch);
            this.filterRow.Controls.Add(this.cboStatus);
            this.filterRow.Dock = System.Windows.Forms.DockStyle.Top;
            this.filterRow.Location = new System.Drawing.Point(0, 90);
            this.filterRow.Size = new System.Drawing.Size(1000, 60);

            // txtSearch
            this.txtSearch.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtSearch.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.txtSearch.Location = new System.Drawing.Point(24, 17);
            this.txtSearch.Size = new System.Drawing.Size(360, 26);

            // cboStatus
            this.cboStatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboStatus.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.cboStatus.Location = new System.Drawing.Point(400, 16);
            this.cboStatus.Size = new System.Drawing.Size(190, 28);

            // lblFooter
            this.lblFooter.BackColor = System.Drawing.Color.White;
            this.lblFooter.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.lblFooter.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblFooter.ForeColor = System.Drawing.Color.FromArgb(104, 117, 156);
            this.lblFooter.Padding = new System.Windows.Forms.Padding(20, 0, 0, 0);
            this.lblFooter.Size = new System.Drawing.Size(1000, 44);
            this.lblFooter.Text = "Showing 0 of 0 deliverables";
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
                this.colCustomer, this.colDeliverable, this.colTeam, this.colStatus, this.colDue, this.colActions});
            this.grid.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grid.EnableHeadersVisualStyles = false;
            this.grid.Location = new System.Drawing.Point(0, 150);
            this.grid.MultiSelect = false;
            this.grid.ReadOnly = true;
            this.grid.RowHeadersVisible = false;
            this.grid.RowTemplate.Height = 62;
            this.grid.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.grid.Size = new System.Drawing.Size(1000, 296);

            // colCustomer
            this.colCustomer.FillWeight = 21F;
            this.colCustomer.HeaderText = "Customer";
            this.colCustomer.Name = "customer";
            this.colCustomer.ReadOnly = true;
            this.colCustomer.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;

            // colDeliverable
            this.colDeliverable.FillWeight = 28F;
            this.colDeliverable.HeaderText = "Deliverable";
            this.colDeliverable.Name = "deliverable";
            this.colDeliverable.ReadOnly = true;
            this.colDeliverable.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;

            // colTeam
            this.colTeam.FillWeight = 22F;
            this.colTeam.HeaderText = "Team";
            this.colTeam.Name = "team";
            this.colTeam.ReadOnly = true;
            this.colTeam.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;

            // colStatus
            this.colStatus.FillWeight = 13F;
            this.colStatus.HeaderText = "Status";
            this.colStatus.Name = "status";
            this.colStatus.ReadOnly = true;
            this.colStatus.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;

            // colDue
            this.colDue.FillWeight = 11F;
            this.colDue.HeaderText = "Due date";
            this.colDue.Name = "due";
            this.colDue.ReadOnly = true;
            this.colDue.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;

            // colActions
            this.colActions.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
            this.colActions.HeaderText = "Actions";
            this.colActions.Name = "actions";
            this.colActions.ReadOnly = true;
            this.colActions.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.colActions.Width = 330;

            // ProductionScreen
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