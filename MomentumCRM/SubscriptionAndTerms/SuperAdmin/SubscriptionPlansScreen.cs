using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using MomentumCRM.domain.entities;
using MomentumCRM.Forms;
using MomentumCRM.Helpers;
using MomentumCRM.Models;
using MomentumCRM.Services;
using MomentumCRM.UIComponents;

namespace MomentumCRM.UserControls
{
    // Super Admin: the plans agencies can subscribe to. Plans are archived, never deleted.
    public partial class SubscriptionPlansScreen : ScreenBase, IRefreshable
    {
        private static readonly string[] StatusFilter = { "All statuses", "Active", "Inactive", "Archived" };

        private PlatformClient _client;
        private PagerBar _pager;
        private List<SubscriptionPlan> _plans = new List<SubscriptionPlan>();
        private List<SubscriptionPlan> _archived;   // loaded when the Archived filter is first chosen
        private List<SubscriptionPlan> _shown = new List<SubscriptionPlan>();

        public SubscriptionPlansScreen()
        {
            InitializeComponent();

            if (IsDesignTime) return;

            _client = new PlatformClient(App.Api);
            _pager = new PagerBar();
            lblFooter.Controls.Add(_pager);
            _pager.PageChanged += (s, e) => ApplyFilter();

            NativeMethods.SetCue(txtSearch, "Search by plan name...");
            cboStatus.Items.AddRange(StatusFilter);
            cboStatus.SelectedIndex = 0;

            btnAdd.Click += async (s, e) => await OpenDialogAsync(null);
            txtSearch.TextChanged += (s, e) => { _pager.Reset(); ApplyFilter(); };
            cboStatus.SelectedIndexChanged += async (s, e) => await RunAsync(async () =>
            {
                _pager.Reset();
                if (IsArchivedView && _archived == null) await LoadArchivedAsync();
                ApplyFilter();
            }, "Subscription Plans");

            grid.CellPainting += Grid_CellPainting;
            grid.CellMouseClick += Grid_CellMouseClick;
            grid.CellMouseMove += Grid_CellMouseMove;
            grid.CellMouseLeave += (s, e) => grid.Cursor = Cursors.Default;

            Load += async (s, e) => await RunAsync(LoadAllAsync, "Subscription Plans");
            ApplyFilter();
        }

        private bool IsArchivedView { get { return (cboStatus.SelectedItem as string) == "Archived"; } }

        private async Task LoadAllAsync()
        {
            int id = BeginLoad();
            var result = await _client.PlansAsync();
            if (!IsLatest(id)) return;
            if (!result.Success) ShowError(result.Error, "Subscription Plans");
            _plans = result.Data ?? new List<SubscriptionPlan>();
            ApplyFilter();
        }

        private async Task LoadArchivedAsync()
        {
            var result = await _client.PlansAsync(true);
            if (!IsAlive) return;
            if (!result.Success) ShowError(result.Error, "Subscription Plans");
            _archived = result.Data ?? new List<SubscriptionPlan>();
        }

        private async Task ReloadAsync()
        {
            _archived = null;
            await LoadAllAsync();
            if (!IsAlive) return;
            if (IsArchivedView)
            {
                await LoadArchivedAsync();
                ApplyFilter();
            }
        }

        private void ApplyFilter()
        {
            if (!IsUsable(grid)) return;
            bool archivedView = IsArchivedView;
            var source = archivedView ? (_archived ?? new List<SubscriptionPlan>()) : _plans;
            string term = txtSearch.Text.Trim();
            string status = cboStatus.SelectedIndex > 0 && !archivedView ? cboStatus.SelectedItem as string : null;

            var filtered = source
                .Where(x => term == "" || x.Name.IndexOf(term, StringComparison.OrdinalIgnoreCase) >= 0)
                .Where(x => status == null || (x.IsActive ? "Active" : "Inactive") == status)
                .ToList();
            _shown = _pager.Slice(filtered);

            grid.Rows.Clear();
            if (_shown.Count > 0) grid.Rows.Add(_shown.Count);
            grid.ClearSelection();

            lblCardCount.Text = filtered.Count + " of " + source.Count + (archivedView ? " archived plans" : " plans");
            lblFooter.Text = _pager.Summary("plans");
        }

