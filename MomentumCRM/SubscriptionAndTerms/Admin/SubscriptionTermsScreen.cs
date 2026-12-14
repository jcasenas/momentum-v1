using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using MomentumCRM.domain.entities;
using MomentumCRM.domain.enums;
using MomentumCRM.Forms;
using MomentumCRM.Helpers;
using MomentumCRM.Models;
using MomentumCRM.Services;
using MomentumCRM.UIComponents;

namespace MomentumCRM.UserControls
{
    public partial class SubscriptionTermsScreen : ScreenBase
    {
        private enum View { History, Terms }

        private static readonly string[] TabNames = { "Subscription History", "Terms & Conditions" };

        private SubscriptionClient _client;
        private SubscriptionRequestClient _requestClient;
        private List<SubscriptionRequest> _myRequests = new List<SubscriptionRequest>();
        private View _view = View.History;
        private List<CompanySubscription> _history = new List<CompanySubscription>();
        private List<TermsAcceptance> _people = new List<TermsAcceptance>();
        private int _latestVersion;

        private List<Button> tabButtons;

        public SubscriptionTermsScreen()
        {
            InitializeComponent();

            if (IsDesignTime) return;

            _client = new SubscriptionClient(App.Api);
            _requestClient = new SubscriptionRequestClient(App.Api);

            // Ask the system administrator to change the plan or cancel
            btnPlans.Click += async (s, e) => await OpenPlansAsync();
            btnCancelPlan.Click += async (s, e) => await OpenCancelAsync();
            btnWithdraw.Click += async (s, e) => await WithdrawAsync();

            tabButtons = new List<Button> { btnTabHistory, btnTabTerms };
            for (int i = 0; i < tabButtons.Count; i++)
            {
                int index = i;
                tabButtons[i].Tag = index;
                tabButtons[i].UseMnemonic = false;
                tabButtons[i].Click += (s, e) => SelectTab(index);
            }
            UpdateTabStyles();

            // Apply theme
            lblTermsCaption.ForeColor = ColorTranslator.FromHtml("#68759C");
            lblTermsCaption.Font = new Font("Segoe UI", 9f);

            grid.CellPainting += Grid_CellPainting;

            BuildColumns();
            Load += async (s, e) => await RunAsync(LoadAsync, "Subscription & Terms");
        }

        // Inside the Settings tabs the page title comes from the tab screen
        public void EmbedInTabs()
        {
            headerPanel.Visible = false;
        }

        private void SelectTab(int index)
        {
            _view = index == 0 ? View.History : View.Terms;
            BuildColumns();
            UpdateTabStyles();
            ShowRows();
        }

        private void UpdateTabStyles()
        {
            for (int i = 0; i < tabButtons.Count; i++)
            {
                bool isSelected = i == (int)_view;
                tabButtons[i].ForeColor = isSelected ? Color.White : Color.LightGray;
                tabButtons[i].Font = new Font("Segoe UI", 10f, isSelected ? FontStyle.Bold : FontStyle.Regular);
            }
        }

        private void UpdateTabs()
        {
            int[] counts = { _history.Count, _people.Count };
            for (int i = 0; i < tabButtons.Count; i++)
                tabButtons[i].Text = TabNames[i] + " (" + counts[i] + ")";
        }

        private async Task LoadAsync()
        {
            string error = null;

            var subscription = await _client.GetAsync();
            if (!IsAlive) return;
            if (!subscription.Success) error = subscription.Error;
            _history = subscription.Data ?? new List<CompanySubscription>();
            ShowKpis(_history.FirstOrDefault());   // newest first, so the first one is the current plan

            var mine = await _requestClient.MineAsync();
            if (!IsAlive) return;
            if (!mine.Success && error == null) error = mine.Error;
            _myRequests = mine.Data ?? new List<SubscriptionRequest>();

            var latest = await _client.LatestTermsAsync();
            if (!IsAlive) return;
            if (!latest.Success && error == null) error = latest.Error;
            if (latest.Data != null)
            {
                _latestVersion = latest.Data.Version;
                lblTermsCaption.Text = latest.Data.Title + " - version " + latest.Data.Version + ", published "
                                     + latest.Data.PublishedAt.ToString("MMM d, yyyy");
                txtTerms.Text = latest.Data.Body;
                txtTerms.SelectionStart = 0;
                txtTerms.SelectionLength = 0;
            }

            var report = await _client.TermsReportAsync();
            if (!IsAlive) return;
            if (!report.Success && error == null) error = report.Error;
            _people = report.Data ?? new List<TermsAcceptance>();

            UpdateTabs();
            ShowRows();
            if (error != null) ShowError(error, "Subscription & Terms");
        }

