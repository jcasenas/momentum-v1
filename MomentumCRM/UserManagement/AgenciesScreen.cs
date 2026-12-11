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
    // Super Admin: every agency on the platform with its plan, usage and subscription
    public partial class AgenciesScreen : ScreenBase, IRefreshable, ISearchable
    {
        private static readonly string[] StatusFilter = { "All statuses", "Active", "Suspended" };

        private AgencyClient _client;
        private PagerBar _pager;
        private List<Company> _all = new List<Company>();
        private List<Company> _shown = new List<Company>();

        public AgenciesScreen()
        {
            InitializeComponent();

            if (IsDesignTime) return;

            _client = new AgencyClient(App.Api);
            _pager = new PagerBar();
            lblFooter.Controls.Add(_pager);
            _pager.PageChanged += (s, e) => ApplyFilter();

            NativeMethods.SetCue(txtSearch, "Search by agency name or code...");
            cboStatus.Items.AddRange(StatusFilter);
            cboStatus.SelectedIndex = 0;

            btnAdd.Click += async (s, e) => await RunAsync(AddAsync, "Agencies");
            txtSearch.TextChanged += (s, e) => { _pager.Reset(); ApplyFilter(); };
            cboStatus.SelectedIndexChanged += (s, e) => { _pager.Reset(); ApplyFilter(); };

            grid.CellPainting += Grid_CellPainting;
            grid.CellMouseClick += Grid_CellMouseClick;
            grid.CellMouseMove += (s, e) => grid.Cursor = HitButton(e.ColumnIndex, e.RowIndex, e.X, e.Y) ? Cursors.Hand : Cursors.Default;
            grid.CellMouseLeave += (s, e) => grid.Cursor = Cursors.Default;

            Load += async (s, e) => await RunAsync(LoadAsync, "Agencies");
            ApplyFilter();
        }

        private async Task LoadAsync()
        {
            int id = BeginLoad();
            var result = await _client.ListAsync();
            if (!IsLatest(id)) return;
            if (!result.Success) ShowError(result.Error, "Agencies");
            _all = result.Data ?? new List<Company>();
            ApplyFilter();
        }

        private void ApplyFilter()
        {
            if (!IsUsable(grid)) return;
            string term = txtSearch.Text.Trim();
            string status = cboStatus.SelectedIndex > 0 ? cboStatus.SelectedItem as string : null;

            var filtered = _all
                .Where(x => term == ""
                    || x.CompanyName.IndexOf(term, StringComparison.OrdinalIgnoreCase) >= 0
                    || x.CompanyCode.IndexOf(term, StringComparison.OrdinalIgnoreCase) >= 0)
                .Where(x => status == null || (x.IsActive ? "Active" : "Suspended") == status)
                .ToList();
            _shown = _pager.Slice(filtered);

            grid.Rows.Clear();
            if (_shown.Count > 0) grid.Rows.Add(_shown.Count);
            grid.ClearSelection();

            lblCardCount.Text = filtered.Count + " of " + _all.Count + " agencies";
            lblFooter.Text = _pager.Summary("agencies");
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
            Company x = _shown[e.RowIndex];

            using (var back = new SolidBrush(grid.Rows[e.RowIndex].Selected ? Theme.Frost : Color.White))
                g.FillRectangle(back, cell);
            using (var line = new Pen(Theme.Frost))
                g.DrawLine(line, cell.X, cell.Bottom - 1, cell.Right, cell.Bottom - 1);

            string column = grid.Columns[e.ColumnIndex].Name;
            var text = new Rectangle(cell.X + 16, cell.Y, cell.Width - 20, cell.Height);

            if (column == "agency")
            {
                Painter.DrawAvatar(g, new Rectangle(cell.X + 16, cell.Y + (cell.Height - 34) / 2, 34, 34), x.CompanyName);
                var top = new Rectangle(cell.X + 60, cell.Y + 10, cell.Width - 66, 20);
                var bottom = new Rectangle(cell.X + 60, cell.Y + 30, cell.Width - 66, 18);
                Painter.DrawText(g, x.CompanyName, F.M(10.5f), Theme.InkBlue, top, StringAlignment.Near, StringAlignment.Center);
                Painter.DrawText(g, "AGY-" + x.CompanyCode + " - " + PhoneFormats.For(x.Country).Name, F.R(8.5f), Theme.StormBlue, bottom, StringAlignment.Near, StringAlignment.Center);
            }
            else if (column == "plan")
            {
                if (string.IsNullOrEmpty(x.PlanName)) Painter.DrawText(g, "-", F.R(10.5f), Theme.StormBlue, text, StringAlignment.Near, StringAlignment.Center);
                else Painter.DrawBadge(g, cell, x.PlanName, Theme.BlueTint, Theme.Base);
            }
            else if (column == "users")
            {
                string used = x.UsersUsed.HasValue ? x.UsersUsed.Value + " of " + x.MaxUsers : "-";
                Painter.DrawText(g, used, F.R(10.5f), Theme.InkBlue, text, StringAlignment.Near, StringAlignment.Center);
            }
            else if (column == "branches")
            {
                string used = x.MaxBranches == 0 ? "Not included" : x.BranchesUsed.HasValue ? x.BranchesUsed.Value + " of " + x.MaxBranches : "-";
                Painter.DrawText(g, used, F.R(10.5f), Theme.InkBlue, text, StringAlignment.Near, StringAlignment.Center);
            }
            else if (column == "subscription")
            {
                if (string.IsNullOrEmpty(x.SubscriptionStatus))
                {
                    Painter.DrawText(g, "None", F.R(10.5f), Theme.StormBlue, text, StringAlignment.Near, StringAlignment.Center);
                }
                else
                {
                    var top = new Rectangle(cell.X + 16, cell.Y + 10, cell.Width - 22, 20);
                    var bottom = new Rectangle(cell.X + 16, cell.Y + 30, cell.Width - 22, 18);
                    Color color = x.SubscriptionStatus == "Active" ? Theme.GreenText : Theme.RedText;
                    Painter.DrawText(g, x.SubscriptionStatus, F.M(10.5f), color, top, StringAlignment.Near, StringAlignment.Center);
                    Painter.DrawText(g, x.SubscriptionEnd.HasValue ? "until " + x.SubscriptionEnd.Value.ToString("MMM d, yyyy") : "", F.R(8.5f),
                                     Theme.StormBlue, bottom, StringAlignment.Near, StringAlignment.Center);
                }
            }
            else if (column == "status")
            {
                if (x.IsActive) Painter.DrawBadge(g, cell, "Active", Theme.GreenTint, Theme.GreenText);
                else Painter.DrawBadge(g, cell, "Suspended", Theme.RedTint, Theme.RedText);
            }
            else if (column == "actions")
            {
                Rectangle view, edit, toggle;
                ActionRects(cell.Width, cell.Height, out view, out edit, out toggle);
                view.Offset(cell.Location);
                edit.Offset(cell.Location);
                toggle.Offset(cell.Location);
                Painter.DrawButton(g, view, "View", ButtonKind.Outline, false, true, F.B(9f));
                Painter.DrawButton(g, edit, "Edit", ButtonKind.Outline, false, true, F.B(9f));
                Painter.DrawButton(g, toggle, x.IsActive ? "Suspend" : "Activate", x.IsActive ? ButtonKind.Danger : ButtonKind.Primary, false, true, F.B(9f));
            }
        }

        // View, Edit, then Suspend / Activate on the right
        private static void ActionRects(int cellWidth, int cellHeight, out Rectangle view, out Rectangle edit, out Rectangle toggle)
        {
            int y = (cellHeight - 30) / 2;
            toggle = new Rectangle(cellWidth - 16 - 84, y, 84, 30);
            edit = new Rectangle(toggle.X - 8 - 52, y, 52, 30);
            view = new Rectangle(edit.X - 8 - 52, y, 52, 30);
        }

        private bool IsOver(int col, int row, int x, int y, int which)
        {
            if (col < 0 || row < 0 || row >= _shown.Count || grid.Columns[col].Name != "actions") return false;
            var cell = grid.GetCellDisplayRectangle(col, row, false);
            Rectangle view, edit, toggle;
            ActionRects(cell.Width, cell.Height, out view, out edit, out toggle);
            Rectangle r = which == 0 ? view : which == 1 ? edit : toggle;
            return r.Contains(new Point(x, y));
        }

        private bool IsOverView(int col, int row, int x, int y) { return IsOver(col, row, x, y, 0); }
        private bool IsOverEdit(int col, int row, int x, int y) { return IsOver(col, row, x, y, 1); }

        private bool HitButton(int col, int row, int x, int y)
        {
            return IsOver(col, row, x, y, 0) || IsOver(col, row, x, y, 1) || IsOver(col, row, x, y, 2);
        }

        // Suspending an agency stops everyone in it from logging in until it is activated again
        private async void Grid_CellMouseClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            if (!HitButton(e.ColumnIndex, e.RowIndex, e.X, e.Y)) return;

            Company item = _shown[e.RowIndex];

            if (IsOverView(e.ColumnIndex, e.RowIndex, e.X, e.Y))
            {
                ViewAgency(item);
                return;
            }

            if (IsOverEdit(e.ColumnIndex, e.RowIndex, e.X, e.Y))
            {
                await EditAsync(item);
                return;
            }

            if (item.IsActive)
            {
                string question = "Suspend " + item.CompanyName + "? Nobody in that agency will be able to log in until you activate it again.";
                if (MessageBox.Show(FindForm(), question, "Suspend agency", MessageBoxButtons.YesNo, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button2) != DialogResult.Yes) return;
            }

            var result = await _client.SetActiveAsync(item.CompanyId, !item.IsActive);
            if (!IsAlive) return;
            if (!result.Success)
            {
                ShowError(result.Error, item.IsActive ? "Suspend agency" : "Activate agency");
                return;
            }
            await LoadAsync();
        }

        private void ViewAgency(Company x)
        {
            string users = x.UsersUsed.HasValue ? x.UsersUsed.Value + " of " + x.MaxUsers : "Not available";
            string branches = x.MaxBranches == 0 ? "Not included in plan"
                : x.BranchesUsed.HasValue ? x.BranchesUsed.Value + " of " + x.MaxBranches : "Not available";
            string subscription = string.IsNullOrEmpty(x.SubscriptionStatus) ? "None"
                : x.SubscriptionStatus + (x.SubscriptionEnd.HasValue ? " until " + x.SubscriptionEnd.Value.ToString("MMM d, yyyy") : "");

            var fields = new List<KeyValuePair<string, string>>
            {
                new KeyValuePair<string, string>("Agency", x.CompanyName),
                new KeyValuePair<string, string>("Agency code", "AGY-" + x.CompanyCode),
                new KeyValuePair<string, string>("Country", PhoneFormats.For(x.Country).Name),
                new KeyValuePair<string, string>("Status", x.IsActive ? "Active" : "Suspended"),
                new KeyValuePair<string, string>("Plan", x.PlanName),
                new KeyValuePair<string, string>("Users", users),
                new KeyValuePair<string, string>("Branches", branches),
                new KeyValuePair<string, string>("Subscription", subscription),
                new KeyValuePair<string, string>("Database server", x.ServerName),
                new KeyValuePair<string, string>("Database name", x.DatabaseName),
                new KeyValuePair<string, string>("Created", x.CreatedAt.ToString("MMM d, yyyy"))
            };

            using (var dialog = new ViewDialog(x.CompanyName, fields))
                dialog.ShowDialog(FindForm());
        }

        private async Task EditAsync(Company item)
        {
            using (var dialog = new AgencyEditDialog(_client, item))
            {
                if (dialog.ShowDialog(FindForm()) == DialogResult.OK)
                    await LoadAsync();
            }
        }

        private async Task AddAsync()
        {
            using (var dialog = new AgencyDialog(_client))
            {
                if (dialog.ShowDialog(FindForm()) == DialogResult.OK)
                    await LoadAsync();
            }
        }

        public Task RefreshAsync() => RunAsync(LoadAsync, "Agencies");
        public void SetSearch(string text) => txtSearch.Text = text;
    }
}