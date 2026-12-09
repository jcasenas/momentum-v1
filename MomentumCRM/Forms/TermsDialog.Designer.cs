namespace MomentumCRM.Forms
{
    partial class TermsDialog
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.FlowLayoutPanel flow;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblVersionCaption;
        private System.Windows.Forms.Label lblVersion;
        private System.Windows.Forms.Label lblBodyCaption;
        private System.Windows.Forms.TextBox txtBody;
        private System.Windows.Forms.Label lblConfirmCaption;
        private System.Windows.Forms.CheckBox chkAgree;
        private System.Windows.Forms.Label lblError;
        private System.Windows.Forms.FlowLayoutPanel buttons;
        private MomentumCRM.UIComponents.StyledButton btnSave;
        private MomentumCRM.UIComponents.StyledButton btnCancel;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.flow = new System.Windows.Forms.FlowLayoutPanel();
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblVersionCaption = new System.Windows.Forms.Label();
            this.lblVersion = new System.Windows.Forms.Label();
            this.lblBodyCaption = new System.Windows.Forms.Label();
            this.txtBody = new System.Windows.Forms.TextBox();
            this.lblConfirmCaption = new System.Windows.Forms.Label();
            this.chkAgree = new System.Windows.Forms.CheckBox();
            this.lblError = new System.Windows.Forms.Label();
            this.buttons = new System.Windows.Forms.FlowLayoutPanel();
            this.btnSave = new MomentumCRM.UIComponents.StyledButton();
            this.btnCancel = new MomentumCRM.UIComponents.StyledButton();
            this.flow.SuspendLayout();
            this.buttons.SuspendLayout();
            this.SuspendLayout();
            // 
            // flow
            // 
            this.flow.AutoSize = true;
            this.flow.Controls.Add(this.lblTitle);
            this.flow.Controls.Add(this.lblVersionCaption);
            this.flow.Controls.Add(this.lblVersion);
            this.flow.Controls.Add(this.lblBodyCaption);
            this.flow.Controls.Add(this.txtBody);
            this.flow.Controls.Add(this.lblConfirmCaption);
            this.flow.Controls.Add(this.chkAgree);
            this.flow.Controls.Add(this.lblError);
            this.flow.Controls.Add(this.buttons);
            this.flow.Dock = System.Windows.Forms.DockStyle.Fill;
            this.flow.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
            this.flow.Padding = new System.Windows.Forms.Padding(28, 24, 28, 24);
            this.flow.WrapContents = false;
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 15F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(10, 18, 44);
            this.lblTitle.Margin = new System.Windows.Forms.Padding(3, 3, 3, 3);
            this.lblTitle.Text = "Terms and Conditions";
            // 
            // lblVersionCaption
            // 
            this.lblVersionCaption.AutoSize = true;
            this.lblVersionCaption.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblVersionCaption.ForeColor = System.Drawing.Color.FromArgb(104, 117, 156);
            this.lblVersionCaption.Margin = new System.Windows.Forms.Padding(3, 14, 3, 3);
            this.lblVersionCaption.Text = "Version";
            // 
            // lblVersion
            // 
            this.lblVersion.AutoSize = true;
            this.lblVersion.ForeColor = System.Drawing.Color.FromArgb(10, 18, 44);
            // 
            // lblBodyCaption
            // 
            this.lblBodyCaption.AutoSize = true;
            this.lblBodyCaption.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblBodyCaption.ForeColor = System.Drawing.Color.FromArgb(104, 117, 156);
            this.lblBodyCaption.Margin = new System.Windows.Forms.Padding(3, 14, 3, 3);
            this.lblBodyCaption.Text = "Please read the terms below";
            // 
            // txtBody
            // 
            this.txtBody.BackColor = System.Drawing.Color.White;
            this.txtBody.Multiline = true;
            this.txtBody.ReadOnly = true;
            this.txtBody.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtBody.Size = new System.Drawing.Size(520, 280);
            // 
            // lblConfirmCaption
            // 
            this.lblConfirmCaption.AutoSize = true;
            this.lblConfirmCaption.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblConfirmCaption.ForeColor = System.Drawing.Color.FromArgb(104, 117, 156);
            this.lblConfirmCaption.Margin = new System.Windows.Forms.Padding(3, 14, 3, 3);
            this.lblConfirmCaption.Text = "Confirmation";
            // 
            // chkAgree
            // 
            this.chkAgree.AutoSize = true;
            this.chkAgree.Text = "I have read and accept these terms";
            // 
            // lblError
            // 
            this.lblError.AutoSize = true;
            this.lblError.ForeColor = System.Drawing.Color.FromArgb(180, 54, 60);
            this.lblError.Margin = new System.Windows.Forms.Padding(3, 10, 3, 0);
            this.lblError.MaximumSize = new System.Drawing.Size(520, 0);
            // 
            // buttons
            // 
            this.buttons.AutoSize = true;
            this.buttons.Controls.Add(this.btnSave);
            this.buttons.Controls.Add(this.btnCancel);
            this.buttons.Margin = new System.Windows.Forms.Padding(0, 16, 0, 0);
            // 
            // btnSave
            // 
            this.btnSave.Text = "Accept";
            this.btnSave.Width = 120;
            this.btnSave.Kind = MomentumCRM.UIComponents.ButtonKind.Primary;
            // 
            // btnCancel
            // 
            this.btnCancel.Text = "Decline";
            this.btnCancel.Width = 100;
            this.btnCancel.Kind = MomentumCRM.UIComponents.ButtonKind.Outline;
            // 
            // TermsDialog
            // 
            this.AutoSize = true;
            this.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(576, 500);
            this.Controls.Add(this.flow);
            this.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.flow.ResumeLayout(false);
            this.flow.PerformLayout();
            this.buttons.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}