        private void ShowKpis(CompanySubscription sub)
        {
            kpiStrip.Controls.Clear();
            var kpi = new KpiStrip { Dock = DockStyle.Fill };
            kpiStrip.Controls.Add(kpi);

            if (sub == null || string.IsNullOrEmpty(sub.PlanName))
            {
                kpi.SetItems(new[] { "Current plan", "Monthly fee", "Users", "Branches", "Valid until" },
                             new[] { "-", "-", "-", "-", "-" });
                return;
            }

            string validCaption = sub.DaysLeft >= 0 ? "Valid until (" + sub.DaysLeft + " days left)" : "Ended " + (-sub.DaysLeft) + " days ago";
            kpi.SetItems(
                new[] { "Current plan", "Monthly fee", "Users", "Branches", validCaption },
                new[]
                {
                    sub.PlanName,
                    Painter.Money(sub.MonthlyFee),
                    sub.UsersUsed + " of " + sub.MaxUsers,
                    sub.MaxBranches == 0 ? "Not included" : sub.BranchesUsed + " of " + sub.MaxBranches,
                    sub.EndDate.ToString("MMM d, yyyy")
                });
        }

        private void ShowRows()
        {
            if (!IsUsable(grid)) return;
            termsPanel.Visible = _view == View.Terms;

            grid.Rows.Clear();
            int count = _view == View.History ? _history.Count : _people.Count;
            if (count > 0) grid.Rows.Add(count);
            grid.ClearSelection();
            UpdateRequestBar();

            if (_view == View.History)
            {
                lblCardCount.Text = count + " subscriptions";
                lblFooter.Text = FooterText();
            }
            else
            {
                int accepted = _people.Count(x => x.AcceptedVersion == _latestVersion);
                lblCardCount.Text = accepted + " of " + count + " accepted version " + _latestVersion;
                lblFooter.Text = "Everyone is asked to accept the latest version when they log in.";
            }
        }

        // ---------- requests to the system administrator ----------
        private SubscriptionRequest Pending()
        {
            return _myRequests.FirstOrDefault(r => r.Status == SubscriptionRequestStatus.Pending);
        }

        private SubscriptionRequest Waiting()
        {
            return _myRequests.FirstOrDefault(r => r.Status == SubscriptionRequestStatus.Approved && !r.AppliedAt.HasValue);
        }

        private void UpdateRequestBar()
        {
            bool history = _view == View.History;
            CompanySubscription current = _history.FirstOrDefault();
            SubscriptionRequest pending = Pending();
            SubscriptionRequest waiting = Waiting();
            bool active = current != null && current.Status == SubscriptionStatus.Active && current.DaysLeft >= 0;

            btnPlans.Visible = history;
            btnCancelPlan.Visible = history;
            btnWithdraw.Visible = history && pending != null;

            btnPlans.Enabled = active;
            btnCancelPlan.Enabled = active && pending == null && (waiting == null || waiting.Type != SubscriptionRequestType.Cancellation);
        }

        private static string Describe(SubscriptionRequest r)
        {
            return r.Type == SubscriptionRequestType.Cancellation ? "cancellation" : r.Type.ToString().ToLower() + " to " + r.RequestedPlanName;
        }