        // View + Edit + Archive, or View + Restore for archived plans.
        private static void ActionRects(int cellWidth, int cellHeight, bool archived, out Rectangle view, out Rectangle edit, out Rectangle last)
        {
            int y = (cellHeight - 30) / 2;
            last = new Rectangle(cellWidth - 16 - 74, y, 74, 30);
            edit = archived ? Rectangle.Empty : new Rectangle(last.X - 8 - 56, y, 56, 30);
            int left = archived ? last.X : edit.X;
            view = new Rectangle(left - 8 - 56, y, 56, 30);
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
            SubscriptionPlan x = _shown[e.RowIndex];

            using (var back = new SolidBrush(grid.Rows[e.RowIndex].Selected ? Theme.Frost : Color.White))
                g.FillRectangle(back, cell);
            using (var line = new Pen(Theme.Frost))
                g.DrawLine(line, cell.X, cell.Bottom - 1, cell.Right, cell.Bottom - 1);

            string column = grid.Columns[e.ColumnIndex].Name;
            var text = new Rectangle(cell.X + 16, cell.Y, cell.Width - 20, cell.Height);

            if (column == "name")
                Painter.DrawText(g, x.Name, F.M(10.5f), x.IsActive ? Theme.InkBlue : Theme.StormBlue, text, StringAlignment.Near, StringAlignment.Center);
            else if (column == "fee")
                Painter.DrawText(g, Painter.Money(x.MonthlyFee), F.M(10.5f), Theme.InkBlue, text, StringAlignment.Near, StringAlignment.Center);
            else if (column == "users")
                Painter.DrawText(g, x.MaxUsers.ToString(), F.R(10.5f), Theme.InkBlue, text, StringAlignment.Near, StringAlignment.Center);
            else if (column == "features")
            {
                var top = new Rectangle(cell.X + 16, cell.Y + 10, cell.Width - 20, 18);
                var bottom = new Rectangle(cell.X + 16, cell.Y + 30, cell.Width - 20, 18);
                Painter.DrawText(g, x.HasBusinessIntelligence ? "Business Intelligence" : "No Business Intelligence", F.R(9.5f),
                                 x.HasBusinessIntelligence ? Theme.InkBlue : Theme.StormBlue, top, StringAlignment.Near, StringAlignment.Center);
                Painter.DrawText(g, x.MaxBranches == 0 ? "No branching" : "Branching, up to " + x.MaxBranches, F.R(9.5f),
                                 x.MaxBranches == 0 ? Theme.StormBlue : Theme.InkBlue, bottom, StringAlignment.Near, StringAlignment.Center);
            }
            else if (column == "agencies")
                Painter.DrawText(g, x.AgenciesUsing.ToString(), F.R(10.5f), Theme.StormBlue, text, StringAlignment.Near, StringAlignment.Center);
            else if (column == "status")
            {
                if (x.IsArchived) Painter.DrawBadge(g, cell, "Archived", Theme.Frost, Theme.StormBlue);
                else if (x.IsActive) Painter.DrawBadge(g, cell, "Active", Theme.GreenTint, Theme.GreenText);
                else Painter.DrawBadge(g, cell, "Inactive", Theme.Frost, Theme.StormBlue);
            }
            else if (column == "actions")
            {
                Rectangle view, edit, last;
                ActionRects(cell.Width, cell.Height, IsArchivedView, out view, out edit, out last);
                view.Offset(cell.Location);
                last.Offset(cell.Location);
                Painter.DrawButton(g, view, "View", ButtonKind.Outline, false, true, F.B(9f));
                if (IsArchivedView)
                {
                    Painter.DrawButton(g, last, "Restore", ButtonKind.Outline, false, true, F.B(9f));
                }
                else
                {
                    edit.Offset(cell.Location);
                    Painter.DrawButton(g, edit, "Edit", ButtonKind.Outline, false, true, F.B(9f));
                    Painter.DrawButton(g, last, "Archive", ButtonKind.Danger, false, true, F.B(9f));
                }
            }
        }

        private enum ActionKind { None, View, Edit, Archive, Restore }

        private ActionKind HitTestAction(int col, int row, int x, int y)
        {
            if (col < 0 || row < 0 || row >= _shown.Count || grid.Columns[col].Name != "actions") return ActionKind.None;

            var cell = grid.GetCellDisplayRectangle(col, row, false);
            Rectangle view, edit, last;
            ActionRects(cell.Width, cell.Height, IsArchivedView, out view, out edit, out last);

            var point = new Point(x, y);
            if (view.Contains(point)) return ActionKind.View;
            if (edit.Contains(point)) return ActionKind.Edit;
            if (last.Contains(point)) return IsArchivedView ? ActionKind.Restore : ActionKind.Archive;
            return ActionKind.None;
        }

