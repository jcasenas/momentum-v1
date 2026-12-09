using System;
using System.Drawing;
using System.Threading.Tasks;
using System.Windows.Forms;
using MomentumCRM.Helpers;

namespace MomentumCRM.UIComponents
{
    // Removed 'abstract' so the WinForms Designer can render derived dialogs.
    public partial class FormDialog : DialogBase
    {
        protected FormDialog()
        {
            InitializeComponent();
            _cancel.Click += (s, e) => DialogResult = DialogResult.Cancel;
            _save.Click += async (s, e) => await RunAsync(SaveClickedAsync);
        }

        protected FormDialog(string title) : this()
        {
            DialogTitle = title;
        }

        public string DialogTitle
        {
            get { return _titleLabel.Text; }
            set
            {
                Text = value;
                _titleLabel.Text = value;
            }
        }

        protected string SaveText
        {
            get { return _save.Text; }
            set { _save.Text = value; }
        }

        // For read-only dialogs: hides Save, renames Cancel to Close, Enter/Esc both close.
        protected void UseCloseOnly()
        {
            _save.Visible = false;
            _cancel.Text = "Close";
            AcceptButton = _cancel;
        }

        protected void AddField(string caption, Control input)
        {
            var label = new Label
            {
                Text = caption,
                AutoSize = true,
                ForeColor = Theme.StormBlue,
                Font = F.M(9f),
                Margin = new Padding(3, 14, 3, 3)
            };

            // Enter in a multi-line box is a new line, not "Save"
            var box = input as TextBox;
            if (box != null && box.Multiline) box.AcceptsReturn = true;

            // The error and the buttons live in the footer, so fields simply go to the end of the list.
            _flow.Controls.Add(label);
            _flow.Controls.Add(input);
        }

        protected void AddNote(string text)
        {
            var note = new Label
            {
                Text = text,
                AutoSize = true,
                MaximumSize = new Size(384, 0),
                ForeColor = Theme.StormBlue,
                Font = F.R(9f),
                Margin = new Padding(3, 10, 3, 0)
            };

            _flow.Controls.Add(note);
        }

        protected void ShowError(string text)
        {
            int before = _footer.Height;
            _error.Text = text;
            _footer.PerformLayout();

            // Grow (or shrink) the dialog by the height the message needs, so the fields don't lose room
            if (IsHandleCreated && _footer.Height != before)
                SetClientHeight(ClientSize.Height + (_footer.Height - before));
        }

        // Changed from abstract to virtual with a default return
        protected virtual Task<string> SaveAsync()
        {
            return Task.FromResult<string>(null);
        }

        protected virtual Task LoadAsync()
        {
            return Task.FromResult(0);
        }

        protected override async void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            FitToContent();
            await RunAsync(LoadAsync);
        }

        // The tallest the dialog may be: the usable screen height, with a little air around it
        private int MaxClientHeight
        {
            get
            {
                Rectangle area = Screen.FromControl(this).WorkingArea;
                int chrome = Height - ClientSize.Height;
                return Math.Max(240, area.Height - chrome - 40);
            }
        }

        private void SetClientHeight(int height)
        {
            ClientSize = new Size(ClientSize.Width, Math.Min(Math.Max(height, 200), MaxClientHeight));
        }

        // Sizes the dialog to its fields. If they don't fit on the screen, the dialog stops at the screen's
        // height and the fields scroll, while the title and the Save / Cancel buttons stay in view.
        private void FitToContent()
        {
            _flow.PerformLayout();
            _footer.PerformLayout();

            Size content = _flow.GetPreferredSize(Size.Empty);
            int width = Math.Max(content.Width, 380);
            int wanted = _header.Height + content.Height + _footer.Height;
            int max = MaxClientHeight;

            if (wanted > max)
            {
                wanted = max;
                width += SystemInformation.VerticalScrollBarWidth;   // room for the scroll bar
            }

            Rectangle area = Screen.FromControl(this).WorkingArea;
            ClientSize = new Size(Math.Min(width, area.Width - 40), wanted);

            // Centre on the owner (or the screen), and keep the whole dialog on the screen
            Rectangle anchor = Owner != null ? Owner.Bounds : area;
            int x = anchor.Left + (anchor.Width - Width) / 2;
            int y = anchor.Top + (anchor.Height - Height) / 2;
            StartPosition = FormStartPosition.Manual;
            Location = new Point(
                Math.Max(area.Left, Math.Min(x, area.Right - Width)),
                Math.Max(area.Top, Math.Min(y, area.Bottom - Height)));
        }

        private async Task SaveClickedAsync()
        {
            ShowError("");
            _save.Enabled = false;
            string error;
            try { error = await SaveAsync(); }
            finally { if (IsAlive) _save.Enabled = true; }   // never leave Save stuck disabled

            if (!IsAlive) return;                             // dialog was closed while saving

            if (error != null)
            {
                ShowError(error);
                return;
            }

            DialogResult = DialogResult.OK;
        }
    }
}