        private string FooterText()
        {
            SubscriptionRequest pending = Pending();
            if (pending != null) return "Waiting for the system administrator: " + Describe(pending) + ".";

            SubscriptionRequest waiting = Waiting();
            if (waiting != null && waiting.PeriodEnd.HasValue)
            {
                string end = waiting.PeriodEnd.Value.ToString("MMM d, yyyy");
                return waiting.Type == SubscriptionRequestType.Cancellation
                    ? "Cancellation approved. Your access ends on " + end + "."
                    : "Downgrade to " + waiting.RequestedPlanName + " approved. It starts when your subscription renews after " + end + ".";
            }

            SubscriptionRequest last = _myRequests.FirstOrDefault();
            if (last != null && last.Status == SubscriptionRequestStatus.Declined)
                return "Your last request was declined" + (string.IsNullOrEmpty(last.DecisionNote) ? "." : ": " + last.DecisionNote);

            return "To change your plan or cancel, send a request to the system administrator.";
        }

        private async Task OpenPlansAsync()
        {
            CompanySubscription current = _history.FirstOrDefault();
            using (var dialog = new PlanRequestDialog(_requestClient, current, Pending() != null))
            {
                if (dialog.ShowDialog(FindForm()) != DialogResult.OK) return;
            }
            await RunAsync(LoadAsync, "Subscription & Terms");
        }

        private async Task OpenCancelAsync()
        {
            CompanySubscription current = _history.FirstOrDefault();
            if (current == null) return;

            using (var dialog = new CancelRequestDialog(_requestClient, current))
            {
                if (dialog.ShowDialog(FindForm()) != DialogResult.OK) return;
            }
            await RunAsync(LoadAsync, "Subscription & Terms");
        }

        private async Task WithdrawAsync()
        {
            SubscriptionRequest pending = Pending();
            if (pending == null) return;
            if (MessageBox.Show(FindForm(), "Withdraw your " + Describe(pending) + " request?", "Withdraw request", MessageBoxButtons.YesNo) != DialogResult.Yes) return;

            var result = await _requestClient.WithdrawAsync(pending.SubscriptionRequestId);
            if (!IsAlive) return;
            if (!result.Success)
            {
                ShowError(result.Error, "Withdraw request");
                return;
            }
            await RunAsync(LoadAsync, "Subscription & Terms");
        }

        private void BuildColumns()
        {
            grid.Rows.Clear();
            grid.Columns.Clear();

            if (_view == View.History)
            {
                AddColumn("plan", "Plan", 22);
                AddColumn("fee", "Monthly fee", 15);
                AddColumn("includes", "Includes", 26);
                AddColumn("start", "Start", 13);
                AddColumn("end", "End", 13);
                AddColumn("status", "Status", 11);
            }
            else
            {
                AddColumn("name", "Name", 30);
                AddColumn("role", "Role", 14);
                AddColumn("version", "Accepted version", 16);
                AddColumn("accepted", "Accepted on", 18);
                AddColumn("status", "Status", 16);
            }
        }

