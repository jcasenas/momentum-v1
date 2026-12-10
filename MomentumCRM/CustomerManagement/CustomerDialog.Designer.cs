using MomentumCRM.UIComponents;

namespace MomentumCRM.Forms
{
    partial class CustomerDialog
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.FlowLayoutPanel flow;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblName;
        private System.Windows.Forms.TextBox txtName;
        private System.Windows.Forms.Label lblEmail;
        private System.Windows.Forms.TextBox txtEmail;
        private System.Windows.Forms.Label lblContentType;
        private System.Windows.Forms.ComboBox cboContentType;
        private System.Windows.Forms.Label lblStatus;
        private System.Windows.Forms.ComboBox cboStatus;
        private System.Windows.Forms.Label lblBranch;
        private System.Windows.Forms.ComboBox cboBranch;
        private System.Windows.Forms.Label lblManager;
        private System.Windows.Forms.ComboBox cboManager;
        private System.Windows.Forms.Label lblMobile;
        private System.Windows.Forms.TextBox txtMobile;
        private System.Windows.Forms.Label lblNotes;
        private System.Windows.Forms.TextBox txtNotes;
        private System.Windows.Forms.Label lblError;
        private System.Windows.Forms.FlowLayoutPanel buttons;
        private StyledButton btnSave;
        private StyledButton btnCancel;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.flow = new System.Windows.Forms.FlowLayoutPanel();
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblName = new System.Windows.Forms.Label();
            this.txtName = new System.Windows.Forms.TextBox();
            this.lblEmail = new System.Windows.Forms.Label();
            this.txtEmail = new System.Windows.Forms.TextBox();
            this.lblContentType = new System.Windows.Forms.Label();
            this.cboContentType = new System.Windows.Forms.ComboBox();
            this.lblStatus = new System.Windows.Forms.Label();
            this.cboStatus = new System.Windows.Forms.ComboBox();
            this.lblBranch = new System.Windows.Forms.Label();
            this.cboBranch = new System.Windows.Forms.ComboBox();
            this.lblManager = new System.Windows.Forms.Label();
            this.cboManager = new System.Windows.Forms.ComboBox();
            this.lblMobile = new System.Windows.Forms.Label();
            this.txtMobile = new System.Windows.Forms.TextBox();
            this.lblNotes = new System.Windows.Forms.Label();
            this.txtNotes = new System.Windows.Forms.TextBox();
            this.lblError = new System.Windows.Forms.Label();
            this.buttons = new System.Windows.Forms.FlowLayoutPanel();
            this.btnSave = new StyledButton();
            this.btnCancel = new StyledButton();
            this.flow.SuspendLayout();
            this.buttons.SuspendLayout();
            this.SuspendLayout();

            // flow
            this.flow.AutoSize = true;
            this.flow.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
            this.flow.WrapContents = false;
            this.flow.Padding = new System.Windows.Forms.Padding(28, 24, 28, 24);
            this.flow.Dock = System.Windows.Forms.DockStyle.Fill;

