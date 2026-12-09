using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using MomentumCRM.Helpers;
using MomentumCRM.UIComponents;

namespace MomentumCRM.UserControls
{
    // The agency Admin's Settings, in tabs: branch management (only for plans with branches), the payment policy,
    // then the subscription and the terms and conditions. Each tab is an existing screen, built the first time it is opened.
    public class SettingsTabsScreen : UserControl, IRefreshable
    {
        private const string Branches = "Branches";
        private const string Policy = "Payment Policy";
        private const string Subscription = "Subscription & Terms";

        private readonly PageTabs _tabs = new PageTabs();
        private readonly Panel _body = new Panel { Dock = DockStyle.Fill, BackColor = Theme.PageBackground };
        private readonly List<string> _keys = new List<string>();
        private readonly Dictionary<string, Control> _screens = new Dictionary<string, Control>();

        public SettingsTabsScreen()
        {
            Dock = DockStyle.Fill;
            BackColor = Theme.PageBackground;

            // plans without branches have no Branches tab
            bool hasBranches = App.Session.BranchingEnabled;
            if (hasBranches) _keys.Add(Branches);
            _keys.Add(Policy);
            _keys.Add(Subscription);

            var header = new Panel { Dock = DockStyle.Top, Height = 110, BackColor = Theme.PageBackground };
            header.Controls.Add(new Label { Text = "PREFERENCES", AutoSize = true, Font = F.B(8.5f), ForeColor = Theme.Base, Location = new Point(24, 20) });
            header.Controls.Add(new Label { Text = "Settings", AutoSize = true, Font = F.B(21f), ForeColor = Theme.InkBlue, Location = new Point(20, 38), UseMnemonic = false });
            header.Controls.Add(new Label
            {
                Text = hasBranches ? "Your branches, payment policy, subscription and the terms and conditions."
                                   : "Your payment policy, subscription and the terms and conditions.",
                AutoSize = true, Font = F.R(9.75f), ForeColor = Theme.StormBlue, Location = new Point(24, 82)
            });

            Controls.Add(_body);
            Controls.Add(_tabs);
            Controls.Add(header);

            _tabs.SetTabs(_keys.ToArray(), null);
            _tabs.SelectedIndexChanged += (s, e) => Open(_tabs.SelectedIndex);
            Open(0);
        }

        private void Open(int index)
        {
            string key = _keys[index];

            if (!_screens.ContainsKey(key))
            {
                Control screen;
                if (key == Branches)
                {
                    var branches = new AgencySettingsScreen();
                    branches.EmbedInTabs();
                    screen = branches;
                }
                else if (key == Policy)
                {
                    var policy = new PaymentPolicyScreen();
                    policy.EmbedInTabs();
                    screen = policy;
                }
                else
                {
                    var subscription = new SubscriptionTermsScreen();
                    subscription.EmbedInTabs();
                    screen = subscription;
                }
                screen.Dock = DockStyle.Fill;
                _body.Controls.Add(screen);
                _screens[key] = screen;
            }

            foreach (var pair in _screens) pair.Value.Visible = pair.Key == key;
        }

        // The Branch picker in the top bar refreshes whichever tab is open (only Branches listens)
        public Task RefreshAsync()
        {
            Control open;
            if (_screens.TryGetValue(_keys[_tabs.SelectedIndex], out open))
            {
                var refreshable = open as IRefreshable;
                if (refreshable != null) return refreshable.RefreshAsync();
            }
            return Task.CompletedTask;
        }
    }
}
