using MomentumCRM.domain.entities;
using MomentumCRM.Helpers;
using MomentumCRM.Models;
using MomentumCRM.Services;
using MomentumCRM.UIComponents;
using MomentumCRM.UserControls;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MomentumCRM.Forms
{
    public partial class ShellForm : Form
    {
        private class MenuEntry
        {
            public string Title;
            public Func<Control> Create;
        }

        private readonly List<MenuEntry> _menu = new List<MenuEntry>();
        private readonly List<NavButton> _navButtons = new List<NavButton>();
        private readonly BranchClient _branches = new BranchClient(App.Api);
        private bool _loadingBranches;
        private readonly SyncClient _sync = new SyncClient(App.Api);
        private readonly FlowLayoutPanel _syncPanel = new FlowLayoutPanel { AutoSize = true, WrapContents = false, Anchor = AnchorStyles.Right, Margin = new Padding(0), Visible = false };
        private readonly Label _syncLabel = new Label { AutoSize = true, Font = F.R(9f), ForeColor = Theme.StormBlue, Margin = new Padding(0, 14, 10, 0) };
        private readonly Button _syncButton = new Button { Text = "Sync now", Size = new Size(96, 32), FlatStyle = FlatStyle.Flat, BackColor = Color.White, ForeColor = Theme.Base, Font = F.B(9f), Margin = new Padding(0, 4, 24, 0), Cursor = Cursors.Hand };
        private readonly System.Windows.Forms.Timer _syncTimer = new System.Windows.Forms.Timer { Interval = 20000 };
        private bool _syncing;
        private Control _current;
        private Panel _userCard;
        private readonly MenuEntry _profileEntry = new MenuEntry { Title = "Profile" };
        private readonly MenuEntry _notificationsEntry = new MenuEntry { Title = "Notifications", Create = () => new NotificationsScreen() };
        private readonly NotificationClient _notifications = new NotificationClient(App.Api);
        private readonly NotificationBell _bell = new NotificationBell { Visible = false };

        public bool LogoutRequested { get; private set; }

        public ShellForm()
        {
            InitializeComponent();

            UserSession session = App.Session;

            Text = "Momentum - " + session.CompanyName;
            MinimumSize = new Size(1100, 700);
            WindowState = FormWindowState.Maximized;
            BackColor = Theme.PageBackground;
            Font = F.R(10.5f);

            BuildMenu(session.Role);
            BuildSidebar(session);
            BuildTopBar();

            Load += async (s, e) => await InitAsync();

            ContentRequestsScreen.PendingCountChanged += OnPendingCountChanged;
            FormClosed += (s, e) => ContentRequestsScreen.PendingCountChanged -= OnPendingCountChanged;

            // The bell: overdue-payment notices for the Admin
            NotificationsScreen.UnreadCountChanged += OnUnreadChanged;
            FormClosed += (s, e) => NotificationsScreen.UnreadCountChanged -= OnUnreadChanged;
        }

        private void OnUnreadChanged(int count)
        {
            if (!IsDisposed) _bell.Count = count;
        }

        private async Task RefreshBellAsync()
        {
            if (IsDisposed || App.Session == null || (App.Session.Role != "Admin" && App.Session.Role != "Manager")) return;

            var result = await _notifications.UnreadCountAsync();
            if (!IsDisposed && result.Success) _bell.Count = result.Data;
        }

        private void OnPendingCountChanged(int count)
        {
            foreach (NavButton button in _navButtons)
                if (button.Text == "Content Requests") button.Badge = count;
        }

        private void BuildMenu(string role)
        {
            string[] adminOnly = { "Admin" };
            string[] adminManager = { "Admin", "Manager" };
            string[] everyone = { "Admin", "Manager", "Staff" };
            string[] superAdmin = { "SuperAdmin" };

            // The Super Admin has no agency database, so it only sees the platform screens
            AddMenu(role, "Overview", superAdmin, () => new PlatformOverviewScreen());
            AddMenu(role, "User Management", superAdmin, () => new AgenciesScreen());
            AddMenu(role, "Subscriptions", superAdmin, () => new SubscriptionsScreen());
            AddMenu(role, "Plans", superAdmin, () => new SubscriptionPlansScreen());
            AddMenu(role, "Terms & Conditions", superAdmin, () => new PlatformTermsScreen());
            AddMenu(role, "Settings", superAdmin, () => new SettingsScreen());

            AddMenu(role, "Dashboard", adminManager, () => new DashboardScreen());
            AddMenu(role, "Customer Management", adminManager, () => new CustomersScreen());
            AddMenu(role, "Retainers & Contracts", adminManager, () => new RetainersContractsScreen());
            AddMenu(role, "Payment Recording", adminManager, () => new PaymentsScreen());
            AddMenu(role, "Promotion Management", adminOnly, () => new PromotionsScreen());
            AddMenu(role, "Content Requests", adminManager, () => new ContentRequestsScreen());
            AddMenu(role, "Content Deliverables", adminManager, () => new ProductionScreen());
            AddMenu(role, "My Deliverables", new[] { "Staff" }, () => new ProductionScreen());
            AddMenu(role, "Feedback & Inquiries", everyone, () => new FeedbackInquiriesScreen());
            AddMenu(role, "User Management", adminOnly, () => new UsersScreen());
            AddMenu(role, "Settings", adminOnly, () => new SettingsTabsScreen());   // branches, subscription and terms in tabs
        }

        private void AddMenu(string role, string title, string[] roles, Func<Control> create)
        {
            if (Array.IndexOf(roles, role) >= 0)
                _menu.Add(new MenuEntry { Title = title, Create = create });
        }

        private void BuildSidebar(UserSession session)
        {
            // Logo and Brand
            sidebar.Controls.Add(new LogoMark { Location = new Point(20, 20) });
            sidebar.Controls.Add(new Label
            {
                Text = "Momentum",
                AutoSize = true,
                BackColor = Color.Transparent,
                ForeColor = Color.White,
                Font = F.B(13f),
                Location = new Point(64, 26)
            });

            sidebar.Controls.Add(new Label
            {
                Text = TextUtil.Humanize(session.Role).ToUpper(),
                AutoSize = true,
                BackColor = Color.Transparent,
                ForeColor = Theme.StormBlue,
                Font = F.M(8f),
                Location = new Point(24, 92)
            });

            // Nav Buttons
            int y = 118;
            foreach (MenuEntry entry in _menu)
            {
                var button = new NavButton { Text = entry.Title, Location = new Point(12, y), Tag = entry };
                button.Click += (s, e) => Select((MenuEntry)((Control)s).Tag);
                sidebar.Controls.Add(button);
                _navButtons.Add(button);
                y += 44;
            }

            // Profile card (opens My profile) with a separate Log out button under it
            _profileEntry.Create = () => new ProfileScreen();
            _userCard = new Panel { Dock = DockStyle.Bottom, Height = 76, BackColor = Theme.Navy, Cursor = Cursors.Hand };
            _userCard.Paint += (s, e) =>
            {
                Painter.Prepare(e.Graphics);
                using (var pen = new Pen(Theme.NavyBorder)) e.Graphics.DrawLine(pen, 16, 0, _userCard.Width - 16, 0);
                Painter.DrawAvatar(e.Graphics, new Rectangle(20, 20, 36, 36), session.FullName);
                Painter.DrawText(e.Graphics, session.FullName, F.M(10f), Color.White,
                                 new Rectangle(66, 19, 160, 20), StringAlignment.Near, StringAlignment.Center);
                Painter.DrawText(e.Graphics, TextUtil.Humanize(session.Role), F.R(8f), Theme.StormBlue,
                                 new Rectangle(66, 39, 160, 18), StringAlignment.Near, StringAlignment.Center);
            };
            _userCard.Click += (s, e) => Select(_profileEntry);
            sidebar.Controls.Add(_userCard);

            var logout = new Button
            {
                Text = "Log out",
                Dock = DockStyle.Bottom,
                Height = 44,
                FlatStyle = FlatStyle.Flat,
                BackColor = Theme.Navy,
                ForeColor = Theme.LightPeriwinkle,
                Font = F.M(10f),
                TextAlign = ContentAlignment.MiddleLeft,
                Padding = new Padding(24, 0, 0, 0),
                Cursor = Cursors.Hand
            };
            logout.FlatAppearance.BorderSize = 0;
            logout.FlatAppearance.MouseOverBackColor = Theme.NavyCard;
            logout.Click += (s, e) => Logout();
            sidebar.Controls.Add(logout);   // added last, so it sits at the very bottom
        }

        private void BuildTopBar()
        {
            // Which agency this is, where the search box used to be
            var tenantTitle = new Panel { Size = new Size(520, 40), Margin = new Padding(0), BackColor = Color.White };
            tenantTitle.Paint += (s, e) =>
            {
                UserSession session = App.Session;
                Painter.Prepare(e.Graphics);

                Painter.DrawText(e.Graphics, session.CompanyName ?? "", F.B(12f), Theme.InkBlue, new Rectangle(0, 0, 520, 40), StringAlignment.Near, StringAlignment.Center);
            };

            branchPanel.Controls.Add(new Label
            {
                Text = "Branch",
                AutoSize = true,
                ForeColor = Theme.StormBlue,
                Font = F.R(9f),
                Margin = new Padding(0, 14, 0, 0)
            });
            branchPanel.Controls.Add(cboBranch);
            cboBranch.SelectedIndexChanged += async (s, e) => await OnBranchChangedAsync();

            var layout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 4,
                RowCount = 1,
                Padding = new Padding(32, 12, 32, 0),
                BackColor = Color.White
            };
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 520));
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            layout.Controls.Add(tenantTitle, 0, 0);

            // Local-first: shows when the cloud copy was last updated and how many changes are waiting
            _syncButton.FlatAppearance.BorderColor = Theme.Base;
            _syncButton.Visible = App.Session.IsSuperAdmin || App.Session.Role == "Admin";
            _syncButton.Click += async (s, e) => await RunSyncAsync();
            _syncPanel.Controls.Add(_syncLabel);
            _syncPanel.Controls.Add(_syncButton);
            layout.Controls.Add(_syncPanel, 1, 0);
            _syncTimer.Tick += async (s, e) => { await RefreshSyncAsync(); await RefreshBellAsync(); };
            FormClosed += (s, e) => _syncTimer.Dispose();

            // The bell: the Admin sees overdue payments and void requests; a Manager sees the answers to their void requests
            _bell.Visible = App.Session.Role == "Admin" || App.Session.Role == "Manager";
            _bell.Anchor = AnchorStyles.Right;
            _bell.Click += (s, e) => Select(_notificationsEntry);
            layout.Controls.Add(_bell, 2, 0);
            layout.Controls.Add(branchPanel, 3, 0);
            topBar.Controls.Add(layout);

            topBar.Paint += (s, e) =>
            {
                using (var pen = new Pen(Theme.Border))
                    e.Graphics.DrawLine(pen, 0, topBar.Height - 1, topBar.Width, topBar.Height - 1);
            };
        }

        private async Task InitAsync()
        {
            UserSession session = App.Session;

            if (session.BranchingEnabled)
            {
                var result = await _branches.ListAsync();
                if (IsDisposed) return;

                _loadingBranches = true;
                if (session.Role == "Admin") cboBranch.Items.Add(new Branch { BranchId = 0, Name = "All branches" });
                if (result.Data != null)
                    foreach (Branch branch in result.Data) cboBranch.Items.Add(branch);
                if (cboBranch.Items.Count > 0) cboBranch.SelectedIndex = 0;
                cboBranch.Enabled = session.Role == "Admin";
                _loadingBranches = false;

                var first = cboBranch.SelectedItem as Branch;
                App.BranchId = (first == null || first.BranchId == 0) ? (int?)null : first.BranchId;
            }
            else
            {
                branchPanel.Visible = false;
            }

            if (session.Role == "Admin" || session.Role == "Manager")
            {
                var pending = await new ContentRequestClient(App.Api).PendingCountAsync(App.BranchId);
                if (IsDisposed) return;
                if (pending.Success) OnPendingCountChanged(pending.Data);
            }

            MenuEntry start = _menu.FirstOrDefault(m => m.Title == (session.Role == "Staff" ? "My Tasks" : session.Role == "SuperAdmin" ? "Overview" : "Dashboard")) ?? _menu.First();
            Select(start);

            await RefreshSyncAsync();
            await RefreshBellAsync();
            _syncTimer.Start();
        }

        private async Task RefreshSyncAsync()
        {
            if (_syncing || IsDisposed) return;
            var result = await _sync.StatusAsync();
            if (IsDisposed || !result.Success || result.Data == null) return;
            ShowSync(result.Data);
        }

        private async Task RunSyncAsync()
        {
            _syncing = true;
            _syncButton.Enabled = false;
            _syncButton.Text = "Syncing...";

            var result = await _sync.RunAsync();
            if (IsDisposed) return;

            _syncing = false;
            _syncButton.Enabled = true;
            _syncButton.Text = "Sync now";

            if (!result.Success || result.Data == null)
            {
                MessageBox.Show(this, result.Error ?? "The sync could not run.", "Sync");
                return;
            }

            ShowSync(result.Data);
            if (result.Data.Errors != null && result.Data.Errors.Count > 0)
                MessageBox.Show(this, result.Data.Message + "\r\n\r\n" + string.Join("\r\n", result.Data.Errors.Take(5)), "Sync");
        }

        private void ShowSync(SyncStatus s)
        {
            _syncPanel.Visible = s.Configured;
            if (!s.Configured) return;

            string text;
            if (!s.LastRunUtc.HasValue) text = "Not synced yet";
            else if (!s.Online) text = "Offline";
            else
            {
                int minutes = (int)(DateTime.UtcNow - s.LastRunUtc.Value).TotalMinutes;
                text = "Synced " + (minutes < 1 ? "just now" : minutes < 60 ? minutes + " min ago" : (minutes / 60) + " h ago");
            }
            if (s.Pending > 0) text += "  -  " + s.Pending + " waiting";

            _syncLabel.Text = text;
            _syncLabel.ForeColor = (!s.Online && s.LastRunUtc.HasValue) || (s.Errors != null && s.Errors.Count > 0) ? Theme.AmberText : Theme.StormBlue;
        }

        private async Task OnBranchChangedAsync()
        {
            if (_loadingBranches) return;

            var branch = cboBranch.SelectedItem as Branch;
            App.BranchId = (branch == null || branch.BranchId == 0) ? (int?)null : branch.BranchId;

            var screen = _current as IRefreshable;
            if (screen != null) await screen.RefreshAsync();
        }

        // A card on a screen asked for another page. Wait for its click to finish before the old screen is disposed.
        private void OpenByTitle(string title)
        {
            OpenByTitle(title, null);
        }

        // Same, but the page opens already filtered (for example Customers with "Active")
        private void OpenByTitle(string title, string preset)
        {
            MenuEntry entry = FindEntry(title);
            if (entry == null) return;
            BeginInvoke(new Action(() => { if (!IsDisposed) Select(entry, preset); }));
        }

        // Screens and cards ask for a page by its older or shorter name; these are the menu titles they now mean
        private static readonly Dictionary<string, string[]> TitleAliases = new Dictionary<string, string[]>(StringComparer.OrdinalIgnoreCase)
        {
            { "Customers", new[] { "Customer Management" } },
            { "Payments", new[] { "Payment Recording" } },
            { "Production", new[] { "Content Deliverables", "My Deliverables" } },
            { "Agencies", new[] { "User Management" } }
        };

        private MenuEntry FindEntry(string title)
        {
            MenuEntry entry = _menu.FirstOrDefault(m => m.Title == title);
            string[] names;
            if (entry == null && TitleAliases.TryGetValue(title ?? "", out names))
                foreach (string name in names)
                {
                    entry = _menu.FirstOrDefault(m => m.Title == name);
                    if (entry != null) break;
                }
            return entry;
        }

        private void Select(MenuEntry entry, string preset = null)
        {
            foreach (NavButton button in _navButtons)
                button.Active = ReferenceEquals(button.Tag, entry);
            if (_userCard != null) _userCard.BackColor = ReferenceEquals(entry, _profileEntry) ? Theme.NavyCard : Theme.Navy;

            // Detach first so nothing can be routed to the old screen while it is being disposed.
            Control old = _current;
            _current = null;
            if (old != null)
            {
                content.Controls.Remove(old);
                old.Dispose();
            }

            _current = entry.Create();
            var navigating = _current as INavigatingScreen;
            if (navigating != null) navigating.NavigateRequested += OpenByTitle;
            var navigatingPreset = _current as INavigatingWithPreset;
            if (navigatingPreset != null) navigatingPreset.NavigatePresetRequested += OpenByTitle;
            var presetScreen = _current as IPresetScreen;
            if (preset != null && presetScreen != null) presetScreen.ApplyPreset(preset);   // before the page is shown and loads
            _current.Dock = DockStyle.Fill;
            content.Controls.Add(_current);
        }

        private void Logout()
        {
            var answer = MessageBox.Show(
                this,
                "Are you sure you want to log out?",
                "Log out",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question,
                MessageBoxDefaultButton.Button2);   // "No" is the default, so a stray Enter won't log you out

            if (answer != DialogResult.Yes) return;

            App.Auth.Logout();
            App.Session = null;
            App.BranchId = null;
            LogoutRequested = true;
            Close();
        }
    }
}