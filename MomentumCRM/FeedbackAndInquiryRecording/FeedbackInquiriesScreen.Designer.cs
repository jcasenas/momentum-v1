namespace MomentumCRM.UserControls
{
    partial class FeedbackInquiriesScreen
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null) components.Dispose();
            base.Dispose(disposing);
        }

        #region Component Designer generated code

        private void InitializeComponent()
        {
            this.headerPanel = new System.Windows.Forms.Panel();
            this.lblEyebrow = new System.Windows.Forms.Label();
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblSubtitle = new System.Windows.Forms.Label();
            this.btnAdd = new System.Windows.Forms.Button();
            this.cardPanel = new System.Windows.Forms.Panel();
            this.grid = new System.Windows.Forms.DataGridView();
            this.colCustomer = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colSubject = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colRating = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colStatus = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colLoggedBy = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDate = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colActions = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.lblFooter = new System.Windows.Forms.Label();
            this.filterRow = new System.Windows.Forms.Panel();
            this.txtSearch = new System.Windows.Forms.TextBox();
            this.cboStatus = new System.Windows.Forms.ComboBox();
            this.lblCardTitle = new System.Windows.Forms.Label();
            this.lblCardCount = new System.Windows.Forms.Label();
            this.tabsPanel = new System.Windows.Forms.Panel();
            this.btnTabInquiries = new System.Windows.Forms.Button();
            this.btnTabComplaints = new System.Windows.Forms.Button();
            this.btnTabFeedback = new System.Windows.Forms.Button();
            this.headerPanel.SuspendLayout();
            this.cardPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.grid)).BeginInit();
            this.filterRow.SuspendLayout();
            this.tabsPanel.SuspendLayout();
            this.SuspendLayout();
            //
            // headerPanel
            //
            this.headerPanel.BackColor = System.Drawing.Color.FromArgb(244, 245, 248);
            this.headerPanel.Controls.Add(this.lblEyebrow);
            this.headerPanel.Controls.Add(this.lblTitle);
            this.headerPanel.Controls.Add(this.lblSubtitle);
            this.headerPanel.Controls.Add(this.btnAdd);
            this.headerPanel.Dock = System.Windows.Forms.DockStyle.Top;
            this.headerPanel.Location = new System.Drawing.Point(0, 0);
            this.headerPanel.Name = "headerPanel";
            this.headerPanel.Size = new System.Drawing.Size(1000, 110);
            this.headerPanel.TabIndex = 1;
            //
            // lblEyebrow
            //
            this.lblEyebrow.AutoSize = true;
            this.lblEyebrow.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblEyebrow.ForeColor = System.Drawing.Color.FromArgb(48, 92, 222);
            this.lblEyebrow.Location = new System.Drawing.Point(24, 20);
            this.lblEyebrow.Name = "lblEyebrow";
            this.lblEyebrow.Text = "CUSTOMER VOICE";
            //
            // lblTitle
            //
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 21F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(10, 18, 44);
            this.lblTitle.Location = new System.Drawing.Point(20, 38);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Text = "Feedback & Inquiries";
            this.lblTitle.UseMnemonic = false;
            //
            // lblSubtitle
            //
            this.lblSubtitle.AutoSize = true;
            this.lblSubtitle.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.lblSubtitle.ForeColor = System.Drawing.Color.FromArgb(104, 117, 156);
            this.lblSubtitle.Location = new System.Drawing.Point(24, 82);
            this.lblSubtitle.Name = "lblSubtitle";
            this.lblSubtitle.Text = "Record and resolve what customers ask, praise, and complain about.";
            //
            // btnAdd
            //
            this.btnAdd.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnAdd.BackColor = System.Drawing.Color.FromArgb(48, 92, 222);
            this.btnAdd.FlatAppearance.BorderSize = 0;
            this.btnAdd.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAdd.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            this.btnAdd.ForeColor = System.Drawing.Color.White;
            this.btnAdd.Location = new System.Drawing.Point(798, 24);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Size = new System.Drawing.Size(170, 44);
            this.btnAdd.TabIndex = 3;
            this.btnAdd.Text = "+ Add inquiry";
            this.btnAdd.UseVisualStyleBackColor = false;
            //
            // cardPanel
            //
            this.cardPanel.BackColor = System.Drawing.Color.FromArgb(14, 28, 67);
            this.cardPanel.Controls.Add(this.grid);
            this.cardPanel.Controls.Add(this.lblFooter);
            this.cardPanel.Controls.Add(this.filterRow);
            this.cardPanel.Controls.Add(this.lblCardTitle);
            this.cardPanel.Controls.Add(this.lblCardCount);
            this.cardPanel.Controls.Add(this.tabsPanel);
            this.cardPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cardPanel.Location = new System.Drawing.Point(0, 110);
            this.cardPanel.Name = "cardPanel";
            this.cardPanel.Padding = new System.Windows.Forms.Padding(0, 120, 0, 0);
            this.cardPanel.Size = new System.Drawing.Size(1000, 490);
            this.cardPanel.TabIndex = 0;
            //
            // lblCardTitle
            //
            this.lblCardTitle.AutoSize = true;
            this.lblCardTitle.BackColor = System.Drawing.Color.Transparent;
            this.lblCardTitle.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblCardTitle.ForeColor = System.Drawing.Color.White;
            this.lblCardTitle.Location = new System.Drawing.Point(24, 16);
            this.lblCardTitle.Name = "lblCardTitle";
            this.lblCardTitle.Text = "Customer interactions";
            //
            // lblCardCount
            //
            this.lblCardCount.AutoSize = true;
            this.lblCardCount.BackColor = System.Drawing.Color.Transparent;
            this.lblCardCount.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblCardCount.ForeColor = System.Drawing.Color.FromArgb(193, 206, 245);
            this.lblCardCount.Location = new System.Drawing.Point(24, 42);
            this.lblCardCount.Name = "lblCardCount";
            this.lblCardCount.Text = "0 of 0 inquiries";
            //
            // tabsPanel
            //
            this.tabsPanel.BackColor = System.Drawing.Color.Transparent;
            this.tabsPanel.Controls.Add(this.btnTabInquiries);
            this.tabsPanel.Controls.Add(this.btnTabComplaints);
            this.tabsPanel.Controls.Add(this.btnTabFeedback);
            this.tabsPanel.Location = new System.Drawing.Point(16, 68);
            this.tabsPanel.Name = "tabsPanel";
            this.tabsPanel.Size = new System.Drawing.Size(560, 40);
            //
            // btnTabInquiries
            //
            this.btnTabInquiries.BackColor = System.Drawing.Color.Transparent;
            this.btnTabInquiries.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnTabInquiries.FlatAppearance.BorderSize = 0;
            this.btnTabInquiries.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(24, 44, 100);
            this.btnTabInquiries.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(24, 44, 100);
            this.btnTabInquiries.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnTabInquiries.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnTabInquiries.ForeColor = System.Drawing.Color.White;
            this.btnTabInquiries.Location = new System.Drawing.Point(0, 0);
            this.btnTabInquiries.Name = "btnTabInquiries";
            this.btnTabInquiries.Size = new System.Drawing.Size(150, 40);
            this.btnTabInquiries.Text = "Inquiries (0)";
            //
            // btnTabComplaints
            //
            this.btnTabComplaints.BackColor = System.Drawing.Color.Transparent;
            this.btnTabComplaints.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnTabComplaints.FlatAppearance.BorderSize = 0;
            this.btnTabComplaints.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(24, 44, 100);
            this.btnTabComplaints.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(24, 44, 100);
            this.btnTabComplaints.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnTabComplaints.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.btnTabComplaints.ForeColor = System.Drawing.Color.LightGray;
            this.btnTabComplaints.Location = new System.Drawing.Point(155, 0);
            this.btnTabComplaints.Name = "btnTabComplaints";
            this.btnTabComplaints.Size = new System.Drawing.Size(150, 40);
            this.btnTabComplaints.Text = "Complaints (0)";
            //
            // btnTabFeedback
            //
            this.btnTabFeedback.BackColor = System.Drawing.Color.Transparent;
            this.btnTabFeedback.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnTabFeedback.FlatAppearance.BorderSize = 0;
            this.btnTabFeedback.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(24, 44, 100);
            this.btnTabFeedback.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(24, 44, 100);
            this.btnTabFeedback.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnTabFeedback.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.btnTabFeedback.ForeColor = System.Drawing.Color.LightGray;
            this.btnTabFeedback.Location = new System.Drawing.Point(310, 0);
            this.btnTabFeedback.Name = "btnTabFeedback";
            this.btnTabFeedback.Size = new System.Drawing.Size(150, 40);
            this.btnTabFeedback.Text = "Feedback (0)";
            //
            // filterRow
            //
            this.filterRow.BackColor = System.Drawing.Color.White;
            this.filterRow.Controls.Add(this.txtSearch);
            this.filterRow.Controls.Add(this.cboStatus);
            this.filterRow.Dock = System.Windows.Forms.DockStyle.Top;
            this.filterRow.Location = new System.Drawing.Point(0, 120);
            this.filterRow.Name = "filterRow";
            this.filterRow.Size = new System.Drawing.Size(1000, 60);
            //
            // txtSearch
            //
            this.txtSearch.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtSearch.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.txtSearch.Location = new System.Drawing.Point(24, 17);
            this.txtSearch.Name = "txtSearch";
            this.txtSearch.Size = new System.Drawing.Size(360, 26);
            //
            // cboStatus
            //
            this.cboStatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboStatus.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.cboStatus.Location = new System.Drawing.Point(400, 16);
            this.cboStatus.Name = "cboStatus";
            this.cboStatus.Size = new System.Drawing.Size(190, 28);
            //
            // lblFooter
            //
            this.lblFooter.BackColor = System.Drawing.Color.White;
            this.lblFooter.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.lblFooter.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblFooter.ForeColor = System.Drawing.Color.FromArgb(104, 117, 156);
            this.lblFooter.Location = new System.Drawing.Point(0, 446);
            this.lblFooter.Name = "lblFooter";
            this.lblFooter.Padding = new System.Windows.Forms.Padding(20, 0, 0, 0);
            this.lblFooter.Size = new System.Drawing.Size(1000, 44);
            this.lblFooter.Text = "Showing 0 of 0 records";
            this.lblFooter.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // grid
            //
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
                this.colCustomer, this.colSubject, this.colRating, this.colStatus,
                this.colLoggedBy, this.colDate, this.colActions});
            this.grid.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grid.EnableHeadersVisualStyles = false;
            this.grid.Location = new System.Drawing.Point(0, 180);
            this.grid.MultiSelect = false;
            this.grid.Name = "grid";
            this.grid.ReadOnly = true;
            this.grid.RowHeadersVisible = false;
            this.grid.RowTemplate.Height = 58;
            this.grid.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.grid.Size = new System.Drawing.Size(1000, 266);
            //
            // colCustomer
            //
            this.colCustomer.FillWeight = 26F;
            this.colCustomer.HeaderText = "Customer";
            this.colCustomer.Name = "customer";
            this.colCustomer.ReadOnly = true;
            this.colCustomer.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            //
            // colSubject
            //
            this.colSubject.FillWeight = 30F;
            this.colSubject.HeaderText = "Subject";
            this.colSubject.Name = "subject";
            this.colSubject.ReadOnly = true;
            this.colSubject.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            //
            // colRating
            //
            this.colRating.FillWeight = 9F;
            this.colRating.HeaderText = "Rating";
            this.colRating.Name = "rating";
            this.colRating.ReadOnly = true;
            this.colRating.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            //
            // colStatus
            //
            this.colStatus.FillWeight = 14F;
            this.colStatus.HeaderText = "Status";
            this.colStatus.Name = "status";
            this.colStatus.ReadOnly = true;
            this.colStatus.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            //
            // colLoggedBy
            //
            this.colLoggedBy.FillWeight = 17F;
            this.colLoggedBy.HeaderText = "Logged by";
            this.colLoggedBy.Name = "loggedBy";
            this.colLoggedBy.ReadOnly = true;
            this.colLoggedBy.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            //
            // colDate
            //
            this.colDate.FillWeight = 15F;
            this.colDate.HeaderText = "Date logged";
            this.colDate.Name = "date";
            this.colDate.ReadOnly = true;
            this.colDate.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            //
            // colActions
            //
            this.colActions.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
            this.colActions.HeaderText = "Actions";
            this.colActions.Name = "actions";
            this.colActions.ReadOnly = true;
            this.colActions.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.colActions.Width = 190;
            //
            // FeedbackInquiriesScreen
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(244, 245, 248);
            this.Controls.Add(this.cardPanel);
            this.Controls.Add(this.headerPanel);
            this.Name = "FeedbackInquiriesScreen";
            this.Size = new System.Drawing.Size(1000, 600);
            this.headerPanel.ResumeLayout(false);
            this.headerPanel.PerformLayout();
            this.cardPanel.ResumeLayout(false);
            this.cardPanel.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.grid)).EndInit();
            this.filterRow.ResumeLayout(false);
            this.filterRow.PerformLayout();
            this.tabsPanel.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Panel headerPanel;
        private System.Windows.Forms.Label lblEyebrow;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblSubtitle;
        private System.Windows.Forms.Button btnAdd;

        private System.Windows.Forms.Panel cardPanel;
        private System.Windows.Forms.Label lblCardTitle;
        private System.Windows.Forms.Label lblCardCount;
        private System.Windows.Forms.Panel tabsPanel;
        private System.Windows.Forms.Button btnTabInquiries;
        private System.Windows.Forms.Button btnTabComplaints;
        private System.Windows.Forms.Button btnTabFeedback;

        private System.Windows.Forms.Panel filterRow;
        private System.Windows.Forms.TextBox txtSearch;
        private System.Windows.Forms.ComboBox cboStatus;

        private System.Windows.Forms.DataGridView grid;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCustomer;
        private System.Windows.Forms.DataGridViewTextBoxColumn colSubject;
        private System.Windows.Forms.DataGridViewTextBoxColumn colRating;
        private System.Windows.Forms.DataGridViewTextBoxColumn colStatus;
        private System.Windows.Forms.DataGridViewTextBoxColumn colLoggedBy;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDate;
        private System.Windows.Forms.DataGridViewTextBoxColumn colActions;
        private System.Windows.Forms.Label lblFooter;
    }
}