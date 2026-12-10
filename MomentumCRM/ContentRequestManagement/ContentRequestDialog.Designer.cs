namespace MomentumCRM.Forms
{
    partial class ContentRequestDialog
    {
        private System.Windows.Forms.ComboBox cboCustomer;
        private System.Windows.Forms.TextBox txtBrief;
        private System.Windows.Forms.DateTimePicker dtpDue;
        private System.Windows.Forms.FlowLayoutPanel pnlPlatforms;
        private System.Windows.Forms.CheckBox chkTikTok;
        private System.Windows.Forms.CheckBox chkInstagram;
        private System.Windows.Forms.CheckBox chkFacebook;
        private System.Windows.Forms.CheckBox chkYouTube;
        private System.Windows.Forms.CheckBox chkOther;

        private void InitializeComponent()
        {
            this.cboCustomer = new System.Windows.Forms.ComboBox();
            this.txtBrief = new System.Windows.Forms.TextBox();
            this.dtpDue = new System.Windows.Forms.DateTimePicker();
            this.pnlPlatforms = new System.Windows.Forms.FlowLayoutPanel();
            this.chkTikTok = new System.Windows.Forms.CheckBox();
            this.chkInstagram = new System.Windows.Forms.CheckBox();
            this.chkFacebook = new System.Windows.Forms.CheckBox();
            this.chkYouTube = new System.Windows.Forms.CheckBox();
            this.chkOther = new System.Windows.Forms.CheckBox();
            this.SuspendLayout();

            // cboCustomer
            this.cboCustomer.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboCustomer.Width = 384;
            this.cboCustomer.DisplayMember = "Name";
            this.cboCustomer.ValueMember = "CustomerId";
            this.AddField("Customer (Active customers only)", this.cboCustomer);

            // txtBrief
            this.txtBrief.MaxLength = 1000;
            this.txtBrief.Multiline = true;
            this.txtBrief.Width = 384;
            this.txtBrief.Height = 110;
            this.AddField("Brief", this.txtBrief);

            // chkTikTok
            this.chkTikTok.AutoSize = true;
            this.chkTikTok.Text = "TikTok";
            this.chkTikTok.Tag = "TikTok";
            this.chkTikTok.Margin = new System.Windows.Forms.Padding(0, 0, 14, 4);

            // chkInstagram
            this.chkInstagram.AutoSize = true;
            this.chkInstagram.Text = "Instagram";
            this.chkInstagram.Tag = "Instagram";
            this.chkInstagram.Margin = new System.Windows.Forms.Padding(0, 0, 14, 4);

            // chkFacebook
            this.chkFacebook.AutoSize = true;
            this.chkFacebook.Text = "Facebook";
            this.chkFacebook.Tag = "Facebook";
            this.chkFacebook.Margin = new System.Windows.Forms.Padding(0, 0, 14, 4);

            // chkYouTube
            this.chkYouTube.AutoSize = true;
            this.chkYouTube.Text = "YouTube";
            this.chkYouTube.Tag = "YouTube";
            this.chkYouTube.Margin = new System.Windows.Forms.Padding(0, 0, 14, 4);

            // chkOther
            this.chkOther.AutoSize = true;
            this.chkOther.Text = "Other";
            this.chkOther.Tag = "Other";
            this.chkOther.Margin = new System.Windows.Forms.Padding(0, 0, 14, 4);

            // pnlPlatforms
            this.pnlPlatforms.Width = 384;
            this.pnlPlatforms.Height = 56;
            this.pnlPlatforms.WrapContents = true;
            this.pnlPlatforms.Controls.Add(this.chkTikTok);
            this.pnlPlatforms.Controls.Add(this.chkInstagram);
            this.pnlPlatforms.Controls.Add(this.chkFacebook);
            this.pnlPlatforms.Controls.Add(this.chkYouTube);
            this.pnlPlatforms.Controls.Add(this.chkOther);
            this.AddField("Suggested platforms (optional, the production team can change them)", this.pnlPlatforms);

            // dtpDue
            this.dtpDue.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpDue.Width = 160;
            this.dtpDue.ShowCheckBox = true;
            this.dtpDue.Checked = false;
            this.dtpDue.MinDate = new System.DateTime(2020, 1, 1); // Using a fixed date so Designer doesn't crash
            this.AddField("Due date (leave unticked if there is none)", this.dtpDue);

            // ContentRequestDialog
            this.Text = "Request";
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}