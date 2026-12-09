namespace MomentumCRM.Forms
{
    partial class ShellForm
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.Panel sidebar;
        private System.Windows.Forms.Panel topBar;
        private System.Windows.Forms.Panel content;
        private System.Windows.Forms.ComboBox cboBranch;
        private System.Windows.Forms.FlowLayoutPanel branchPanel;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.sidebar = new System.Windows.Forms.Panel();
            this.topBar = new System.Windows.Forms.Panel();
            this.content = new System.Windows.Forms.Panel();
            this.cboBranch = new System.Windows.Forms.ComboBox();
            this.branchPanel = new System.Windows.Forms.FlowLayoutPanel();
            this.SuspendLayout();
            // 
            // sidebar
            // 
            this.sidebar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(14)))), ((int)(((byte)(28)))), ((int)(((byte)(67)))));
            this.sidebar.Dock = System.Windows.Forms.DockStyle.Left;
            this.sidebar.Location = new System.Drawing.Point(0, 0);
            this.sidebar.Name = "sidebar";
            this.sidebar.Size = new System.Drawing.Size(240, 253);
            this.sidebar.TabIndex = 2;
            // 
            // topBar
            // 
            this.topBar.BackColor = System.Drawing.Color.White;
            this.topBar.Dock = System.Windows.Forms.DockStyle.Top;
            this.topBar.Location = new System.Drawing.Point(240, 0);
            this.topBar.Name = "topBar";
            this.topBar.Size = new System.Drawing.Size(42, 64);
            this.topBar.TabIndex = 1;
            // 
            // content
            // 
            this.content.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(244)))), ((int)(((byte)(245)))), ((int)(((byte)(248)))));
            this.content.Dock = System.Windows.Forms.DockStyle.Fill;
            this.content.Location = new System.Drawing.Point(240, 64);
            this.content.Name = "content";
            this.content.Padding = new System.Windows.Forms.Padding(32, 24, 32, 24);
            this.content.Size = new System.Drawing.Size(42, 189);
            this.content.TabIndex = 0;
            // 
            // cboBranch
            // 
            this.cboBranch.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboBranch.Location = new System.Drawing.Point(0, 0);
            this.cboBranch.Margin = new System.Windows.Forms.Padding(8, 8, 0, 0);
            this.cboBranch.Name = "cboBranch";
            this.cboBranch.Size = new System.Drawing.Size(190, 24);
            this.cboBranch.TabIndex = 0;
            // 
            // branchPanel
            // 
            this.branchPanel.Anchor = System.Windows.Forms.AnchorStyles.Right;
            this.branchPanel.AutoSize = true;
            this.branchPanel.Location = new System.Drawing.Point(0, 0);
            this.branchPanel.Name = "branchPanel";
            this.branchPanel.Size = new System.Drawing.Size(200, 100);
            this.branchPanel.TabIndex = 0;
            this.branchPanel.WrapContents = false;
            // 
            // ShellForm
            // 
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(244)))), ((int)(((byte)(245)))), ((int)(((byte)(248)))));
            this.ClientSize = new System.Drawing.Size(282, 253);
            this.Controls.Add(this.content);
            this.Controls.Add(this.topBar);
            this.Controls.Add(this.sidebar);
            this.Name = "ShellForm";
            this.ResumeLayout(false);

        }
    }
}