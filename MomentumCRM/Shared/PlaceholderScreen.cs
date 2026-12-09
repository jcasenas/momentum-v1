using System.Drawing;
using System.Windows.Forms;
using MomentumCRM.Helpers;
using MomentumCRM.UIComponents;

namespace MomentumCRM.UserControls
{
    // Stands in for a menu item that is not built yet (Dashboard, Customers, Payments, ...)
    public class PlaceholderScreen : UserControl
    {
        public PlaceholderScreen(string eyebrow, string title, string subtitle)
        {
            Dock = DockStyle.Fill;
            BackColor = Theme.PageBackground;

            var card = new CardPanel { Dock = DockStyle.Fill };
            card.Controls.Add(new Label
            {
                Text = "This module is not built yet.",
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleCenter,
                ForeColor = Theme.StormBlue,
                Font = F.R(10.5f),
                BackColor = Color.Transparent
            });

            Controls.Add(card);
            Controls.Add(new PageHeader(eyebrow, title, subtitle) { Dock = DockStyle.Top });
        }
    }
}