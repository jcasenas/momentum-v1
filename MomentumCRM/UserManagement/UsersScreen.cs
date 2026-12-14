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
    public partial class UsersScreen : ScreenBase, ISearchable
    {
        private static readonly string[] RoleFilter = { "All roles", "Admin", "Manager", "Staff" };
        private static readonly string[] StatusFilter = { "All statuses", "Active", "Inactive", "Archived" };

        private UserClient _client;
        private PagerBar _pager;
        private List<Employee> _all = new List<Employee>();
        private List<Employee> _shown = new List<Employee>();

        public UsersScreen()
        {
            InitializeComponent();

            if (IsDesignTime) return;

            _client = new UserClient(App.Api);
            _pager = new PagerBar();
            lblFooter.Controls.Add(_pager);
            _pager.PageChanged += (s, e) => ApplyFilter();

            NativeMethods.SetCue(txtSearch, "Search by name, username or email...");
            cboRole.Items.AddRange(RoleFilter);
            cboRole.SelectedIndex = 0;
            cboStatus.Items.AddRange(StatusFilter);
            cboStatus.SelectedIndex = 0;

            // Only show branch column if branching is enabled
            if (!App.Session.BranchingEnabled)
                grid.Columns["branch"].Visible = false;

            btnAdd.Click += async (s, e) => await OpenDialogAsync(null);
            txtSearch.TextChanged += (s, e) => { _pager.Reset(); ApplyFilter(); };
            cboRole.SelectedIndexChanged += (s, e) => { _pager.Reset(); ApplyFilter(); };
            cboStatus.SelectedIndexChanged += (s, e) => { _pager.Reset(); ApplyFilter(); };

            grid.CellPainting += Grid_CellPainting;
            grid.CellMouseClick += Grid_CellMouseClick;
            grid.CellMouseMove += Grid_CellMouseMove;
            grid.CellMouseLeave += (s, e) => grid.Cursor = Cursors.Default;

            Load += async (s, e) => await RunAsync(LoadAsync, "Users");
        }

        private async Task LoadAsync()
        {
            var result = await _client.ListAsync(true);
            if (!IsAlive) return;
            if (!result.Success) ShowError(result.Error, "Users");

            _all = result.Data ?? new List<Employee>();
            ApplyFilter();
        }

        private void ApplyFilter()
        {
            if (!IsUsable(grid)) return;
            string term = txtSearch.Text.Trim();
            string role = cboRole.SelectedIndex > 0 ? cboRole.SelectedItem as string : null;
            string status = cboStatus.SelectedIndex > 0 ? cboStatus.SelectedItem as string : null;

            var filtered = _all
                .Where(x => term == ""
                    || x.FullName.IndexOf(term, StringComparison.OrdinalIgnoreCase) >= 0
                    || x.Username.IndexOf(term, StringComparison.OrdinalIgnoreCase) >= 0
                    || (x.Email ?? "").IndexOf(term, StringComparison.OrdinalIgnoreCase) >= 0)
                .Where(x => role == null || x.Role.ToString() == role)
                .Where(x => status == "Archived" ? x.IsArchived
                          : (!x.IsArchived && (status == null || (x.IsActive ? "Active" : "Inactive") == status)))
                .ToList();
            int total = _all.Count(x => status == "Archived" ? x.IsArchived : !x.IsArchived);
            _shown = _pager.Slice(filtered);

            grid.Rows.Clear();
            if (_shown.Count > 0) grid.Rows.Add(_shown.Count);
            grid.ClearSelection();

            lblCardCount.Text = filtered.Count + " of " + total + " users";
            lblFooter.Text = _pager.Summary("users");
        }

        private static void ActionRects(int cellWidth, int cellHeight, out Rectangle edit, out Rectangle password, out Rectangle delete)
        {
            int y = (cellHeight - 30) / 2;
            delete = new Rectangle(cellWidth - 16 - 70, y, 70, 30);
            password = new Rectangle(delete.X - 8 - 84, y, 84, 30);
            edit = new Rectangle(password.X - 8 - 56, y, 56, 30);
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
            Employee item = _shown[e.RowIndex];

            using (var back = new SolidBrush(grid.Rows[e.RowIndex].Selected ? Theme.Frost : Color.White))
                g.FillRectangle(back, cell);
            using (var line = new Pen(Theme.Frost))
                g.DrawLine(line, cell.X, cell.Bottom - 1, cell.Right, cell.Bottom - 1);

            string column = grid.Columns[e.ColumnIndex].Name;
            var text = new Rectangle(cell.X + 16, cell.Y, cell.Width - 20, cell.Height);

            if (column == "name")
            {
                Painter.DrawAvatar(g, new Rectangle(cell.X + 16, cell.Y + (cell.Height - 34) / 2, 34, 34), item.FullName);
                var top = new Rectangle(cell.X + 60, cell.Y + 10, cell.Width - 66, 20);
                var bottom = new Rectangle(cell.X + 60, cell.Y + 30, cell.Width - 66, 18);
                Painter.DrawText(g, item.FullName, F.M(10.5f), item.IsActive && !item.IsArchived ? Theme.InkBlue : Theme.StormBlue, top, StringAlignment.Near, StringAlignment.Center);
                Painter.DrawText(g, item.Username, F.R(8.5f), Theme.StormBlue, bottom, StringAlignment.Near, StringAlignment.Center);
            }
            else if (column == "email" || column == "mobile")
            {
                string value = column == "email" ? item.Email : item.MobileNumber;
                bool none = string.IsNullOrEmpty(value);
                Painter.DrawText(g, none ? "-" : value, F.R(10f), none ? Theme.StormBlue : Theme.InkBlue,
                                 text, StringAlignment.Near, StringAlignment.Center);
            }
            else if (column == "role")
            {
                if (item.Role == Role.Admin) Painter.DrawBadge(g, cell, "Admin", Theme.BlueTint, Theme.Base);
                else if (item.Role == Role.Manager) Painter.DrawBadge(g, cell, "Manager", Theme.GreenTint, Theme.GreenText);
                else Painter.DrawBadge(g, cell, "Staff", Theme.Frost, Theme.StormBlue);
            }
            else if (column == "staffType")
            {
                bool none = !item.StaffType.HasValue;
                Painter.DrawText(g, none ? "-" : TextUtil.Humanize(item.StaffType.ToString()), F.R(10.5f), none ? Theme.StormBlue : Theme.InkBlue,
                                 text, StringAlignment.Near, StringAlignment.Center);
            }
            else if (column == "branch")
            {
                Painter.DrawText(g, string.IsNullOrEmpty(item.BranchName) ? "-" : item.BranchName, F.R(10.5f), Theme.InkBlue,
                                 text, StringAlignment.Near, StringAlignment.Center);
            }
            else if (column == "status")
            {
                string label = item.IsArchived ? "Archived" : item.IsActive ? "Active" : "Inactive";
                Color back, fore;
                if (item.IsArchived) { back = Theme.Frost; fore = Theme.StormBlue; }
                else Painter.SimpleStatusColors(label, out back, out fore);
                Painter.DrawBadge(g, cell, label, back, fore);
            }
            else if (column == "actions")
            {
                Rectangle edit, password, delete;
                ActionRects(cell.Width, cell.Height, out edit, out password, out delete);
                edit.Offset(cell.Location);
                password.Offset(cell.Location);
                delete.Offset(cell.Location);
                if (item.IsArchived)
                {
                    // an archived user can only be restored
                    Painter.DrawButton(g, delete, "Restore", ButtonKind.Outline, false, true, F.B(9f));
                }
                else
                {
                    Painter.DrawButton(g, edit, "Edit", ButtonKind.Outline, false, true, F.B(9f));
                    Painter.DrawButton(g, password, "Password", ButtonKind.Outline, false, true, F.B(9f));
                    Painter.DrawButton(g, delete, "Archive", ButtonKind.Danger, false, true, F.B(9f));
                }
            }
        }

        private bool IsOverEdit(int col, int row, int x, int y)
        {
            if (col < 0 || row < 0 || row >= _shown.Count || grid.Columns[col].Name != "actions" || _shown[row].IsArchived) return false;
            var cell = grid.GetCellDisplayRectangle(col, row, false);
            Rectangle edit, password, delete;
            ActionRects(cell.Width, cell.Height, out edit, out password, out delete);
            return edit.Contains(new Point(x, y));
        }

        private bool IsOverPassword(int col, int row, int x, int y)
        {
            if (col < 0 || row < 0 || row >= _shown.Count || grid.Columns[col].Name != "actions" || _shown[row].IsArchived) return false;
            var cell = grid.GetCellDisplayRectangle(col, row, false);
            Rectangle edit, password, delete;
            ActionRects(cell.Width, cell.Height, out edit, out password, out delete);
            return password.Contains(new Point(x, y));
        }

        private bool IsOverArchive(int col, int row, int x, int y)
        {
            if (col < 0 || row < 0 || row >= _shown.Count || grid.Columns[col].Name != "actions") return false;
            var cell = grid.GetCellDisplayRectangle(col, row, false);
            Rectangle edit, password, delete;
            ActionRects(cell.Width, cell.Height, out edit, out password, out delete);
            return delete.Contains(new Point(x, y));
        }

        private void Grid_CellMouseMove(object sender, DataGridViewCellMouseEventArgs e)
        {
            bool overEdit = IsOverEdit(e.ColumnIndex, e.RowIndex, e.X, e.Y);
            bool overPassword = IsOverPassword(e.ColumnIndex, e.RowIndex, e.X, e.Y);
            bool overDelete = IsOverArchive(e.ColumnIndex, e.RowIndex, e.X, e.Y);
            grid.Cursor = (overEdit || overPassword || overDelete) ? Cursors.Hand : Cursors.Default;
        }

        private async void Grid_CellMouseClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            if (e.RowIndex < 0 || e.RowIndex >= _shown.Count) return;
            if (grid.Columns[e.ColumnIndex].Name != "actions") return;

            Employee item = _shown[e.RowIndex];

            if (IsOverEdit(e.ColumnIndex, e.RowIndex, e.X, e.Y))
                await OpenDialogAsync(item);
            else if (IsOverPassword(e.ColumnIndex, e.RowIndex, e.X, e.Y))
                await ResetPasswordAsync(item);
            else if (IsOverArchive(e.ColumnIndex, e.RowIndex, e.X, e.Y))
                await ArchiveAsync(item);
        }

        private async Task OpenDialogAsync(Employee existing)
        {
            using (var dialog = new UserDialog(_client, existing))
            {
                if (dialog.ShowDialog(FindForm()) == DialogResult.OK)
                    await LoadAsync();
            }
        }

        private async Task ResetPasswordAsync(Employee item)
        {
            using (var dialog = new PasswordDialog(_client, item))
            {
                if (dialog.ShowDialog(FindForm()) == DialogResult.OK)
                    MessageBox.Show("The password was changed.", "Users");
            }
        }

        // Archive is the soft delete: the user can no longer sign in, but their history stays and they can be restored
        private async Task ArchiveAsync(Employee item)
        {
            bool archiving = !item.IsArchived;
            string question = archiving
                ? "Archive \"" + item.FullName + "\"?\n\nThey can no longer sign in. Their customers, interactions and other history stay on record. You can restore them later."
                : "Restore \"" + item.FullName + "\"?\n\nThey stay Inactive until you set them Active in Edit.";
            if (MessageBox.Show(question, archiving ? "Archive user" : "Restore user", MessageBoxButtons.YesNo) != DialogResult.Yes)
                return;

            var result = await _client.ArchiveAsync(item.EmployeeId, archiving);
            if (!IsAlive) return;
            if (!result.Success)
            {
                ShowError(result.Error, archiving ? "Archive user" : "Restore user");
                return;
            }

            await LoadAsync();
        }

        public void SetSearch(string text) => txtSearch.Text = text;
    }
}