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
    // Branch management for the agency Admin (shown as a tab in Settings)
    public partial class AgencySettingsScreen : ScreenBase, IRefreshable
    {
        private class RowAction
        {
            public string Id;
            public string Label;
            public ButtonKind Kind;
            public int Width;
        }

        private BranchClient _client;
        private List<Branch> _branches = new List<Branch>();

        public AgencySettingsScreen()
        {
            InitializeComponent();

            if (IsDesignTime) return;

            _client = new BranchClient(App.Api);

            btnAdd.Click += async (s, e) => await RunAsync(() => OpenDialogAsync(null), "Settings");
            grid.CellPainting += Grid_CellPainting;
            grid.CellMouseClick += Grid_CellMouseClick;
            grid.CellMouseMove += (s, e) => grid.Cursor = HitTest(e.ColumnIndex, e.RowIndex, e.X, e.Y) != null ? Cursors.Hand : Cursors.Default;
            grid.CellMouseLeave += (s, e) => grid.Cursor = Cursors.Default;

            Load += async (s, e) => await RunAsync(LoadAsync, "Settings");
        }

        // Inside the Settings tabs the page title comes from the tab screen, so only the Add button stays up here
        public void EmbedInTabs()
        {
            lblEyebrow.Visible = false;
            lblTitle.Visible = false;
            lblSubtitle.Text = "Add and manage the branches of your agency.";
            lblSubtitle.Location = new Point(24, 30);
            headerPanel.Height = 76;
            btnAdd.Top = 16;
        }

        public Task RefreshAsync()
        {
            return RunAsync(LoadAsync, "Settings");
        }

        // Delete is only offered for a branch nobody is in. The API checks again.
        private static List<RowAction> ActionsFor(Branch x)
        {
            var list = new List<RowAction>();
            list.Add(new RowAction { Id = "Edit", Label = "Edit", Kind = ButtonKind.Outline, Width = 56 });
            if (x.IsActive) list.Add(new RowAction { Id = "Toggle", Label = "Deactivate", Kind = ButtonKind.Outline, Width = 100 });
            else list.Add(new RowAction { Id = "Toggle", Label = "Activate", Kind = ButtonKind.Primary, Width = 86 });
            if (x.UserCount == 0 && x.CustomerCount == 0) list.Add(new RowAction { Id = "Delete", Label = "Delete", Kind = ButtonKind.Danger, Width = 70 });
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

        private RowAction HitTest(int col, int row, int x, int y)
        {
            if (col < 0 || row < 0 || row >= _branches.Count || grid.Columns[col].Name != "actions") return null;

            var cell = grid.GetCellDisplayRectangle(col, row, false);
            List<RowAction> actions = ActionsFor(_branches[row]);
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

            if (e.RowIndex >= _branches.Count) return;
            Branch x = _branches[e.RowIndex];

            using (var back = new SolidBrush(grid.Rows[e.RowIndex].Selected ? Theme.Frost : Color.White))
                g.FillRectangle(back, cell);
            using (var line = new Pen(Theme.Frost))
                g.DrawLine(line, cell.X, cell.Bottom - 1, cell.Right, cell.Bottom - 1);

            string column = grid.Columns[e.ColumnIndex].Name;
            var text = new Rectangle(cell.X + 16, cell.Y, cell.Width - 20, cell.Height);

            if (column == "branch")
            {
                Painter.DrawAvatar(g, new Rectangle(cell.X + 16, cell.Y + (cell.Height - 34) / 2, 34, 34), x.Name);
                var top = new Rectangle(cell.X + 60, cell.Y + 10, cell.Width - 66, 20);
                var bottom = new Rectangle(cell.X + 60, cell.Y + 30, cell.Width - 66, 18);
                Painter.DrawText(g, x.Name, F.M(10.5f), x.IsActive ? Theme.InkBlue : Theme.StormBlue, top, StringAlignment.Near, StringAlignment.Center);
                Painter.DrawText(g, string.IsNullOrEmpty(x.Location) ? "No location" : x.Location, F.R(8.5f), Theme.StormBlue, bottom, StringAlignment.Near, StringAlignment.Center);
            }
            else if (column == "users")
                Painter.DrawText(g, x.UserCount.ToString(), F.R(10.5f), Theme.InkBlue, text, StringAlignment.Near, StringAlignment.Center);
            else if (column == "customers")
                Painter.DrawText(g, x.CustomerCount.ToString(), F.R(10.5f), Theme.InkBlue, text, StringAlignment.Near, StringAlignment.Center);
            else if (column == "status")
            {
                if (x.IsActive) Painter.DrawBadge(g, cell, "Active", Theme.GreenTint, Theme.GreenText);
                else Painter.DrawBadge(g, cell, "Inactive", Theme.Frost, Theme.StormBlue);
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

            Branch item = _branches[e.RowIndex];
            if (action.Id == "Edit") await RunAsync(() => OpenDialogAsync(item), "Branch");
            else if (action.Id == "Toggle") await RunAsync(() => ToggleAsync(item), "Branch");
            else await RunAsync(() => DeleteAsync(item), "Delete branch");
        }

        private async Task LoadAsync()
        {
            int id = BeginLoad();
            var result = await _client.ListAllAsync();
            if (!IsLatest(id)) return;

            if (!result.Success) ShowError(result.Error, "Settings");
            _branches = result.Data ?? new List<Branch>();

            if (!IsUsable(grid)) return;
            grid.Rows.Clear();
            if (_branches.Count > 0) grid.Rows.Add(_branches.Count);
            grid.ClearSelection();

            lblCardCount.Text = _branches.Count(b => b.IsActive) + " active of " + _branches.Count + " branches";
            lblFooter.Text = "A branch with users or customers can't be deactivated or deleted: move them to another branch first. "
                           + "After adding your first branch or removing your last, log out and back in so the Branch menu updates.";
        }

        private async Task OpenDialogAsync(Branch existing)
        {
            using (var dialog = new BranchDialog(_client, existing))
            {
                if (dialog.ShowDialog(FindForm()) == DialogResult.OK)
                    await LoadAsync();
            }
        }

        private async Task ToggleAsync(Branch item)
        {
            if (item.IsActive)
            {
                if (MessageBox.Show(FindForm(), "Deactivate " + item.Name + "? It will disappear from the branch lists.", "Deactivate branch", MessageBoxButtons.YesNo) != DialogResult.Yes)
                    return;
            }

            var changed = new Branch { BranchId = item.BranchId, Name = item.Name, Location = item.Location, IsActive = !item.IsActive };
            var result = await _client.UpdateAsync(changed);
            if (!IsAlive) return;
            if (!result.Success)
            {
                ShowError(result.Error, "Branch");
                return;
            }
            await LoadAsync();
        }

        private async Task DeleteAsync(Branch item)
        {
            if (MessageBox.Show(FindForm(), "Delete " + item.Name + "? This cannot be undone.", "Delete branch", MessageBoxButtons.YesNo, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button2) != DialogResult.Yes)
                return;

            var result = await _client.DeleteAsync(item.BranchId);
            if (!IsAlive) return;
            if (!result.Success)
            {
                ShowError(result.Error, "Delete branch");
                return;
            }
            await LoadAsync();
        }
    }
}