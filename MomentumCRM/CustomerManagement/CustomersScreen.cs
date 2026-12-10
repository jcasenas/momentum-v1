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
    public partial class CustomersScreen : ScreenBase, IRefreshable, ISearchable, IPresetScreen
    {
        private static readonly string[] StatusFilter = { "All statuses", "Prospect", "Active", "Paused", "Churned", "Archived" };

        private CustomerClient _client;
        private PagerBar _pager;
        private List<Customer> _allCustomers = new List<Customer>();
        private List<Customer> _archived;   // loaded when the Archived filter is first chosen
        private List<Customer> _shown = new List<Customer>();
        private string _presetStatus;   // sent by the Dashboard, applied when the page loads

        public CustomersScreen()
        {
            InitializeComponent();

            if (IsDesignTime) return;

            _client = new CustomerClient(App.Api);
            _pager = new PagerBar();
            lblFooter.Controls.Add(_pager);
            _pager.PageChanged += (s, e) => ApplyFilter();
            btnAdd.Visible = CanModify;

            NativeMethods.SetCue(txtSearch, "Search by name, email or mobile number...");
            cboStatus.Items.AddRange(StatusFilter);
            cboStatus.SelectedIndex = 0;

            btnAdd.Click += async (s, e) => await OpenDialogAsync(null);
            txtSearch.TextChanged += (s, e) => { _pager.Reset(); ApplyFilter(); };
            cboStatus.SelectedIndexChanged += async (s, e) => await RunAsync(async () =>
            {
                _pager.Reset();
                if (IsArchivedView && _archived == null) await LoadArchivedAsync();
                ApplyFilter();
            }, "Customers");

            grid.CellPainting += Grid_CellPainting;
            grid.CellMouseClick += Grid_CellMouseClick;
            grid.CellMouseMove += Grid_CellMouseMove;
            grid.CellMouseLeave += (s, e) => grid.Cursor = Cursors.Default;

            Load += async (s, e) => { UsePreset(); await RunAsync(LoadAllAsync, "Customers"); };
            ApplyFilter();
        }

        private async Task LoadAllAsync()
        {
            int id = BeginLoad();
            var result = await _client.ListAsync(App.BranchId);
            if (!IsLatest(id)) return;
            if (!result.Success)
            {
                ShowError(result.Error, "Customers");
                return;
            }
            _allCustomers = result.Data ?? new List<Customer>();
            ApplyFilter();
        }

        // The "Archived" status filter switches the list to archived customers
        private bool IsArchivedView { get { return (cboStatus.SelectedItem as string) == "Archived"; } }

        private async Task LoadArchivedAsync()
        {
            var result = await _client.ListAsync(App.BranchId, true);
            if (!IsAlive) return;
            if (!result.Success) ShowError(result.Error, "Customers");
            _archived = result.Data ?? new List<Customer>();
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
            var source = archivedView ? (_archived ?? new List<Customer>()) : _allCustomers;
            string term = txtSearch.Text.Trim();
            string status = cboStatus.SelectedIndex > 0 && !archivedView ? cboStatus.SelectedItem as string : null;

            var filtered = source
                .Where(x => term == ""
                    || x.Name.IndexOf(term, StringComparison.OrdinalIgnoreCase) >= 0
                    || (x.Email != null && x.Email.IndexOf(term, StringComparison.OrdinalIgnoreCase) >= 0)
                    || (x.MobileNumber != null && x.MobileNumber.IndexOf(term, StringComparison.OrdinalIgnoreCase) >= 0))
                .Where(x => status == null || x.Status.ToString() == status)
                .ToList();
            _shown = _pager.Slice(filtered);

            grid.Rows.Clear();
            if (_shown.Count > 0) grid.Rows.Add(_shown.Count);
            grid.ClearSelection();

            lblCardCount.Text = filtered.Count + " of " + source.Count + (archivedView ? " archived customers" : " customers");
            lblFooter.Text = _pager.Summary("records");
        }

        private void Grid_CellPainting(object sender, DataGridViewCellPaintingEventArgs e)
        {
            if (e.ColumnIndex < 0 || e.RowIndex < 0 || e.RowIndex >= _shown.Count) return;
            e.Handled = true;

            e.PaintBackground(e.CellBounds, true);
            string column = grid.Columns[e.ColumnIndex].Name;
            Customer item = _shown[e.RowIndex];

            string text = "";
            if (column == "name") text = item.Name;
            else if (column == "email") text = item.Email ?? "—";
            else if (column == "mobile") text = item.MobileNumber ?? "—";
            else if (column == "contentType") text = item.ContentType.ToString();
            else if (column == "manager") text = item.ManagerName ?? "—";
            else if (column == "status") text = item.Status.ToString();

            Rectangle b = e.CellBounds;
            using (var pen = new Pen(ColorTranslator.FromHtml("#E5E8F0")))
                e.Graphics.DrawLine(pen, b.Left, b.Bottom - 1, b.Right, b.Bottom - 1);

            if (column == "actions")
            {
                DrawViewButton(e.Graphics, ActionViewRect(b));
                if (CanModify && IsArchivedView)
                {
                    DrawRestoreButton(e.Graphics, ActionRestoreRect(b));
                }
                else if (CanModify)
                {
                    DrawEditButton(e.Graphics, ActionEditRect(b));
                    DrawArchiveButton(e.Graphics, ActionArchiveRect(b));
                }
                return;
            }

            var textBounds = new Rectangle(b.X + 12, b.Y, b.Width - 16, b.Height - 1);
            TextRenderer.DrawText(e.Graphics, text, grid.Font, textBounds, Color.Black, TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);
        }

        private static Rectangle ActionViewRect(Rectangle cell) => new Rectangle(cell.X + 6, cell.Y + (cell.Height - 34) / 2, 56, 34);
        private static Rectangle ActionEditRect(Rectangle cell) => new Rectangle(cell.X + 66, cell.Y + (cell.Height - 34) / 2, 56, 34);
        private static Rectangle ActionArchiveRect(Rectangle cell) => new Rectangle(cell.X + 126, cell.Y + (cell.Height - 34) / 2, 62, 34);
        private static Rectangle ActionRestoreRect(Rectangle cell) => new Rectangle(cell.X + 66, cell.Y + (cell.Height - 34) / 2, 62, 34);

        private static void DrawViewButton(Graphics g, Rectangle r)
        {
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            using (var path = new System.Drawing.Drawing2D.GraphicsPath())
            {
                int d = 8;
                path.AddArc(r.X, r.Y, d, d, 180, 90);
                path.AddArc(r.Right - d, r.Y, d, d, 270, 90);
                path.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
                path.AddArc(r.X, r.Bottom - d, d, d, 90, 90);
                path.CloseFigure();
                using (var pen = new Pen(ColorTranslator.FromHtml("#68759C"), 1))
                    g.DrawPath(pen, path);
            }
            TextRenderer.DrawText(g, "View", new Font("Segoe UI", 9f, FontStyle.Bold), r, ColorTranslator.FromHtml("#68759C"), TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
        }

        private bool IsOverView(int col, int row, int x, int y)
        {
            if (col < 0 || row < 0 || row >= _shown.Count || grid.Columns[col].Name != "actions") return false;
            var cell = grid.GetCellDisplayRectangle(col, row, false);
            return ActionViewRect(cell).Contains(new Point(cell.X + x, cell.Y + y));
        }

        private void ViewItem(Customer item)
        {
            var fields = new List<KeyValuePair<string, string>>
            {
                new KeyValuePair<string, string>("Name", item.Name),
                new KeyValuePair<string, string>("Email", item.Email),
                new KeyValuePair<string, string>("Mobile number", item.MobileNumber),
                new KeyValuePair<string, string>("Content type", item.ContentType.ToString()),
                new KeyValuePair<string, string>("Status", item.Status.ToString()),
                new KeyValuePair<string, string>("Manager", item.ManagerName),
                new KeyValuePair<string, string>("Internal notes", item.InternalNotes)
            };
            using (var dialog = new ViewDialog("Customer details", fields))
                dialog.ShowDialog(FindForm());
        }

        private static void DrawEditButton(Graphics g, Rectangle r)
        {
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            using (var path = new System.Drawing.Drawing2D.GraphicsPath())
            {
                int d = 8;
                path.AddArc(r.X, r.Y, d, d, 180, 90);
                path.AddArc(r.Right - d, r.Y, d, d, 270, 90);
                path.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
                path.AddArc(r.X, r.Bottom - d, d, d, 90, 90);
                path.CloseFigure();
                using (var pen = new Pen(ColorTranslator.FromHtml("#305CDE"), 1))
                    g.DrawPath(pen, path);
            }
            TextRenderer.DrawText(g, "Edit", new Font("Segoe UI", 9f, FontStyle.Bold), r, ColorTranslator.FromHtml("#305CDE"), TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
        }

        private static void DrawArchiveButton(Graphics g, Rectangle r)
        {
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            using (var path = new System.Drawing.Drawing2D.GraphicsPath())
            {
                int d = 8;
                path.AddArc(r.X, r.Y, d, d, 180, 90);
                path.AddArc(r.Right - d, r.Y, d, d, 270, 90);
                path.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
                path.AddArc(r.X, r.Bottom - d, d, d, 90, 90);
                path.CloseFigure();
                using (var pen = new Pen(ColorTranslator.FromHtml("#B4363C"), 1))
                    g.DrawPath(pen, path);
            }
            TextRenderer.DrawText(g, "Archive", new Font("Segoe UI", 9f, FontStyle.Bold), r, ColorTranslator.FromHtml("#B4363C"), TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
        }

        private static void DrawRestoreButton(Graphics g, Rectangle r)
        {
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            using (var path = new System.Drawing.Drawing2D.GraphicsPath())
            {
                int d = 8;
                path.AddArc(r.X, r.Y, d, d, 180, 90);
                path.AddArc(r.Right - d, r.Y, d, d, 270, 90);
                path.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
                path.AddArc(r.X, r.Bottom - d, d, d, 90, 90);
                path.CloseFigure();
                using (var pen = new Pen(ColorTranslator.FromHtml("#2E7D4F"), 1))
                    g.DrawPath(pen, path);
            }
            TextRenderer.DrawText(g, "Restore", new Font("Segoe UI", 9f, FontStyle.Bold), r, ColorTranslator.FromHtml("#2E7D4F"), TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
        }

        // Managers have read-only access to customers (View only). The API enforces this too.
        private static bool CanModify { get { return App.Session.Role != "Manager"; } }

        private bool IsOverEdit(int col, int row, int x, int y)
        {
            if (!CanModify || IsArchivedView) return false;
            if (col < 0 || row < 0 || row >= _shown.Count || grid.Columns[col].Name != "actions") return false;
            var cell = grid.GetCellDisplayRectangle(col, row, false);
            return ActionEditRect(cell).Contains(new Point(cell.X + x, cell.Y + y));
        }

        private bool IsOverArchive(int col, int row, int x, int y)
        {
            if (!CanModify || IsArchivedView) return false;
            if (col < 0 || row < 0 || row >= _shown.Count || grid.Columns[col].Name != "actions") return false;
            var cell = grid.GetCellDisplayRectangle(col, row, false);
            return ActionArchiveRect(cell).Contains(new Point(cell.X + x, cell.Y + y));
        }

        private bool IsOverRestore(int col, int row, int x, int y)
        {
            if (!CanModify || !IsArchivedView) return false;
            if (col < 0 || row < 0 || row >= _shown.Count || grid.Columns[col].Name != "actions") return false;
            var cell = grid.GetCellDisplayRectangle(col, row, false);
            return ActionRestoreRect(cell).Contains(new Point(cell.X + x, cell.Y + y));
        }

        private void Grid_CellMouseMove(object sender, DataGridViewCellMouseEventArgs e)
        {
            grid.Cursor = (IsOverView(e.ColumnIndex, e.RowIndex, e.X, e.Y) || IsOverEdit(e.ColumnIndex, e.RowIndex, e.X, e.Y) || IsOverArchive(e.ColumnIndex, e.RowIndex, e.X, e.Y) || IsOverRestore(e.ColumnIndex, e.RowIndex, e.X, e.Y))
                ? Cursors.Hand : Cursors.Default;
        }

        private async void Grid_CellMouseClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            if (e.RowIndex < 0 || e.RowIndex >= _shown.Count) return;

            if (IsOverView(e.ColumnIndex, e.RowIndex, e.X, e.Y))
                ViewItem(_shown[e.RowIndex]);
            else if (IsOverEdit(e.ColumnIndex, e.RowIndex, e.X, e.Y))
                await OpenDialogAsync(_shown[e.RowIndex]);
            else if (IsOverArchive(e.ColumnIndex, e.RowIndex, e.X, e.Y))
                await ArchiveAsync(_shown[e.RowIndex], true);
            else if (IsOverRestore(e.ColumnIndex, e.RowIndex, e.X, e.Y))
                await ArchiveAsync(_shown[e.RowIndex], false);
        }

        private async Task OpenDialogAsync(Customer existing)
        {
            using (var dialog = new CustomerDialog(_client, existing))
            {
                if (dialog.ShowDialog(FindForm()) == DialogResult.OK)
                    await LoadAllAsync();
            }
        }

        private async Task ArchiveAsync(Customer item, bool archive)
        {
            string verb = archive ? "Archive" : "Restore";
            string question = verb + " \"" + item.Name + "\"?" + (archive ? " You can restore it later from the Archived filter." : "");
            if (MessageBox.Show(question, verb + " customer", MessageBoxButtons.YesNo) != DialogResult.Yes)
                return;

            var result = await _client.ArchiveAsync(item.CustomerId, archive);
            if (!IsAlive) return;
            if (!result.Success)
            {
                ShowError(result.Error, verb);
                return;
            }

            await ReloadAsync();
        }

        // From the Dashboard: "Active" opens this page with the status filter on Active
        public void ApplyPreset(string preset) { _presetStatus = preset; }

        private void UsePreset()
        {
            if (_presetStatus == null) return;
            int i = cboStatus.Items.IndexOf(_presetStatus);
            _presetStatus = null;
            if (i >= 0) cboStatus.SelectedIndex = i;
        }

        public Task RefreshAsync() => RunAsync(LoadAllAsync, "Customers");
        public void SetSearch(string text) => txtSearch.Text = text;
    }
}