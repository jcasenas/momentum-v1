namespace MomentumCRM.UIComponents
{
    partial class FormDialog
    {
        private System.ComponentModel.IContainer components = null;

        // Layout: title on top (fixed), the fields in the middle (scrolls when the screen is too short),
        // the error and the Save / Cancel buttons at the bottom (fixed, always visible).
        private System.Windows.Forms.Panel _header;
        protected System.Windows.Forms.FlowLayoutPanel _flow;
        private System.Windows.Forms.FlowLayoutPanel _footer;
        private System.Windows.Forms.Label _titleLabel;
        private System.Windows.Forms.Label _error;
        private System.Windows.Forms.FlowLayoutPanel _buttonRow;
        private StyledButton _save;
        private StyledButton _cancel;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();

            this._header = new System.Windows.Forms.Panel();
            this._flow = new System.Windows.Forms.FlowLayoutPanel();
            this._footer = new System.Windows.Forms.FlowLayoutPanel();
            this._titleLabel = new System.Windows.Forms.Label();
            this._error = new System.Windows.Forms.Label();
            this._buttonRow = new System.Windows.Forms.FlowLayoutPanel();
            this._save = new StyledButton();
            this._cancel = new StyledButton();

            // _header
            this._header.Dock = System.Windows.Forms.DockStyle.Top;
            this._header.Height = 66;
            this._header.Controls.Add(this._titleLabel);

            // _titleLabel
            this._titleLabel.AutoSize = true;
            this._titleLabel.ForeColor = System.Drawing.ColorTranslator.FromHtml("#0A122C");
            this._titleLabel.Font = new System.Drawing.Font("Segoe UI", 15f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this._titleLabel.Location = new System.Drawing.Point(31, 24);

            // _flow: the fields. Scrolls instead of growing past the screen.
            this._flow.AutoScroll = true;
            this._flow.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
            this._flow.WrapContents = false;
            this._flow.Padding = new System.Windows.Forms.Padding(28, 0, 28, 8);
            this._flow.Dock = System.Windows.Forms.DockStyle.Fill;

            // _footer: the error message above the buttons
            this._footer.AutoSize = true;
            this._footer.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this._footer.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
            this._footer.WrapContents = false;
            this._footer.Padding = new System.Windows.Forms.Padding(28, 4, 28, 22);
            this._footer.Dock = System.Windows.Forms.DockStyle.Bottom;

            // _error
            this._error.AutoSize = true;
            this._error.MaximumSize = new System.Drawing.Size(384, 0);
            this._error.ForeColor = System.Drawing.ColorTranslator.FromHtml("#B4363C");
            this._error.Margin = new System.Windows.Forms.Padding(3, 6, 3, 0);

            // _buttonRow
            this._buttonRow.AutoSize = true;
            this._buttonRow.Margin = new System.Windows.Forms.Padding(0, 12, 0, 0);

            // _save
            this._save.Text = "Save";
            this._save.Width = 120;
            this._save.Kind = ButtonKind.Primary;

            // _cancel
            this._cancel.Text = "Cancel";
            this._cancel.Width = 100;
            this._cancel.Kind = ButtonKind.Outline;

            this._buttonRow.Controls.Add(this._save);
            this._buttonRow.Controls.Add(this._cancel);

            this._footer.Controls.Add(this._error);
            this._footer.Controls.Add(this._buttonRow);

            // Form chrome. The size is worked out in FormDialog.OnLoad (fits the content, never taller than the screen).
            this.BackColor = System.Drawing.Color.White;
            this.Font = new System.Drawing.Font("Segoe UI", 10.5f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.ShowInTaskbar = false;
            this.ClientSize = new System.Drawing.Size(440, 300);

            // Added last = docked first: header on top, footer at the bottom, the fields fill what is left
            this.Controls.Add(this._flow);
            this.Controls.Add(this._footer);
            this.Controls.Add(this._header);
            this.AcceptButton = this._save;
            this.CancelButton = this._cancel;
        }

    }
}