        private void AddColumn(string name, string headerText, float weight)
        {
            grid.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = name,
                HeaderText = headerText,
                FillWeight = weight,
                SortMode = DataGridViewColumnSortMode.NotSortable
            });
        }

        private static string Includes(int maxUsers, int maxBranches)
        {
            return maxUsers + " users, " + (maxBranches == 0 ? "no branches" : "up to " + maxBranches + " branches");
        }

        private void Grid_CellPainting(object sender, DataGridViewCellPaintingEventArgs e)
        {
            if (e.ColumnIndex < 0) return;
            e.Handled = true;

            Graphics g = e.Graphics;
            Painter.Prepare(g);
            Rectangle cell = e.CellBounds;

            if (e.RowIndex < 0)
            {
                using (var navy = new SolidBrush(Theme.Navy)) g.FillRectangle(navy, cell);
                var headerText = new Rectangle(cell.X + 16, cell.Y, cell.Width - 20, cell.Height);
                Painter.DrawText(g, grid.Columns[e.ColumnIndex].HeaderText.ToUpper(), F.M(8.5f),
                                 Theme.LightPeriwinkle, headerText, StringAlignment.Near, StringAlignment.Center);
                return;
            }

            int count = _view == View.History ? _history.Count : _people.Count;
            if (e.RowIndex >= count) return;

            using (var back = new SolidBrush(grid.Rows[e.RowIndex].Selected ? Theme.Frost : Color.White))
                g.FillRectangle(back, cell);
            using (var line = new Pen(Theme.Frost))
                g.DrawLine(line, cell.X, cell.Bottom - 1, cell.Right, cell.Bottom - 1);

            string column = grid.Columns[e.ColumnIndex].Name;
            var text = new Rectangle(cell.X + 16, cell.Y, cell.Width - 20, cell.Height);

            if (_view == View.History)
            {
                CompanySubscription x = _history[e.RowIndex];
                if (column == "plan")
                    Painter.DrawText(g, x.PlanName, F.M(10.5f), Theme.InkBlue, text, StringAlignment.Near, StringAlignment.Center);
                else if (column == "fee")
                    Painter.DrawText(g, Painter.Money(x.MonthlyFee), F.M(10.5f), Theme.InkBlue, text, StringAlignment.Near, StringAlignment.Center);
                else if (column == "includes")
                    Painter.DrawText(g, Includes(x.MaxUsers, x.MaxBranches), F.R(10.5f), Theme.StormBlue, text, StringAlignment.Near, StringAlignment.Center);
                else if (column == "start")
                    Painter.DrawText(g, x.StartDate.ToString("MMM d, yyyy"), F.R(10.5f), Theme.StormBlue, text, StringAlignment.Near, StringAlignment.Center);
                else if (column == "end")
                    Painter.DrawText(g, x.EndDate.ToString("MMM d, yyyy"), F.R(10.5f), Theme.StormBlue, text, StringAlignment.Near, StringAlignment.Center);
                else if (column == "status")
                {
                    Color back, fore;
                    Painter.SimpleStatusColors(x.Status.ToString(), out back, out fore);
                    Painter.DrawBadge(g, cell, x.Status.ToString(), back, fore);
                }
            }
            else
            {
                TermsAcceptance x = _people[e.RowIndex];
                if (column == "name")
                {
                    Painter.DrawAvatar(g, new Rectangle(cell.X + 16, cell.Y + (cell.Height - 34) / 2, 34, 34), x.FullName);
                    var top = new Rectangle(cell.X + 60, cell.Y + 10, cell.Width - 66, 20);
                    var bottom = new Rectangle(cell.X + 60, cell.Y + 30, cell.Width - 66, 18);
                    Painter.DrawText(g, x.FullName, F.M(10.5f), Theme.InkBlue, top, StringAlignment.Near, StringAlignment.Center);
                    Painter.DrawText(g, x.Username, F.R(8.5f), Theme.StormBlue, bottom, StringAlignment.Near, StringAlignment.Center);
                }
                else if (column == "role")
                {
                    if (x.Role == "Admin") Painter.DrawBadge(g, cell, "Admin", Theme.BlueTint, Theme.Base);
                    else if (x.Role == "Manager") Painter.DrawBadge(g, cell, "Manager", Theme.GreenTint, Theme.GreenText);
                    else Painter.DrawBadge(g, cell, "Staff", Theme.Frost, Theme.StormBlue);
                }
                else if (column == "version")
                {
                    Painter.DrawText(g, x.AcceptedVersion.HasValue ? "v" + x.AcceptedVersion.Value : "-", F.R(10.5f), Theme.InkBlue,
                                     text, StringAlignment.Near, StringAlignment.Center);
                }
                else if (column == "accepted")
                {
                    string when = x.AcceptedVersion.HasValue
                        ? DateTime.SpecifyKind(x.AcceptedAt, DateTimeKind.Utc).ToLocalTime().ToString("MMM d, yyyy")
                        : "-";
                    Painter.DrawText(g, when, F.R(10.5f), Theme.StormBlue, text, StringAlignment.Near, StringAlignment.Center);
                }
                else if (column == "status")
                {
                    if (x.AcceptedVersion == _latestVersion) Painter.DrawBadge(g, cell, "Accepted", Theme.GreenTint, Theme.GreenText);
                    else if (x.AcceptedVersion.HasValue) Painter.DrawBadge(g, cell, "Needs v" + _latestVersion, Theme.AmberTint, Theme.AmberText);
                    else Painter.DrawBadge(g, cell, "Not yet", Theme.AmberTint, Theme.AmberText);
                }
            }
        }
    }
}