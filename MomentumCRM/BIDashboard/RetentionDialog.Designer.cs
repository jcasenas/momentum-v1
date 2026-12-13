namespace MomentumCRM.Forms
{
    partial class RetentionDialog
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.Panel headerPanel;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblSubtitle;
        private MomentumCRM.UIComponents.StyledButton btnClose;
        private System.Windows.Forms.TableLayoutPanel bodyTable;
        private System.Windows.Forms.DataGridView grid;
        private System.Windows.Forms.Panel rightCard;
        private System.Windows.Forms.TableLayoutPanel rightTable;
        private System.Windows.Forms.Label lblCustomer;
        private System.Windows.Forms.Label lblBasisHeading;
        private System.Windows.Forms.TextBox txtBasis;
        private System.Windows.Forms.Label lblPromoHeading;
        private System.Windows.Forms.ComboBox cboPromotion;
        private System.Windows.Forms.Label lblPreview;
        private MomentumCRM.UIComponents.StyledButton btnOffer;
        private System.Windows.Forms.Label lblRemoveHeading;
        private System.Windows.Forms.TextBox txtRemoveReason;
        private MomentumCRM.UIComponents.StyledButton btnRemove;
        private System.Windows.Forms.Label lblStatus;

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
            this.bodyTable = new System.Windows.Forms.TableLayoutPanel();
            this.grid = new System.Windows.Forms.DataGridView();
            this.rightCard = new System.Windows.Forms.Panel();
            this.rightTable = new System.Windows.Forms.TableLayoutPanel();
            this.lblCustomer = new System.Windows.Forms.Label();
            this.lblBasisHeading = new System.Windows.Forms.Label();
            this.txtBasis = new System.Windows.Forms.TextBox();
            this.lblPromoHeading = new System.Windows.Forms.Label();
            this.cboPromotion = new System.Windows.Forms.ComboBox();
            this.lblPreview = new System.Windows.Forms.Label();
            this.btnOffer = new MomentumCRM.UIComponents.StyledButton();
            this.lblRemoveHeading = new System.Windows.Forms.Label();
            this.txtRemoveReason = new System.Windows.Forms.TextBox();
            this.btnRemove = new MomentumCRM.UIComponents.StyledButton();
            this.lblStatus = new System.Windows.Forms.Label();
            this.headerPanel.SuspendLayout();
            this.bodyTable.SuspendLayout();
            this.rightCard.SuspendLayout();
            this.rightTable.SuspendLayout();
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
            this.lblTitle.Text = "Open Retention";
            this.lblTitle.UseMnemonic = false;

            // lblSubtitle
            this.lblSubtitle.AutoSize = true;
            this.lblSubtitle.Location = new System.Drawing.Point(26, 56);
            this.lblSubtitle.Text = "Each offer is saved with the data that is its reason.";
            this.lblSubtitle.UseMnemonic = false;

            // btnClose
            this.btnClose.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnClose.Kind = MomentumCRM.UIComponents.ButtonKind.Outline;
            this.btnClose.Location = new System.Drawing.Point(966, 24);
            this.btnClose.Size = new System.Drawing.Size(110, 42);
            this.btnClose.Text = "Close";

            // bodyTable: the customers on the left, the offer on the right
            this.bodyTable.ColumnCount = 2;
            this.bodyTable.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.bodyTable.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 380F));
            this.bodyTable.RowCount = 1;
            this.bodyTable.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.bodyTable.Controls.Add(this.grid, 0, 0);
            this.bodyTable.Controls.Add(this.rightCard, 1, 0);
            this.bodyTable.Dock = System.Windows.Forms.DockStyle.Fill;
            this.bodyTable.Padding = new System.Windows.Forms.Padding(24, 0, 24, 24);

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
            this.grid.Margin = new System.Windows.Forms.Padding(0, 0, 16, 0);
            this.grid.MultiSelect = false;
            this.grid.ReadOnly = true;
            this.grid.RowHeadersVisible = false;
            this.grid.RowTemplate.Height = 36;
            this.grid.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;

            // rightCard
            this.rightCard.BackColor = System.Drawing.Color.White;
            this.rightCard.Controls.Add(this.rightTable);
            this.rightCard.Dock = System.Windows.Forms.DockStyle.Fill;
            this.rightCard.Margin = new System.Windows.Forms.Padding(0);
            this.rightCard.Padding = new System.Windows.Forms.Padding(20, 16, 20, 16);

            // rightTable: customer, basis, promotion, preview, button, status
            this.rightTable.ColumnCount = 1;
            this.rightTable.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.rightTable.RowCount = 11;
            this.rightTable.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.rightTable.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.rightTable.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 120F));
            this.rightTable.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.rightTable.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.rightTable.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.rightTable.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.rightTable.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.rightTable.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.rightTable.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.rightTable.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.rightTable.Controls.Add(this.lblCustomer, 0, 0);
            this.rightTable.Controls.Add(this.lblBasisHeading, 0, 1);
            this.rightTable.Controls.Add(this.txtBasis, 0, 2);
            this.rightTable.Controls.Add(this.lblPromoHeading, 0, 3);
            this.rightTable.Controls.Add(this.cboPromotion, 0, 4);
            this.rightTable.Controls.Add(this.lblPreview, 0, 5);
            this.rightTable.Controls.Add(this.btnOffer, 0, 6);
            this.rightTable.Controls.Add(this.lblRemoveHeading, 0, 7);
            this.rightTable.Controls.Add(this.txtRemoveReason, 0, 8);
            this.rightTable.Controls.Add(this.btnRemove, 0, 9);
            this.rightTable.Controls.Add(this.lblStatus, 0, 10);
            this.rightTable.Dock = System.Windows.Forms.DockStyle.Fill;

            // lblCustomer
            this.lblCustomer.AutoSize = true;
            this.lblCustomer.Margin = new System.Windows.Forms.Padding(0, 0, 0, 12);
            this.lblCustomer.Text = "Select a customer";
            this.lblCustomer.UseMnemonic = false;

            // lblBasisHeading
            this.lblBasisHeading.AutoSize = true;
            this.lblBasisHeading.Margin = new System.Windows.Forms.Padding(0, 0, 0, 4);
            this.lblBasisHeading.Text = "Why now (Business Intelligence data)";

            // txtBasis
            this.txtBasis.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtBasis.Margin = new System.Windows.Forms.Padding(0, 0, 0, 14);
            this.txtBasis.Multiline = true;
            this.txtBasis.ReadOnly = true;
            this.txtBasis.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;

            // lblPromoHeading
            this.lblPromoHeading.AutoSize = true;
            this.lblPromoHeading.Margin = new System.Windows.Forms.Padding(0, 0, 0, 4);
            this.lblPromoHeading.Text = "Promotion to offer";

            // cboPromotion
            this.cboPromotion.Dock = System.Windows.Forms.DockStyle.Top;
            this.cboPromotion.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboPromotion.Margin = new System.Windows.Forms.Padding(0, 0, 0, 8);

            // lblPreview
            this.lblPreview.AutoSize = true;
            this.lblPreview.MaximumSize = new System.Drawing.Size(330, 0);
            this.lblPreview.Margin = new System.Windows.Forms.Padding(0, 0, 0, 14);
            this.lblPreview.UseMnemonic = false;

            // btnOffer
            this.btnOffer.Enabled = false;
            this.btnOffer.Kind = MomentumCRM.UIComponents.ButtonKind.Primary;
            this.btnOffer.Margin = new System.Windows.Forms.Padding(0, 0, 0, 14);
            this.btnOffer.Size = new System.Drawing.Size(200, 42);
            this.btnOffer.Text = "Offer promotion";

            // lblRemoveHeading
            this.lblRemoveHeading.AutoSize = true;
            this.lblRemoveHeading.Margin = new System.Windows.Forms.Padding(0, 0, 0, 4);
            this.lblRemoveHeading.Text = "Reason for removing a promotion";

            // txtRemoveReason: required before a promotion offered here can be removed; saved in the history
            this.txtRemoveReason.Dock = System.Windows.Forms.DockStyle.Top;
            this.txtRemoveReason.Margin = new System.Windows.Forms.Padding(0, 0, 0, 10);
            this.txtRemoveReason.MaxLength = 300;

            // btnRemove: takes back a promotion that was offered here
            this.btnRemove.Enabled = false;
            this.btnRemove.Kind = MomentumCRM.UIComponents.ButtonKind.Outline;
            this.btnRemove.Margin = new System.Windows.Forms.Padding(0, 0, 0, 14);
            this.btnRemove.Size = new System.Drawing.Size(200, 42);
            this.btnRemove.Text = "Remove promotion";

            // lblStatus
            this.lblStatus.AutoSize = true;
            this.lblStatus.MaximumSize = new System.Drawing.Size(330, 0);
            this.lblStatus.UseMnemonic = false;

            // RetentionDialog
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.FromArgb(244, 245, 248);
            this.ClientSize = new System.Drawing.Size(1100, 740);
            this.Controls.Add(this.bodyTable);
            this.Controls.Add(this.headerPanel);
            this.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.MinimizeBox = false;
            this.MinimumSize = new System.Drawing.Size(980, 560);
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Open Retention";

            this.headerPanel.ResumeLayout(false);
            this.headerPanel.PerformLayout();
            this.bodyTable.ResumeLayout(false);
            this.rightCard.ResumeLayout(false);
            this.rightTable.ResumeLayout(false);
            this.rightTable.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.grid)).EndInit();
            this.ResumeLayout(false);
        }
    }
}