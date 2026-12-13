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
    public partial class PromotionsScreen : ScreenBase, ISearchable
    {
        private static readonly string[] StatusFilter = { "All promotions", "Active", "Inactive", "Archived" };

        private PromotionClient _client;
        private AgreementClient _agreements;
        private List<Promotion> _all = new List<Promotion>();
        private List<Promotion> _shown = new List<Promotion>();

        public PromotionsScreen()
        {
            InitializeComponent();

            if (IsDesignTime) return;

            _client = new PromotionClient(App.Api);
            _agreements = new AgreementClient(App.Api);

            NativeMethods.SetCue(txtSearch, "Search by promotion name...");
            cboStatus.Items.AddRange(StatusFilter);
            cboStatus.SelectedIndex = 0;

            btnAdd.Click += async (s, e) => await OpenDialogAsync(null);
            txtSearch.TextChanged += (s, e) => ApplyFilter();
            cboStatus.SelectedIndexChanged += (s, e) => ApplyFilter();

            grid.CellPainting += Grid_CellPainting;
            grid.CellMouseClick += Grid_CellMouseClick;
            grid.CellMouseMove += Grid_CellMouseMove;
            grid.CellMouseLeave += (s, e) => grid.Cursor = Cursors.Default;

            BuildGrid();
            Load += async (s, e) => await RunAsync(LoadAsync, "Promotions");
        }

        private void BuildGrid()
        {
            grid.Rows.Clear();
            grid.Columns.Clear();

            AddColumn("name", "Name", 28);
            AddColumn("percent", "% off", 9);
            AddColumn("start", "Start date", 14);
            AddColumn("end", "End date", 14);
            AddColumn("tier", "Tier", 14);
            AddColumn("active", "Active", 15);

            grid.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "actions",
                HeaderText = "Actions",
                SortMode = DataGridViewColumnSortMode.NotSortable,
                AutoSizeMode = DataGridViewAutoSizeColumnMode.None,
                Width = 170
            });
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

        private async Task LoadAsync()
        {
            var result = await _client.ListAsync(false, true);
            if (!IsAlive) return;
            if (!result.Success) ShowError(result.Error, "Promotions");

            _all = result.Data ?? new List<Promotion>();
            ApplyFilter();
        }

        private void ApplyFilter()
        {
            if (!IsUsable(grid)) return;
            string term = txtSearch.Text.Trim();
            string status = cboStatus.SelectedIndex > 0 ? cboStatus.SelectedItem as string : null;

            _shown = _all
                .Where(x => term == "" || x.Name.IndexOf(term, StringComparison.OrdinalIgnoreCase) >= 0)
                .Where(x => status == "Archived" ? x.IsArchived : !x.IsArchived && (status == null || (x.IsActive ? "Active" : "Inactive") == status))
                .ToList();

            grid.Rows.Clear();
            if (_shown.Count > 0) grid.Rows.Add(_shown.Count);
            grid.ClearSelection();

            int active = _all.Count(x => x.IsActive && !x.IsArchived);
            lblCardCount.Text = active + " active promotions";
            lblFooter.Text = "Showing " + _shown.Count + " promotions";
        }

        private static void ActionRects(int cellWidth, int cellHeight, out Rectangle edit, out Rectangle delete)
        {
            int y = (cellHeight - 30) / 2;
            delete = new Rectangle(cellWidth - 16 - 70, y, 70, 30);
            edit = new Rectangle(delete.X - 8 - 56, y, 56, 30);
        }

        private static Rectangle ToggleRect(int cellHeight)
        {
            return new Rectangle(16, (cellHeight - 22) / 2, 40, 22);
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
            Promotion item = _shown[e.RowIndex];

            using (var back = new SolidBrush(grid.Rows[e.RowIndex].Selected ? Theme.Frost : Color.White))
                g.FillRectangle(back, cell);
            using (var line = new Pen(Theme.Frost))
                g.DrawLine(line, cell.X, cell.Bottom - 1, cell.Right, cell.Bottom - 1);

            string column = grid.Columns[e.ColumnIndex].Name;
            var text = new Rectangle(cell.X + 16, cell.Y, cell.Width - 20, cell.Height);

            if (column == "name")
            {
                Painter.DrawTile(g, new Rectangle(cell.X + 16, cell.Y + (cell.Height - 34) / 2, 34, 34), "%");
                var top = new Rectangle(cell.X + 60, cell.Y + 10, cell.Width - 66, 20);
                var bottom = new Rectangle(cell.X + 60, cell.Y + 30, cell.Width - 66, 18);
                Painter.DrawText(g, item.Name, F.M(10.5f), item.IsActive && !item.IsArchived ? Theme.InkBlue : Theme.StormBlue, top, StringAlignment.Near, StringAlignment.Center);
                Painter.DrawText(g, "PROMO-" + item.PromotionId.ToString("000"), F.R(8.5f), Theme.StormBlue, bottom, StringAlignment.Near, StringAlignment.Center);
            }
            else if (column == "percent")
            {
                Painter.DrawText(g, item.PercentOff.ToString("0.##") + "%", F.B(10.5f), Theme.Base, text, StringAlignment.Near, StringAlignment.Center);
            }
            else if (column == "start")
            {
                Painter.DrawText(g, item.StartDate.ToString("MMM d, yyyy"), F.R(10.5f), Theme.StormBlue, text, StringAlignment.Near, StringAlignment.Center);
            }
            else if (column == "end")
            {
                Painter.DrawText(g, item.EndDate.ToString("MMM d, yyyy"), F.R(10.5f), Theme.StormBlue, text, StringAlignment.Near, StringAlignment.Center);
            }
            else if (column == "tier")
            {
                if (string.IsNullOrEmpty(item.TierName)) Painter.DrawBadge(g, cell, "All tiers", Theme.Frost, Theme.StormBlue);
                else Painter.DrawBadge(g, cell, item.TierName, Theme.BlueTint, Theme.Base);
            }
            else if (column == "active")
            {
                if (item.IsArchived)
                {
                    Painter.DrawBadge(g, cell, "Archived", Theme.Frost, Theme.StormBlue);
                }
                else
                {
                    Rectangle toggle = ToggleRect(cell.Height);
                    toggle.Offset(cell.Location);
                    Painter.DrawToggle(g, toggle, item.IsActive);
                    var label = new Rectangle(toggle.Right + 8, cell.Y, cell.Width - 70, cell.Height);
                    Painter.DrawText(g, item.IsActive ? "Active" : "Inactive", F.R(9f), Theme.StormBlue, label, StringAlignment.Near, StringAlignment.Center);
                }
            }
            else if (column == "actions")
            {
                Rectangle edit, delete;
                ActionRects(cell.Width, cell.Height, out edit, out delete);
                edit.Offset(cell.Location);
                delete.Offset(cell.Location);
                // an archived promotion can only be restored; it is not edited
                if (!item.IsArchived) Painter.DrawButton(g, edit, "Edit", ButtonKind.Outline, false, true, F.B(9f));
                Painter.DrawButton(g, delete, item.IsArchived ? "Restore" : "Archive", item.IsArchived ? ButtonKind.Primary : ButtonKind.Outline, false, true, F.B(9f));
            }
        }

        private bool IsOverToggle(int col, int row, int x, int y)
        {
            if (col < 0 || row < 0 || row >= _shown.Count || grid.Columns[col].Name != "active" || _shown[row].IsArchived) return false;
            var cell = grid.GetCellDisplayRectangle(col, row, false);
            return ToggleRect(cell.Height).Contains(new Point(x, y));
        }

        private bool IsOverAction(int col, int row, int x, int y, out bool isEdit)
        {
            isEdit = false;
            if (col < 0 || row < 0 || row >= _shown.Count || grid.Columns[col].Name != "actions") return false;
            var cell = grid.GetCellDisplayRectangle(col, row, false);
            Rectangle edit, delete;
            ActionRects(cell.Width, cell.Height, out edit, out delete);
            var point = new Point(x, y);
            if (edit.Contains(point) && !_shown[row].IsArchived) { isEdit = true; return true; }
            if (delete.Contains(point)) return true;
            return false;
        }

        private void Grid_CellMouseMove(object sender, DataGridViewCellMouseEventArgs e)
        {
            bool overToggle = IsOverToggle(e.ColumnIndex, e.RowIndex, e.X, e.Y);
            bool overAction = IsOverAction(e.ColumnIndex, e.RowIndex, e.X, e.Y, out _);
            grid.Cursor = (overToggle || overAction) ? Cursors.Hand : Cursors.Default;
        }

        private async void Grid_CellMouseClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            if (e.RowIndex < 0 || e.RowIndex >= _shown.Count) return;

            string column = grid.Columns[e.ColumnIndex].Name;
            Promotion item = _shown[e.RowIndex];

            if (column == "active" && IsOverToggle(e.ColumnIndex, e.RowIndex, e.X, e.Y))
            {
                var result = await _client.SetActiveAsync(item.PromotionId, !item.IsActive);
                if (!IsAlive) return;
                if (!result.Success) ShowError(result.Error, "Promotions");
                await LoadAsync();
            }
            else if (column == "actions" && IsOverAction(e.ColumnIndex, e.RowIndex, e.X, e.Y, out bool isEdit))
            {
                if (isEdit) await OpenDialogAsync(item);
                else await ArchiveAsync(item);
            }
        }

        private async Task OpenDialogAsync(Promotion existing)
        {
            using (var dialog = new PromotionDialog(_client, _agreements, existing))
            {
                if (dialog.ShowDialog(FindForm()) == DialogResult.OK)
                    await LoadAsync();
            }
        }

        // Promotions are never deleted. Archive switches it off and hides it from the retainer list; Restore brings it back (still switched off).
        private async Task ArchiveAsync(Promotion item)
        {
            bool archive = !item.IsArchived;
            if (archive)
            {
                string question = "Archive \"" + item.Name + "\"? It is switched off and no longer offered. You can restore it later.";
                if (MessageBox.Show(question, "Archive promotion", MessageBoxButtons.YesNo) != DialogResult.Yes)
                    return;
            }

            var result = await _client.ArchiveAsync(item.PromotionId, archive);
            if (!IsAlive) return;
            if (!result.Success)
            {
                ShowError(result.Error, archive ? "Archive promotion" : "Restore promotion");
                return;
            }

            await LoadAsync();
        }

        public void SetSearch(string text) => txtSearch.Text = text;
    }
}