            // lblTitle
            this.lblTitle.AutoSize = true;
            this.lblTitle.ForeColor = System.Drawing.ColorTranslator.FromHtml("#0A122C");
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 15f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);

            // lblName
            this.lblName.Text = "Name";
            this.lblName.AutoSize = true;
            this.lblName.ForeColor = System.Drawing.ColorTranslator.FromHtml("#68759C");
            this.lblName.Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.lblName.Margin = new System.Windows.Forms.Padding(3, 14, 3, 3);

            // txtName
            this.txtName.MaxLength = 100;
            this.txtName.Width = 384;

            // lblEmail
            this.lblEmail.Text = "Email (optional)";
            this.lblEmail.AutoSize = true;
            this.lblEmail.ForeColor = System.Drawing.ColorTranslator.FromHtml("#68759C");
            this.lblEmail.Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.lblEmail.Margin = new System.Windows.Forms.Padding(3, 14, 3, 3);

            // txtEmail
            this.txtEmail.MaxLength = 150;
            this.txtEmail.Width = 384;

            // lblContentType
            this.lblContentType.Text = "Content type";
            this.lblContentType.AutoSize = true;
            this.lblContentType.ForeColor = System.Drawing.ColorTranslator.FromHtml("#68759C");
            this.lblContentType.Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.lblContentType.Margin = new System.Windows.Forms.Padding(3, 14, 3, 3);

            // cboContentType
            this.cboContentType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboContentType.Width = 384;

            // lblStatus
            this.lblStatus.Text = "Status";
            this.lblStatus.AutoSize = true;
            this.lblStatus.ForeColor = System.Drawing.ColorTranslator.FromHtml("#68759C");
            this.lblStatus.Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.lblStatus.Margin = new System.Windows.Forms.Padding(3, 14, 3, 3);

            // cboStatus
            this.cboStatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboStatus.Width = 384;

            // lblBranch
            this.lblBranch.Text = "Branch";
            this.lblBranch.AutoSize = true;
            this.lblBranch.ForeColor = System.Drawing.ColorTranslator.FromHtml("#68759C");
            this.lblBranch.Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.lblBranch.Margin = new System.Windows.Forms.Padding(3, 14, 3, 3);

            // cboBranch
            this.cboBranch.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboBranch.Width = 384;

            // lblManager
            this.lblManager.Text = "Manager (a Prospect can have none yet)";
            this.lblManager.AutoSize = true;
            this.lblManager.ForeColor = System.Drawing.ColorTranslator.FromHtml("#68759C");
            this.lblManager.Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.lblManager.Margin = new System.Windows.Forms.Padding(3, 14, 3, 3);

            // cboManager
            this.cboManager.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboManager.Width = 384;
            this.cboManager.DisplayMember = "FullName";
            this.cboManager.ValueMember = "EmployeeId";

            // lblMobile
            this.lblMobile.Text = "Mobile number (optional)";
            this.lblMobile.AutoSize = true;
            this.lblMobile.ForeColor = System.Drawing.ColorTranslator.FromHtml("#68759C");
            this.lblMobile.Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.lblMobile.Margin = new System.Windows.Forms.Padding(3, 14, 3, 3);

            // txtMobile
            this.txtMobile.MaxLength = 20;
            this.txtMobile.Width = 384;

            // lblNotes
            this.lblNotes.Text = "Internal notes (optional, staff only)";
            this.lblNotes.AutoSize = true;
            this.lblNotes.ForeColor = System.Drawing.ColorTranslator.FromHtml("#68759C");
            this.lblNotes.Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.lblNotes.Margin = new System.Windows.Forms.Padding(3, 14, 3, 3);

            // txtNotes
            this.txtNotes.MaxLength = 1000;
            this.txtNotes.Multiline = true;
            this.txtNotes.AcceptsReturn = true;
            this.txtNotes.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtNotes.Width = 384;
            this.txtNotes.Height = 70;

            // lblError
            this.lblError.AutoSize = true;
            this.lblError.MaximumSize = new System.Drawing.Size(384, 0);
            this.lblError.ForeColor = System.Drawing.ColorTranslator.FromHtml("#B4363C");
            this.lblError.Margin = new System.Windows.Forms.Padding(3, 10, 3, 0);

            // buttons
            this.buttons.AutoSize = true;
            this.buttons.Margin = new System.Windows.Forms.Padding(0, 16, 0, 0);

            // btnSave
            this.btnSave.Text = "Save";
            this.btnSave.Width = 120;
            this.btnSave.Kind = ButtonKind.Primary;

            // btnCancel
            this.btnCancel.Text = "Cancel";
            this.btnCancel.Width = 100;
            this.btnCancel.Kind = ButtonKind.Outline;

            this.buttons.Controls.Add(this.btnSave);
            this.buttons.Controls.Add(this.btnCancel);

            this.flow.Controls.Add(this.lblTitle);
            this.flow.Controls.Add(this.lblName);
            this.flow.Controls.Add(this.txtName);
            this.flow.Controls.Add(this.lblEmail);
            this.flow.Controls.Add(this.txtEmail);
            this.flow.Controls.Add(this.lblMobile);
            this.flow.Controls.Add(this.txtMobile);
            this.flow.Controls.Add(this.lblContentType);
            this.flow.Controls.Add(this.cboContentType);
            this.flow.Controls.Add(this.lblStatus);
            this.flow.Controls.Add(this.cboStatus);
            this.flow.Controls.Add(this.lblBranch);
            this.flow.Controls.Add(this.cboBranch);
            this.flow.Controls.Add(this.lblManager);
            this.flow.Controls.Add(this.cboManager);
            this.flow.Controls.Add(this.lblNotes);
            this.flow.Controls.Add(this.txtNotes);
            this.flow.Controls.Add(this.lblError);
            this.flow.Controls.Add(this.buttons);

            // CustomerDialog
            this.BackColor = System.Drawing.Color.White;
            this.Font = new System.Drawing.Font("Segoe UI", 10.5f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.ShowInTaskbar = false;
            this.AutoSize = true;
            this.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.Controls.Add(this.flow);

            this.flow.ResumeLayout(false);
            this.flow.PerformLayout();
            this.buttons.ResumeLayout(false);
            this.ResumeLayout(false);
        }
    }
}