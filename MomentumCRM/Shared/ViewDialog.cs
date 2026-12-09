using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using MomentumCRM.UIComponents;

namespace MomentumCRM.Forms
{
    /// <summary>
    /// Read-only detail dialog. Pass a title and a list of label/value pairs.
    /// Built in code (no Designer file) so one dialog serves every screen.
    /// The title and the Close button stay in view. The details scroll when they are taller than the screen.
    /// </summary>
    public class ViewDialog : Form
    {
        private readonly Panel _header = new Panel { Dock = DockStyle.Top, Height = 66 };
        private readonly Panel _footer = new Panel { Dock = DockStyle.Bottom, Height = 74 };
        private readonly FlowLayoutPanel _flow = new FlowLayoutPanel
        {
            AutoScroll = true,
            FlowDirection = FlowDirection.TopDown,
            WrapContents = false,
            Padding = new Padding(28, 0, 28, 8),
            Dock = DockStyle.Fill
        };

        public ViewDialog(string title, IEnumerable<KeyValuePair<string, string>> fields)
        {
            Text = title;
            BackColor = Color.White;
            Font = new Font("Segoe UI", 10.5f, FontStyle.Regular, GraphicsUnit.Point);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            StartPosition = FormStartPosition.CenterParent;
            MaximizeBox = false;
            MinimizeBox = false;
            ShowInTaskbar = false;
            ClientSize = new Size(440, 300);

            _header.Controls.Add(new Label
            {
                Text = title,
                AutoSize = true,
                UseMnemonic = false,
                ForeColor = ColorTranslator.FromHtml("#0A122C"),
                Font = new Font("Segoe UI", 15f, FontStyle.Bold, GraphicsUnit.Point),
                Location = new Point(31, 24)
            });

            foreach (var field in fields)
            {
                _flow.Controls.Add(new Label
                {
                    Text = field.Key,
                    AutoSize = true,
                    UseMnemonic = false,
                    ForeColor = ColorTranslator.FromHtml("#68759C"),
                    Font = new Font("Segoe UI", 9f, FontStyle.Regular, GraphicsUnit.Point),
                    Margin = new Padding(3, 14, 3, 3)
                });

                _flow.Controls.Add(new Label
                {
                    Text = string.IsNullOrWhiteSpace(field.Value) ? "—" : field.Value,
                    AutoSize = true,
                    UseMnemonic = false,
                    MaximumSize = new Size(384, 0),
                    ForeColor = ColorTranslator.FromHtml("#0A122C"),
                    Margin = new Padding(3, 0, 3, 0)
                });
            }

            var btnClose = new StyledButton
            {
                Text = "Close",
                Width = 100,
                Kind = ButtonKind.Outline,
                Location = new Point(31, 16)
            };
            btnClose.Click += (s, e) => DialogResult = DialogResult.Cancel;
            _footer.Controls.Add(btnClose);

            CancelButton = btnClose;
            AcceptButton = btnClose;

            // Added last = docked first
            Controls.Add(_flow);
            Controls.Add(_footer);
            Controls.Add(_header);
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            FitToContent();
        }

        // As tall as the details need, but never taller than the usable screen
        private void FitToContent()
        {
            _flow.PerformLayout();
            Size content = _flow.GetPreferredSize(Size.Empty);

            Rectangle area = Screen.FromControl(this).WorkingArea;
            int chrome = Height - ClientSize.Height;
            int max = Math.Max(240, area.Height - chrome - 40);
            int width = Math.Max(content.Width, 380);
            int wanted = _header.Height + content.Height + _footer.Height;

            if (wanted > max)
            {
                wanted = max;
                width += SystemInformation.VerticalScrollBarWidth;
            }

            ClientSize = new Size(Math.Min(width, area.Width - 40), wanted);

            Rectangle anchor = Owner != null ? Owner.Bounds : area;
            int x = anchor.Left + (anchor.Width - Width) / 2;
            int y = anchor.Top + (anchor.Height - Height) / 2;
            StartPosition = FormStartPosition.Manual;
            Location = new Point(
                Math.Max(area.Left, Math.Min(x, area.Right - Width)),
                Math.Max(area.Top, Math.Min(y, area.Bottom - Height)));
        }
    }
}