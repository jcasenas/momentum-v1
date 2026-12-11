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
    // Super Admin: every published version of the terms. Select a row to read it, or publish a new version.
    // Published terms are a legal record, so they can't be edited, archived or deleted.
    public partial class PlatformTermsScreen : ScreenBase, IRefreshable
    {
        private PlatformClient _client;
        private PagerBar _pager;
        private List<TermsVersion> _versions = new List<TermsVersion>();   // newest first
        private List<TermsVersion> _shown = new List<TermsVersion>();

        public PlatformTermsScreen()
        {
            InitializeComponent();

            if (IsDesignTime) return;

            _client = new PlatformClient(App.Api);
            _pager = new PagerBar();
            lblFooter.Controls.Add(_pager);
            _pager.PageChanged += (s, e) => { ApplyFilter(); SelectFirstRow(); };

            btnAdd.Click += async (s, e) => await PublishAsync();

            grid.CellPainting += Grid_CellPainting;
            grid.SelectionChanged += (s, e) => ShowSelected();

            Load += async (s, e) => await RunAsync(LoadAsync, "Terms & Conditions");
            ApplyFilter();
        }

        private async Task LoadAsync()
        {
            int id = BeginLoad();
            var result = await _client.TermsVersionsAsync();
            if (!IsLatest(id)) return;
            if (!result.Success) ShowError(result.Error, "Terms & Conditions");
            _versions = result.Data ?? new List<TermsVersion>();

            _pager.Reset();
            ApplyFilter();
            SelectFirstRow();
        }

        private void ApplyFilter()
        {
            if (!IsUsable(grid)) return;

            _shown = _pager.Slice(_versions);

            grid.Rows.Clear();
            if (_shown.Count > 0) grid.Rows.Add(_shown.Count);
            grid.ClearSelection();

            lblCardCount.Text = _versions.Count + (_versions.Count == 1 ? " version. " : " versions. ") + "Select one to read it.";
            lblFooter.Text = _pager.Summary("versions");
        }

        private void SelectFirstRow()
        {
            if (!IsUsable(grid)) return;
            if (_shown.Count > 0) grid.Rows[0].Selected = true;
            ShowSelected();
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
            TermsVersion x = _shown[e.RowIndex];

            using (var back = new SolidBrush(grid.Rows[e.RowIndex].Selected ? Theme.Frost : Color.White))
                g.FillRectangle(back, cell);
            using (var line = new Pen(Theme.Frost))
                g.DrawLine(line, cell.X, cell.Bottom - 1, cell.Right, cell.Bottom - 1);

            string column = grid.Columns[e.ColumnIndex].Name;
            var text = new Rectangle(cell.X + 16, cell.Y, cell.Width - 20, cell.Height);

            if (column == "version")
            {
                // the newest version (first in the full list, not first on the page) is marked green
                bool newest = _versions.Count > 0 && x.Version == _versions[0].Version;
                if (newest) Painter.DrawBadge(g, cell, "v" + x.Version, Theme.GreenTint, Theme.GreenText);
                else Painter.DrawBadge(g, cell, "v" + x.Version, Theme.Frost, Theme.StormBlue);
            }
            else if (column == "title")
                Painter.DrawText(g, x.Title, F.M(10.5f), Theme.InkBlue, text, StringAlignment.Near, StringAlignment.Center);
            else if (column == "published")
                Painter.DrawText(g, DateTime.SpecifyKind(x.PublishedAt, DateTimeKind.Utc).ToLocalTime().ToString("MMM d, yyyy"),
                                 F.R(10.5f), Theme.StormBlue, text, StringAlignment.Near, StringAlignment.Center);
            else if (column == "accepted")
                Painter.DrawText(g, x.AcceptedCount + (x.AcceptedCount == 1 ? " person" : " people"), F.R(10.5f), Theme.InkBlue,
                                 text, StringAlignment.Near, StringAlignment.Center);
        }

        private void ShowSelected()
        {
            if (!IsUsable(grid)) return;
            if (grid.CurrentRow == null || !grid.CurrentRow.Selected || grid.CurrentRow.Index >= _shown.Count)
            {
                if (_shown.Count == 0)
                {
                    lblBodyCaption.Text = "";
                    txtBody.Text = "";
                }
                return;
            }

            TermsVersion x = _shown[grid.CurrentRow.Index];
            lblBodyCaption.Text = x.Title + " - version " + x.Version;
            txtBody.Text = x.Body;
            txtBody.SelectionStart = 0;
            txtBody.SelectionLength = 0;
        }

        private async Task PublishAsync()
        {
            using (var dialog = new PublishTermsDialog(_client))
            {
                if (dialog.ShowDialog(FindForm()) == DialogResult.OK)
                    await LoadAsync();
            }
        }

        public Task RefreshAsync() => RunAsync(LoadAsync, "Terms & Conditions");
    }
}