        private void Grid_CellMouseMove(object sender, DataGridViewCellMouseEventArgs e)
        {
            grid.Cursor = HitTestAction(e.ColumnIndex, e.RowIndex, e.X, e.Y) != ActionKind.None ? Cursors.Hand : Cursors.Default;
        }

        private async void Grid_CellMouseClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            if (e.RowIndex < 0 || e.RowIndex >= _shown.Count) return;

            var action = HitTestAction(e.ColumnIndex, e.RowIndex, e.X, e.Y);
            if (action == ActionKind.None) return;

            SubscriptionPlan item = _shown[e.RowIndex];
            if (action == ActionKind.View) ShowDetails(item);
            else if (action == ActionKind.Edit) await OpenDialogAsync(item);
            else await ArchiveAsync(item, action == ActionKind.Archive);
        }

        // What the plan gives an agency, in plain words
        private void ShowDetails(SubscriptionPlan x)
        {
            string branching = x.MaxBranches == 0
                ? "Not included. The agency works as one location, with no branches and no branch filter."
                : "Included, up to " + x.MaxBranches + (x.MaxBranches == 1 ? " branch" : " branches")
                  + ". Customers and users belong to a branch. The Admin switches branches from the top bar and each Manager only sees their own branch.";
            string intelligence = x.HasBusinessIntelligence
                ? "Included. The Dashboard shows charts (content output, revenue against target, payment lapse, workflow, contracts, customers by status). "
                  + "Reports can be viewed and exported to PDF. Open Retention offers a promotion to customers at risk, with the data as its reason, and every offer is kept in the customer actions history."
                : "Not included. The Dashboard keeps its number cards and two lists, with no charts, no Reports and no Open Retention.";

            var fields = new List<KeyValuePair<string, string>>();
            fields.Add(new KeyValuePair<string, string>("Plan", x.Name));
            fields.Add(new KeyValuePair<string, string>("Monthly fee", Painter.Money(x.MonthlyFee)));
            fields.Add(new KeyValuePair<string, string>("Status", x.IsArchived ? "Archived. Agencies already on it keep it, but it can't be given to new agencies." : x.IsActive ? "Active" : "Inactive"));
            fields.Add(new KeyValuePair<string, string>("Agencies on this plan", x.AgenciesUsing.ToString()));
            fields.Add(new KeyValuePair<string, string>("Users", "Up to " + x.MaxUsers + " active users (Admin, Manager and Staff together)."));
            fields.Add(new KeyValuePair<string, string>("Business Intelligence", intelligence));
            fields.Add(new KeyValuePair<string, string>("Branching", branching));
            fields.Add(new KeyValuePair<string, string>("In every plan",
                "Customers, retainers and contracts, payments with the payment policy, content requests, production, feedback and inquiries, promotions and the agency's own settings."));

            using (var dialog = new ViewDialog(x.Name + " plan", fields))
                dialog.ShowDialog(FindForm());
            grid.ClearSelection();
        }

        private async Task OpenDialogAsync(SubscriptionPlan existing)
        {
            using (var dialog = new PlanDialog(_client, existing))
            {
                if (dialog.ShowDialog(FindForm()) == DialogResult.OK)
                    await LoadAllAsync();
            }
        }

        private async Task ArchiveAsync(SubscriptionPlan item, bool archive)
        {
            string verb = archive ? "Archive" : "Restore";
            string question = verb + " the plan \"" + item.Name + "\"?"
                + (archive ? " Agencies already on it keep it, but it can't be given to new agencies. You can restore it from the Archived filter." : "");
            if (MessageBox.Show(question, verb + " plan", MessageBoxButtons.YesNo) != DialogResult.Yes)
                return;

            var result = await _client.ArchivePlanAsync(item.SubscriptionPlanId, archive);
            if (!IsAlive) return;
            if (!result.Success)
            {
                ShowError(result.Error, verb + " plan");
                return;
            }

            await ReloadAsync();
        }

        public Task RefreshAsync() => RunAsync(LoadAllAsync, "Subscription Plans");
    }
}