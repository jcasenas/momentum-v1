using System.Drawing;
using System.Windows.Forms;

namespace MomentumCRM.UIComponents
{
    public class PageHeader : Panel
    {
        public Label _eyebrow { get; private set; } = new Label();
        public Label _title { get; private set; } = new Label();
        public Label _subtitle { get; private set; } = new Label();
        private Control _action;

        public PageHeader()
        {
            Height = 92;
            BackColor = System.Drawing.ColorTranslator.FromHtml("#F4F5F8");
            Padding = new Padding(0, 0, 0, 20);

            _eyebrow.AutoSize = true;
            _eyebrow.Dock = DockStyle.Top;
            _eyebrow.ForeColor = System.Drawing.ColorTranslator.FromHtml("#305CDE");
            _eyebrow.Font = new Font("Segoe UI", 8.5f, FontStyle.Bold);
            _eyebrow.Text = "EYEBROW";

            _title.AutoSize = true;
            _title.Dock = DockStyle.Top;
            _title.ForeColor = System.Drawing.ColorTranslator.FromHtml("#0A122C");
            _title.Font = new Font("Segoe UI", 21f, FontStyle.Bold);
            _title.Text = "Page Title";

            _subtitle.AutoSize = true;
            _subtitle.Dock = DockStyle.Top;
            _subtitle.ForeColor = System.Drawing.ColorTranslator.FromHtml("#68759C");
            _subtitle.Font = new Font("Segoe UI", 9.75f, FontStyle.Regular);
            _subtitle.Text = "Subtitle text goes here";

            // Added in reverse order for Top-Dock to work correctly
            Controls.Add(_subtitle);
            Controls.Add(_title);
            Controls.Add(_eyebrow);
        }

        // Added this back so the other screens compile!
        public PageHeader(string eyebrow, string title, string subtitle) : this()
        {
            _eyebrow.Text = (eyebrow ?? "").ToUpper();
            _title.Text = title ?? "";
            _subtitle.Text = subtitle ?? "";
        }

        public void SetAction(Control action)
        {
            _action = action;
            Controls.Add(action);
            PlaceAction();
        }

        protected override void OnResize(System.EventArgs eventargs)
        {
            base.OnResize(eventargs);
            PlaceAction();
        }

        private void PlaceAction()
        {
            if (_action != null) _action.Location = new Point(Width - _action.Width - 2, 24);
        }
    }
}