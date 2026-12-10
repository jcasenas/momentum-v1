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
    public partial class FeedbackInquiriesScreen : ScreenBase, IRefreshable, ISearchable, IPresetScreen
    {
        private static readonly InteractionKind[] Kinds = { InteractionKind.Inquiry, InteractionKind.Complaint, InteractionKind.Feedback };
        private static readonly string[] TabNames = { "Inquiries", "Complaints", "Feedback" };
        private static readonly string[] StatusFilter = { "All statuses", "Open", "In Progress", "Resolved", "Archived" };

        private InteractionClient _client;
        private PagerBar _pager;
        private readonly Dictionary<InteractionKind, List<CustomerInteraction>> _lists = new Dictionary<InteractionKind, List<CustomerInteraction>>();
        private readonly Dictionary<InteractionKind, List<CustomerInteraction>> _archived = new Dictionary<InteractionKind, List<CustomerInteraction>>();
        private List<CustomerInteraction> _shown = new List<CustomerInteraction>();
        private InteractionKind _kind = InteractionKind.Inquiry;
        private bool _presetOpen;   // sent by the Dashboard: show what is still Open

        private List<Button> tabButtons;

        public FeedbackInquiriesScreen()
        {
            InitializeComponent();

            // Visual Studio's designer instantiates this class. Stop here so it never
            // touches App.Api, native calls, or the network.
            if (IsDesignTime) return;

            _client = new InteractionClient(App.Api);
            _pager = new PagerBar();
            lblFooter.Controls.Add(_pager);
            _pager.PageChanged += (s, e) => ApplyFilter();

            tabButtons = new List<Button> { btnTabInquiries, btnTabComplaints, btnTabFeedback };
            for (int i = 0; i < tabButtons.Count; i++)
            {
                int index = i;
                tabButtons[i].Tag = index;
                tabButtons[i].Click += (s, e) => SelectTab(index);
            }
            UpdateTabStyles();

            NativeMethods.SetCue(txtSearch, "Search by customer or subject...");
            cboStatus.Items.AddRange(StatusFilter);
            cboStatus.SelectedIndex = 0;
            grid.Columns["rating"].Visible = false;

            btnAdd.Click += async (s, e) => await OpenDialogAsync(null);
            txtSearch.TextChanged += (s, e) => { _pager.Reset(); ApplyFilter(); };
            cboStatus.SelectedIndexChanged += async (s, e) => await RunAsync(async () =>
            {
                _pager.Reset();
                if (IsArchivedView && !_archived.ContainsKey(_kind)) await LoadArchivedAsync(_kind);
                ApplyFilter();
            }, "Feedback and Inquiries");

            grid.CellPainting += Grid_CellPainting;
            grid.CellMouseClick += Grid_CellMouseClick;
            grid.CellMouseMove += Grid_CellMouseMove;
            grid.CellMouseLeave += (s, e) => grid.Cursor = Cursors.Default;

            Load += async (s, e) => await RunAsync(LoadAllAsync, "Feedback and Inquiries");
            ApplyFilter();
        }

        private void SelectTab(int index)
        {
            _kind = Kinds[index];
            btnAdd.Text = "+ Add " + _kind.ToString().ToLower();
            grid.Columns["rating"].Visible = _kind == InteractionKind.Feedback;
            _pager.Reset();
            txtSearch.Clear();
            cboStatus.SelectedIndex = 0;
            UpdateTabStyles();
            ApplyFilter();
        }

        private void UpdateTabStyles()
        {
            for (int i = 0; i < tabButtons.Count; i++)
            {
                bool isSelected = i == Array.IndexOf(Kinds, _kind);
                tabButtons[i].ForeColor = isSelected ? Color.White : Color.LightGray;
                tabButtons[i].Font = new Font("Segoe UI", 10f, isSelected ? FontStyle.Bold : FontStyle.Regular);
            }
        }

        private void UpdateTabs()
        {
            for (int i = 0; i < Kinds.Length; i++)
            {
                int count = _lists.ContainsKey(Kinds[i]) ? _lists[Kinds[i]].Count : 0;
                tabButtons[i].Text = TabNames[i] + " (" + count + ")";
            }
        }

        private async Task LoadAllAsync()
        {
            int id = BeginLoad();
            string error = null;
            foreach (InteractionKind kind in Kinds)
            {
                var result = await _client.ListAsync(kind, App.BranchId);
                if (!IsLatest(id)) return;
                if (!result.Success && error == null) error = result.Error;
                _lists[kind] = result.Data ?? new List<CustomerInteraction>();
            }
            UpdateTabs();
            ApplyFilter();
            if (_presetOpen) { _presetOpen = false; ShowOpenFirst(); }
            if (error != null) ShowError(error, "Feedback and Inquiries");
        }

        // The "Archived" status filter switches the list to archived records
        // Staff can only edit or archive records they logged. Managers and Admins can change any. The API enforces this too.
        private static bool CanModify(CustomerInteraction item)
        {
            return App.Session.Role != "Staff" || item.LoggedById == App.Session.EmployeeId;
        }

        private bool IsArchivedView { get { return (cboStatus.SelectedItem as string) == "Archived"; } }

        private async Task LoadArchivedAsync(InteractionKind kind)
        {
            var result = await _client.ListAsync(kind, App.BranchId, true);
            if (!IsAlive) return;
            if (!result.Success) ShowError(result.Error, "Feedback and Inquiries");
            _archived[kind] = result.Data ?? new List<CustomerInteraction>();
        }

        private async Task ReloadAsync()
        {
            _archived.Clear();
            await LoadAllAsync();
            if (!IsAlive) return;
            if (IsArchivedView)
            {
                await LoadArchivedAsync(_kind);
                ApplyFilter();
            }
        }

        private void ApplyFilter()
        {
            if (!IsUsable(grid)) return;
            bool archivedView = IsArchivedView;
            var source = archivedView ? _archived : _lists;
            List<CustomerInteraction> all = source.ContainsKey(_kind) ? source[_kind] : new List<CustomerInteraction>();
            string term = txtSearch.Text.Trim();
            string status = cboStatus.SelectedIndex > 0 && !archivedView ? ToApi(cboStatus.SelectedItem as string) : null;

            var filtered = all
                .Where(x => term == ""
                    || (x.CustomerName ?? "").IndexOf(term, StringComparison.OrdinalIgnoreCase) >= 0
                    || x.Subject.IndexOf(term, StringComparison.OrdinalIgnoreCase) >= 0)
                .Where(x => status == null || x.Status.ToString() == status)
                .ToList();
            _shown = _pager.Slice(filtered);

            grid.Rows.Clear();
            if (_shown.Count > 0) grid.Rows.Add(_shown.Count);
            grid.ClearSelection();

            lblCardCount.Text = filtered.Count + " of " + all.Count + " " + TabNames[Array.IndexOf(Kinds, _kind)].ToLower();
            lblFooter.Text = _pager.Summary("records");
        }

        private void Grid_CellPainting(object sender, DataGridViewCellPaintingEventArgs e)
        {
            if (e.ColumnIndex < 0 || e.RowIndex < 0 || e.RowIndex >= _shown.Count) return;
            e.Handled = true;

            e.PaintBackground(e.CellBounds, true);
            string column = grid.Columns[e.ColumnIndex].Name;
            CustomerInteraction item = _shown[e.RowIndex];

            string text = "";
            if (column == "customer") text = item.CustomerName;
            else if (column == "subject") text = item.Subject;
            else if (column == "rating") text = item.Rating.HasValue ? item.Rating.Value + " / 5" : "—";
            else if (column == "status") text = item.Status.ToString();
            else if (column == "loggedBy") text = item.LoggedByName;
            else if (column == "date") text = DateTime.SpecifyKind(item.DateLogged, DateTimeKind.Utc).ToLocalTime().ToString("MMM d, yyyy");

            Rectangle b = e.CellBounds;

            // Row divider
            using (var pen = new Pen(ColorTranslator.FromHtml("#E5E8F0")))
                e.Graphics.DrawLine(pen, b.Left, b.Bottom - 1, b.Right, b.Bottom - 1);

            if (column == "actions")
            {
                DrawViewButton(e.Graphics, ActionViewRect(b));
                if (!CanModify(item))
                {
                    // Staff can only edit or archive their own records
                }
                else if (IsArchivedView)
                {
                    DrawRestoreButton(e.Graphics, ActionRestoreRect(b));
                }
                else
                {
                    DrawEditButton(e.Graphics, ActionEditRect(b));
                    DrawArchiveButton(e.Graphics, ActionArchiveRect(b));
                }
                return;
            }

            var textBounds = new Rectangle(b.X + 12, b.Y, b.Width - 16, b.Height - 1);
            TextRenderer.DrawText(e.Graphics, text, grid.Font, textBounds, Color.Black, TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);
        }

        // Helper rects for the two buttons
        private static Rectangle ActionViewRect(Rectangle cell)
        {
            return new Rectangle(cell.X + 6, cell.Y + (cell.Height - 34) / 2, 56, 34);
        }

        private static Rectangle ActionEditRect(Rectangle cell)
        {
            return new Rectangle(cell.X + 66, cell.Y + (cell.Height - 34) / 2, 56, 34);
        }

        private static Rectangle ActionArchiveRect(Rectangle cell)
        {
            return new Rectangle(cell.X + 126, cell.Y + (cell.Height - 34) / 2, 62, 34);
        }

        private static Rectangle ActionRestoreRect(Rectangle cell)
        {
            return new Rectangle(cell.X + 66, cell.Y + (cell.Height - 34) / 2, 62, 34);
        }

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
            TextRenderer.DrawText(g, "View", new Font("Segoe UI", 9f, FontStyle.Bold), r, ColorTranslator.FromHtml("#68759C"),
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
        }

        private bool IsOverView(int col, int row, int x, int y)
        {
            if (col < 0 || row < 0 || row >= _shown.Count || grid.Columns[col].Name != "actions") return false;
            var cell = grid.GetCellDisplayRectangle(col, row, false);
            return ActionViewRect(cell).Contains(new Point(cell.X + x, cell.Y + y));
        }

        private void ViewItem(CustomerInteraction item)
        {
            string kind = _kind.ToString();
            string status = item.Status == InteractionStatus.InProgress ? "In Progress" : item.Status.ToString();
            var fields = new List<KeyValuePair<string, string>>
            {
                new KeyValuePair<string, string>("Customer", item.CustomerName),
                new KeyValuePair<string, string>("Subject", item.Subject),
                new KeyValuePair<string, string>("Status", status)
            };
            if (_kind == InteractionKind.Feedback)
                fields.Add(new KeyValuePair<string, string>("Rating", item.Rating.HasValue ? item.Rating.Value + " / 5" : null));
            fields.Add(new KeyValuePair<string, string>("Details", item.Details));
            fields.Add(new KeyValuePair<string, string>("Resolution note", item.ResolutionNote));
            fields.Add(new KeyValuePair<string, string>("Logged by", item.LoggedByName));
            fields.Add(new KeyValuePair<string, string>("Date logged",
                DateTime.SpecifyKind(item.DateLogged, DateTimeKind.Utc).ToLocalTime().ToString("MMM d, yyyy")));

            using (var dialog = new ViewDialog(kind + " details", fields))
                dialog.ShowDialog(FindForm());
            grid.ClearSelection();
            grid.CurrentCell = null;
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
            TextRenderer.DrawText(g, "Edit", new Font("Segoe UI", 9f, FontStyle.Bold), r, ColorTranslator.FromHtml("#305CDE"),
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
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
            TextRenderer.DrawText(g, "Restore", new Font("Segoe UI", 9f, FontStyle.Bold), r, ColorTranslator.FromHtml("#2E7D4F"),
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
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
            TextRenderer.DrawText(g, "Archive", new Font("Segoe UI", 9f, FontStyle.Bold), r, ColorTranslator.FromHtml("#B4363C"),
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
        }

        private bool IsOverEdit(int col, int row, int x, int y)
        {
            if (IsArchivedView) return false;
            if (col < 0 || row < 0 || row >= _shown.Count || grid.Columns[col].Name != "actions" || !CanModify(_shown[row])) return false;
            var cell = grid.GetCellDisplayRectangle(col, row, false);
            return ActionEditRect(cell).Contains(new Point(cell.X + x, cell.Y + y));
        }

        private bool IsOverArchive(int col, int row, int x, int y)
        {
            if (IsArchivedView || col < 0 || row < 0 || row >= _shown.Count || grid.Columns[col].Name != "actions" || !CanModify(_shown[row])) return false;
            var cell = grid.GetCellDisplayRectangle(col, row, false);
            return ActionArchiveRect(cell).Contains(new Point(cell.X + x, cell.Y + y));
        }

        private bool IsOverRestore(int col, int row, int x, int y)
        {
            if (!IsArchivedView || col < 0 || row < 0 || row >= _shown.Count || grid.Columns[col].Name != "actions" || !CanModify(_shown[row])) return false;
            var cell = grid.GetCellDisplayRectangle(col, row, false);
            return ActionRestoreRect(cell).Contains(new Point(cell.X + x, cell.Y + y));
        }

        private void Grid_CellMouseMove(object sender, DataGridViewCellMouseEventArgs e)
        {
            if (IsOverView(e.ColumnIndex, e.RowIndex, e.X, e.Y) || IsOverEdit(e.ColumnIndex, e.RowIndex, e.X, e.Y) || IsOverArchive(e.ColumnIndex, e.RowIndex, e.X, e.Y) || IsOverRestore(e.ColumnIndex, e.RowIndex, e.X, e.Y))
                grid.Cursor = Cursors.Hand;
            else
                grid.Cursor = Cursors.Default;
        }

        private async void Grid_CellMouseClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            if (e.RowIndex < 0 || e.RowIndex >= _shown.Count) return;

            if (IsOverView(e.ColumnIndex, e.RowIndex, e.X, e.Y))
            {
                ViewItem(_shown[e.RowIndex]);
            }
            else if (IsOverEdit(e.ColumnIndex, e.RowIndex, e.X, e.Y))
            {
                await OpenDialogAsync(_shown[e.RowIndex]);
            }
            else if (IsOverArchive(e.ColumnIndex, e.RowIndex, e.X, e.Y))
            {
                await ArchiveAsync(_shown[e.RowIndex], true);
            }
            else if (IsOverRestore(e.ColumnIndex, e.RowIndex, e.X, e.Y))
            {
                await ArchiveAsync(_shown[e.RowIndex], false);
            }
        }

        private async Task OpenDialogAsync(CustomerInteraction existing)
        {
            using (var dialog = new InteractionDialog(_client, _kind, existing))
            {
                if (dialog.ShowDialog(FindForm()) == DialogResult.OK)
                    await LoadAllAsync();
            }
            if (!IsAlive) return;
            grid.ClearSelection();
            grid.CurrentCell = null;
        }

        private async Task ArchiveAsync(CustomerInteraction item, bool archive)
        {
            string verb = archive ? "Archive" : "Restore";
            string question = verb + " \"" + item.Subject + "\"?" + (archive ? " You can restore it later from the Archived filter." : "");
            if (MessageBox.Show(question, verb + " " + _kind.ToString().ToLower(), MessageBoxButtons.YesNo) != DialogResult.Yes)
                return;

            var result = await _client.ArchiveAsync(_kind, item.InteractionId, archive);
            if (!IsAlive) return;
            if (!result.Success)
            {
                ShowError(result.Error, verb);
                return;
            }

            await ReloadAsync();
            if (!IsAlive) return;
            grid.ClearSelection();
            grid.CurrentCell = null;
        }

        // From the Dashboard: "Open" jumps to the first tab that has Open records and sets the status filter to Open
        public void ApplyPreset(string preset) { _presetOpen = preset == "Open"; }

        private void ShowOpenFirst()
        {
            int tab = Array.IndexOf(Kinds, _kind);
            for (int i = 0; i < Kinds.Length; i++)
            {
                List<CustomerInteraction> list;
                if (_lists.TryGetValue(Kinds[i], out list) && list.Any(x => x.Status == InteractionStatus.Open)) { tab = i; break; }
            }
            SelectTab(tab);
            int open = cboStatus.Items.IndexOf("Open");
            if (open >= 0) cboStatus.SelectedIndex = open;
        }

        public Task RefreshAsync() => RunAsync(LoadAllAsync, "Feedback and Inquiries");
        public void SetSearch(string text) => txtSearch.Text = text;

        private static string ToApi(string display) => string.IsNullOrEmpty(display) ? "" : display.Replace(" ", "");
    }
}