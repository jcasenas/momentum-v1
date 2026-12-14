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
    // Super Admin: how each agency's database is reached. Test a connection or replace its connection string.
    public partial class SettingsScreen : ScreenBase, IRefreshable, ISearchable
    {
        private AgencyClient _client;
        private PagerBar _pager;
        private List<CompanyDatabase> _rows = new List<CompanyDatabase>();
        private List<CompanyDatabase> _shown = new List<CompanyDatabase>();
        private readonly Dictionary<int, CompanyDatabase> _results = new Dictionary<int, CompanyDatabase>();

        public SettingsScreen()
        {
            InitializeComponent();

            chkPreview.Font = F.M(9.5f);
            chkPreview.ForeColor = Theme.InkBlue;

            if (IsDesignTime) return;

            _client = new AgencyClient(App.Api);
            _pager = new PagerBar();
            lblFooter.Controls.Add(_pager);
            _pager.PageChanged += (s, e) => ApplyFilter();

            NativeMethods.SetCue(txtSearch, "Search by agency, server or database...");

            btnTestAll.Click += async (s, e) => await RunAsync(TestAllAsync, "Settings");

            // Agency preview: a mock of what an agency Admin sees, with sample data only. It stays on for this run of the app.
            chkPreview.Checked = AgencyPreviewSetting.Enabled;
            btnPreview.Visible = chkPreview.Checked;
            chkPreview.CheckedChanged += (s, e) =>
            {
                AgencyPreviewSetting.Enabled = chkPreview.Checked;
                btnPreview.Visible = chkPreview.Checked;
            };
            btnPreview.Click += (s, e) =>
            {
                using (var preview = new AgencyPreviewForm())
                    preview.ShowDialog(FindForm());
            };
            txtSearch.TextChanged += (s, e) => { _pager.Reset(); ApplyFilter(); };

            grid.CellPainting += Grid_CellPainting;
            grid.CellMouseClick += Grid_CellMouseClick;
            grid.CellMouseMove += Grid_CellMouseMove;
            grid.CellMouseLeave += (s, e) => grid.Cursor = Cursors.Default;

            Load += async (s, e) => await RunAsync(LoadAsync, "Settings");
            ApplyFilter();
        }

        private async Task LoadAsync()
        {
            int id = BeginLoad();
            var result = await _client.ConnectionsAsync();
            if (!IsLatest(id)) return;
            if (!result.Success) ShowError(result.Error, "Settings");
            _rows = result.Data ?? new List<CompanyDatabase>();
            ApplyFilter();
        }

        private static bool Has(string text, string term) => text != null && text.IndexOf(term, StringComparison.OrdinalIgnoreCase) >= 0;

        private void ApplyFilter()
        {
            if (!IsUsable(grid)) return;
            string term = txtSearch.Text.Trim();

            var filtered = _rows
                .Where(x => term == "" || Has(x.AgencyName, term) || Has(x.AgencyCode, term) || Has(x.ServerName, term) || Has(x.DatabaseName, term))
                .ToList();
            _shown = _pager.Slice(filtered);

            grid.Rows.Clear();
            if (_shown.Count > 0) grid.Rows.Add(_shown.Count);
            grid.ClearSelection();

            lblCardCount.Text = filtered.Count + " of " + _rows.Count + " agencies";
            lblFooter.Text = _pager.Summary("agencies");
        }

        // The Test and Change buttons inside the Actions cell (relative to the cell)
        private static void ActionRects(int cellWidth, int cellHeight, out Rectangle test, out Rectangle change)
        {
            int y = (cellHeight - 30) / 2;
            change = new Rectangle(cellWidth - 16 - 76, y, 76, 30);
            test = new Rectangle(change.X - 8 - 56, y, 56, 30);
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
            CompanyDatabase x = _shown[e.RowIndex];

            using (var back = new SolidBrush(grid.Rows[e.RowIndex].Selected ? Theme.Frost : Color.White))
                g.FillRectangle(back, cell);
            using (var line = new Pen(Theme.Frost))
                g.DrawLine(line, cell.X, cell.Bottom - 1, cell.Right, cell.Bottom - 1);

            string column = grid.Columns[e.ColumnIndex].Name;
            var text = new Rectangle(cell.X + 16, cell.Y, cell.Width - 20, cell.Height);

            if (column == "agency")
            {
                Painter.DrawAvatar(g, new Rectangle(cell.X + 16, cell.Y + (cell.Height - 34) / 2, 34, 34), x.AgencyName);
                var top = new Rectangle(cell.X + 60, cell.Y + 12, cell.Width - 66, 20);
                var bottom = new Rectangle(cell.X + 60, cell.Y + 32, cell.Width - 66, 18);
                Painter.DrawText(g, x.AgencyName, F.M(10.5f), Theme.InkBlue, top, StringAlignment.Near, StringAlignment.Center);
                Painter.DrawText(g, "AGY-" + x.AgencyCode, F.R(8.5f), Theme.StormBlue, bottom, StringAlignment.Near, StringAlignment.Center);
            }
            else if (column == "server")
                Painter.DrawText(g, x.ServerName, F.R(10f), Theme.StormBlue, text, StringAlignment.Near, StringAlignment.Center);
            else if (column == "database")
                Painter.DrawText(g, x.DatabaseName, F.R(10.5f), Theme.InkBlue, text, StringAlignment.Near, StringAlignment.Center);
            else if (column == "source")
            {
                if (x.Source == "Settings file") Painter.DrawBadge(g, cell, x.Source, Theme.BlueTint, Theme.Base);
                else if (x.Source == "Saved in Master") Painter.DrawBadge(g, cell, x.Source, Theme.GreenTint, Theme.GreenText);
                else if (x.Source == "Shared template") Painter.DrawBadge(g, cell, x.Source, Theme.Frost, Theme.StormBlue);
                else Painter.DrawBadge(g, cell, x.Source, Theme.RedTint, Theme.RedText);
            }
            else if (column == "result")
            {
                CompanyDatabase r;
                var top = new Rectangle(cell.X + 16, cell.Y + 12, cell.Width - 22, 20);
                var bottom = new Rectangle(cell.X + 16, cell.Y + 32, cell.Width - 22, 18);
                if (_results.TryGetValue(x.CompanyId, out r))
                {
                    Painter.DrawText(g, r.IsConnected ? "Connected" : "Failed", F.M(10.5f), r.IsConnected ? Theme.GreenText : Theme.RedText, top, StringAlignment.Near, StringAlignment.Center);
                    Painter.DrawText(g, r.Message ?? "", F.R(8.5f), Theme.StormBlue, bottom, StringAlignment.Near, StringAlignment.Center);
                }
                else
                {
                    Painter.DrawText(g, "Not tested", F.R(10.5f), Theme.StormBlue, text, StringAlignment.Near, StringAlignment.Center);
                }
            }
            else if (column == "actions")
            {
                Rectangle test, change;
                ActionRects(cell.Width, cell.Height, out test, out change);
                test.Offset(cell.Location);
                change.Offset(cell.Location);
                Painter.DrawButton(g, test, "Test", ButtonKind.Outline, false, true, F.B(9f));
                Painter.DrawButton(g, change, "Change", ButtonKind.Outline, false, true, F.B(9f));
            }
        }

        private enum ActionKind { None, Test, Change }

        private ActionKind HitTestAction(int col, int row, int x, int y)
        {
            if (col < 0 || row < 0 || row >= _shown.Count || grid.Columns[col].Name != "actions") return ActionKind.None;

            var cell = grid.GetCellDisplayRectangle(col, row, false);
            Rectangle test, change;
            ActionRects(cell.Width, cell.Height, out test, out change);

            var point = new Point(x, y);
            if (test.Contains(point)) return ActionKind.Test;
            if (change.Contains(point)) return ActionKind.Change;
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

            CompanyDatabase row = _shown[e.RowIndex];
            if (action == ActionKind.Test) await RunAsync(() => TestOneAsync(row), "Settings");
            else await RunAsync(() => ChangeAsync(row), "Settings");
        }

        private async Task TestOneAsync(CompanyDatabase row)
        {
            var result = await _client.TestAsync(row.CompanyId);
            if (!IsAlive) return;

            _results[row.CompanyId] = result.Success && result.Data != null
                ? result.Data
                : new CompanyDatabase { IsConnected = false, Message = result.Error };
            if (IsUsable(grid)) grid.Invalidate();
        }

        // Tests every agency (not just the page on screen), one after the other
        private async Task TestAllAsync()
        {
            btnTestAll.Enabled = false;
            try
            {
                foreach (CompanyDatabase row in _rows.ToList())
                {
                    await TestOneAsync(row);
                    if (!IsAlive) return;
                }
            }
            finally
            {
                if (IsAlive) btnTestAll.Enabled = true;
            }
        }

        private async Task ChangeAsync(CompanyDatabase row)
        {
            using (var dialog = new ConnectionDialog(_client, row))
            {
                if (dialog.ShowDialog(FindForm()) != DialogResult.OK) return;
            }

            _results.Remove(row.CompanyId);
            await LoadAsync();
            if (!IsAlive) return;
            await TestOneAsync(row);
        }

        public Task RefreshAsync() => RunAsync(LoadAsync, "Settings");
        public void SetSearch(string text) => txtSearch.Text = text;
    }
}