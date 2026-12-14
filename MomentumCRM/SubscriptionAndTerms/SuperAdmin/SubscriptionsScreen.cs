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
    // Super Admin: every agency's subscription. Renew, change the plan or cancel an agency's current one.
    public partial class SubscriptionsScreen : ScreenBase, IRefreshable, ISearchable
    {
        private class RowAction
        {
            public string Id;
            public string Label;
            public ButtonKind Kind;
            public int Width;
        }

        private static readonly string[] StatusFilter = { "All statuses", "Active", "Expired", "Cancelled" };

        private PlatformClient _platform;
        private AgencyClient _agencies;
        private SubscriptionRequestClient _requests;
        private PagerBar _pager;
        private List<CompanySubscription> _all = new List<CompanySubscription>();
        private List<CompanySubscription> _shown = new List<CompanySubscription>();

        public SubscriptionsScreen()
        {
            InitializeComponent();

            if (IsDesignTime) return;

            _platform = new PlatformClient(App.Api);
            _agencies = new AgencyClient(App.Api);
            _requests = new SubscriptionRequestClient(App.Api);

            // Subscriptions are created with the agency, so "+ Add" is not needed. The button opens the agencies' plan requests instead.
            btnAdd.Text = "Requests";
            btnAdd.Width = 150;
            btnAdd.Left -= 30;
            btnAdd.Click += async (s, e) => await OpenRequestsAsync();

            _pager = new PagerBar();
            lblFooter.Controls.Add(_pager);
            _pager.PageChanged += (s, e) => ApplyFilter();

            NativeMethods.SetCue(txtSearch, "Search by agency or plan...");
            cboStatus.Items.AddRange(StatusFilter);
            cboStatus.SelectedIndex = 0;

            txtSearch.TextChanged += (s, e) => { _pager.Reset(); ApplyFilter(); };
            cboStatus.SelectedIndexChanged += (s, e) => { _pager.Reset(); ApplyFilter(); };
            chkCurrent.CheckedChanged += (s, e) => { _pager.Reset(); ApplyFilter(); };

            grid.CellPainting += Grid_CellPainting;
            grid.CellMouseClick += Grid_CellMouseClick;
            grid.CellMouseMove += (s, e) => grid.Cursor = HitTest(e.ColumnIndex, e.RowIndex, e.X, e.Y) != null ? Cursors.Hand : Cursors.Default;
            grid.CellMouseLeave += (s, e) => grid.Cursor = Cursors.Default;

            Load += async (s, e) => await RunAsync(LoadAsync, "Subscriptions");
            ApplyFilter();
        }

        // Only an agency's current period can be changed. Cancel is only offered while it is Active.
        private List<RowAction> ActionsFor(CompanySubscription x)
        {
            var list = new List<RowAction>();
            if (!x.IsCurrent) return list;

            list.Add(new RowAction { Id = "Renew", Label = "Renew", Kind = ButtonKind.Primary, Width = 76 });
            list.Add(new RowAction { Id = "Plan", Label = "Change plan", Kind = ButtonKind.Outline, Width = 104 });
            if (x.Status == SubscriptionStatus.Active) list.Add(new RowAction { Id = "Cancel", Label = "Cancel", Kind = ButtonKind.Danger, Width = 70 });
            return list;
        }

        private static List<Rectangle> ActionRects(int cellWidth, int cellHeight, List<RowAction> actions)
        {
            var rects = new Rectangle[actions.Count];
            int x = cellWidth - 16;
            int y = (cellHeight - 30) / 2;
            for (int i = actions.Count - 1; i >= 0; i--)
            {
                x -= actions[i].Width;
                rects[i] = new Rectangle(x, y, actions[i].Width, 30);
                x -= 8;
            }
            return rects.ToList();
        }

        // The button under the mouse, or null
        private RowAction HitTest(int col, int row, int x, int y)
        {
            if (col < 0 || row < 0 || row >= _shown.Count || grid.Columns[col].Name != "actions") return null;

            var cell = grid.GetCellDisplayRectangle(col, row, false);
            List<RowAction> actions = ActionsFor(_shown[row]);
            List<Rectangle> rects = ActionRects(cell.Width, cell.Height, actions);
            var point = new Point(x, y);

            for (int i = 0; i < actions.Count; i++)
                if (rects[i].Contains(point)) return actions[i];
            return null;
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

            if (e.RowIndex >= _shown.Count) return;
            CompanySubscription x = _shown[e.RowIndex];

            using (var back = new SolidBrush(grid.Rows[e.RowIndex].Selected ? Theme.Frost : Color.White))
                g.FillRectangle(back, cell);
            using (var line = new Pen(Theme.Frost))
                g.DrawLine(line, cell.X, cell.Bottom - 1, cell.Right, cell.Bottom - 1);

            string column = grid.Columns[e.ColumnIndex].Name;
            var text = new Rectangle(cell.X + 16, cell.Y, cell.Width - 20, cell.Height);
            bool active = x.Status == SubscriptionStatus.Active;
            bool past = active && x.DaysLeft < 0;
            bool soon = active && !past && x.DaysLeft <= 30;

            if (column == "agency")
            {
                Painter.DrawAvatar(g, new Rectangle(cell.X + 16, cell.Y + (cell.Height - 34) / 2, 34, 34), x.AgencyName);
                var top = new Rectangle(cell.X + 60, cell.Y + 10, cell.Width - 66, 20);
                var bottom = new Rectangle(cell.X + 60, cell.Y + 30, cell.Width - 66, 18);
                Painter.DrawText(g, x.AgencyName, F.M(10.5f), x.IsCurrent ? Theme.InkBlue : Theme.StormBlue, top, StringAlignment.Near, StringAlignment.Center);
                Painter.DrawText(g, "AGY-" + x.AgencyCode + (x.IsCurrent ? "" : "  -  earlier period"), F.R(8.5f), Theme.StormBlue, bottom, StringAlignment.Near, StringAlignment.Center);
            }
            else if (column == "plan")
                Painter.DrawBadge(g, cell, x.PlanName, Theme.BlueTint, Theme.Base);
            else if (column == "fee")
                Painter.DrawText(g, Painter.Money(x.MonthlyFee), F.M(10.5f), Theme.InkBlue, text, StringAlignment.Near, StringAlignment.Center);
            else if (column == "start")
                Painter.DrawText(g, x.StartDate.ToString("MMM d, yyyy"), F.R(10.5f), Theme.StormBlue, text, StringAlignment.Near, StringAlignment.Center);
            else if (column == "end")
                Painter.DrawText(g, x.EndDate.ToString("MMM d, yyyy"), F.M(10.5f), past ? Theme.RedText : soon ? Theme.AmberText : Theme.InkBlue, text, StringAlignment.Near, StringAlignment.Center);
            else if (column == "status")
            {
                if (past) Painter.DrawBadge(g, cell, "Past end", Theme.RedTint, Theme.RedText);
                else if (soon) Painter.DrawBadge(g, cell, "Ending soon", Theme.AmberTint, Theme.AmberText);
                else
                {
                    Color back, fore;
                    Painter.SimpleStatusColors(x.Status.ToString(), out back, out fore);
                    Painter.DrawBadge(g, cell, x.Status.ToString(), back, fore);
                }
            }
            else if (column == "actions")
            {
                List<RowAction> actions = ActionsFor(x);
                List<Rectangle> rects = ActionRects(cell.Width, cell.Height, actions);
                for (int i = 0; i < actions.Count; i++)
                {
                    Rectangle button = rects[i];
                    button.Offset(cell.Location);
                    Painter.DrawButton(g, button, actions[i].Label, actions[i].Kind, false, true, F.B(9f));
                }
            }
        }

        private async void Grid_CellMouseClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            RowAction action = HitTest(e.ColumnIndex, e.RowIndex, e.X, e.Y);
            if (action == null) return;

            CompanySubscription item = _shown[e.RowIndex];
            if (action.Id == "Renew") await RenewAsync(item);
            else if (action.Id == "Plan") await ChangePlanAsync(item);
            else await CancelAsync(item);
        }

        // ---------- data ----------
        private async Task LoadAsync()
        {
            int id = BeginLoad();
            var result = await _platform.SubscriptionsAsync();
            if (!IsLatest(id)) return;

            if (!result.Success) ShowError(result.Error, "Subscriptions");
            _all = result.Data ?? new List<CompanySubscription>();
            ApplyFilter();

            // how many requests are waiting for a decision
            var waiting = await _requests.ListAsync(true);
            if (IsAlive && waiting.Success && waiting.Data != null)
                btnAdd.Text = waiting.Data.Count > 0 ? "Requests (" + waiting.Data.Count + ")" : "Requests";
        }

        private async Task OpenRequestsAsync()
        {
            using (var dialog = new SubscriptionRequestsDialog(_requests))
                dialog.ShowDialog(FindForm());
            if (IsAlive) await RunAsync(LoadAsync, "Subscriptions");
        }

        public Task RefreshAsync()
        {
            return RunAsync(LoadAsync, "Subscriptions");
        }

        public void SetSearch(string text)
        {
            txtSearch.Text = text;
        }

        private void ApplyFilter()
        {
            if (!IsUsable(grid)) return;

            string term = txtSearch.Text.Trim();
            string status = cboStatus.SelectedIndex > 0 ? cboStatus.SelectedItem as string : null;

            var filtered = _all
                .Where(x => !chkCurrent.Checked || x.IsCurrent)
                .Where(x => term == ""
                    || (x.AgencyName != null && x.AgencyName.IndexOf(term, StringComparison.OrdinalIgnoreCase) >= 0)
                    || (x.PlanName != null && x.PlanName.IndexOf(term, StringComparison.OrdinalIgnoreCase) >= 0))
                .Where(x => status == null || x.Status.ToString() == status)
                .ToList();
            _shown = _pager.Slice(filtered);

            grid.Rows.Clear();
            if (_shown.Count > 0) grid.Rows.Add(_shown.Count);
            grid.ClearSelection();

            lblCardCount.Text = filtered.Count + " of " + _all.Count + " subscription periods";
            lblFooter.Text = _pager.Summary("subscriptions");
        }

        // ---------- actions ----------
        private async Task RenewAsync(CompanySubscription item)
        {
            DateTime from = item.EndDate.Date > DateTime.Today ? item.EndDate.Date : DateTime.Today;
            string question = "Renew " + item.AgencyName + " until " + from.AddYears(1).ToString("MMM d, yyyy") + "?";
            if (MessageBox.Show(FindForm(), question, "Renew subscription", MessageBoxButtons.YesNo) != DialogResult.Yes) return;

            var result = await _platform.RenewAsync(item.CompanySubscriptionId);
            if (!IsAlive) return;
            if (!result.Success)
            {
                ShowError(result.Error, "Renew subscription");
                return;
            }
            await LoadAsync();
        }

        private async Task ChangePlanAsync(CompanySubscription item)
        {
            using (var dialog = new ChangePlanDialog(_agencies, _platform, item))
            {
                if (dialog.ShowDialog(FindForm()) == DialogResult.OK) await LoadAsync();
            }
        }

        private async Task CancelAsync(CompanySubscription item)
        {
            string question = "Cancel " + item.AgencyName + "'s subscription? Nobody in that agency will be able to log in until you renew it.";
            if (MessageBox.Show(FindForm(), question, "Cancel subscription", MessageBoxButtons.YesNo, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button2) != DialogResult.Yes) return;

            var result = await _platform.CancelSubscriptionAsync(item.CompanySubscriptionId);
            if (!IsAlive) return;
            if (!result.Success)
            {
                ShowError(result.Error, "Cancel subscription");
                return;
            }
            await LoadAsync();
        }
    }
}