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
    public partial class ContentRequestsScreen : UserControl, IRefreshable, ISearchable
    {
        public static event Action<int> PendingCountChanged;

        private class RowAction
        {
            public string Label;
            public ButtonKind Kind;
            public int Width;
        }

        private static readonly ContentRequestStatus[] Statuses = { ContentRequestStatus.Pending, ContentRequestStatus.Approved, ContentRequestStatus.Rejected };
        private static readonly string[] TabNames = { "Pending Approval", "Approved", "Rejected" };

        private ContentRequestClient _client;
        private bool _isAdmin;
        private List<ContentRequest> _all = new List<ContentRequest>();
        private List<ContentRequest> _shown = new List<ContentRequest>();
        private ContentRequestStatus _status = ContentRequestStatus.Pending;

        private List<Button> tabButtons;

        private static bool IsDesignTime => LicenseManager.UsageMode == LicenseUsageMode.Designtime;

        public ContentRequestsScreen()
        {
            InitializeComponent();

            if (IsDesignTime) return;

            _client = new ContentRequestClient(App.Api);
            _isAdmin = App.Session.Role == "Admin";

            tabButtons = new List<Button> { btnTabPending, btnTabApproved, btnTabRejected };
            for (int i = 0; i < tabButtons.Count; i++)
            {
                int index = i;
                tabButtons[i].Tag = index;
                tabButtons[i].Click += (s, e) => SelectTab(index);
            }
            UpdateTabStyles();
            SelectTab(0);

            NativeMethods.SetCue(txtSearch, "Search by customer or brief...");

            btnAdd.Click += async (s, e) => await OpenDialogAsync(null);
            txtSearch.TextChanged += (s, e) => ApplyFilter();

            grid.CellPainting += Grid_CellPainting;
            grid.CellMouseClick += Grid_CellMouseClick;
            grid.CellMouseMove += Grid_CellMouseMove;
            grid.CellMouseLeave += (s, e) => grid.Cursor = Cursors.Default;

            Load += async (s, e) => await LoadAsync();
        }

        private void SelectTab(int index)
        {
            _status = Statuses[index];
            txtSearch.Clear();
            UpdateTabStyles();
            BuildColumns();
            ApplyFilter();
        }

        private void UpdateTabStyles()
        {
            for (int i = 0; i < tabButtons.Count; i++)
            {
                bool isSelected = i == Array.IndexOf(Statuses, _status);
                tabButtons[i].ForeColor = isSelected ? Color.White : Color.LightGray;
                tabButtons[i].Font = new Font("Segoe UI", 10f, isSelected ? FontStyle.Bold : FontStyle.Regular);
            }
        }

        private void UpdateTabs()
        {
            var counts = new int[Statuses.Length];
            for (int i = 0; i < Statuses.Length; i++)
                counts[i] = _all.Count(x => x.Status == Statuses[i]);

            for (int i = 0; i < TabNames.Length; i++)
                tabButtons[i].Text = TabNames[i] + " (" + counts[i] + ")";

            PendingCountChanged?.Invoke(counts[0]);
        }

        private async Task LoadAsync()
        {
            var result = await _client.ListAsync(App.BranchId);
            if (!result.Success) MessageBox.Show(result.Error, "Content Requests");

            _all = result.Data ?? new List<ContentRequest>();
            UpdateTabs();
            ApplyFilter();
        }

        private void ApplyFilter()
        {
            string term = txtSearch.Text.Trim();
            List<ContentRequest> inTab = _all.Where(x => x.Status == _status).ToList();

            _shown = inTab
                .Where(x => term == ""
                    || (x.CustomerName ?? "").IndexOf(term, StringComparison.OrdinalIgnoreCase) >= 0
                    || x.Brief.IndexOf(term, StringComparison.OrdinalIgnoreCase) >= 0)
                .ToList();

            grid.Rows.Clear();
            if (_shown.Count > 0) grid.Rows.Add(_shown.Count);
            grid.ClearSelection();

            string name = TabNames[Array.IndexOf(Statuses, _status)].ToLower();
            lblCardCount.Text = _shown.Count + " of " + inTab.Count + " " + name;
            lblFooter.Text = _status == ContentRequestStatus.Pending ? "Showing pending approval requests" : "Showing " + _shown.Count + " " + _status.ToString().ToLower() + " requests";
        }

        private void BuildColumns()
        {
            grid.Rows.Clear();
            grid.Columns.Clear();

            AddColumn("customer", "Customer", 22);
            AddColumn("brief", "Brief", 34);
            AddColumn("due", "Due date", 12);
            AddColumn("requestedBy", "Requested by", 15);

            if (_status == ContentRequestStatus.Approved) AddColumn("reviewed", "Approved by", 17);
            if (_status == ContentRequestStatus.Rejected) AddColumn("reason", "Reason", 22);

            grid.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "actions",
                HeaderText = "Actions",
                SortMode = DataGridViewColumnSortMode.NotSortable,
                AutoSizeMode = DataGridViewAutoSizeColumnMode.None,
                Width = _status == ContentRequestStatus.Pending ? 280 : _status == ContentRequestStatus.Rejected ? 200 : 110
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

        private List<RowAction> ActionsFor(ContentRequest x)
        {
            var list = new List<RowAction>();
            bool mine = x.RequestedById == App.Session.EmployeeId;

            list.Add(new RowAction { Label = "View", Kind = ButtonKind.Outline, Width = 60 });

            if (x.Status == ContentRequestStatus.Pending)
            {
                if (_isAdmin)
                {
                    list.Add(new RowAction { Label = "Approve", Kind = ButtonKind.Primary, Width = 84 });
                    list.Add(new RowAction { Label = "Reject", Kind = ButtonKind.Outline, Width = 72 });
                }
                else if (mine)
                {
                    list.Add(new RowAction { Label = "Edit", Kind = ButtonKind.Outline, Width = 56 });
                    list.Add(new RowAction { Label = "Cancel", Kind = ButtonKind.Danger, Width = 72 });
                }
            }
            else if (x.Status == ContentRequestStatus.Rejected && (_isAdmin || mine))
            {
                list.Add(new RowAction { Label = "Resubmit", Kind = ButtonKind.Outline, Width = 90 });
            }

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
            ContentRequest item = _shown[e.RowIndex];

            using (var back = new SolidBrush(grid.Rows[e.RowIndex].Selected ? Theme.Frost : Color.White))
                g.FillRectangle(back, cell);
            using (var line = new Pen(Theme.Frost))
                g.DrawLine(line, cell.X, cell.Bottom - 1, cell.Right, cell.Bottom - 1);

            string column = grid.Columns[e.ColumnIndex].Name;
            var text = new Rectangle(cell.X + 16, cell.Y, cell.Width - 20, cell.Height);

            if (column == "customer")
            {
                Painter.DrawAvatar(g, new Rectangle(cell.X + 16, cell.Y + (cell.Height - 34) / 2, 34, 34), item.CustomerName);
                var top = new Rectangle(cell.X + 60, cell.Y + 12, cell.Width - 66, 20);
                var bottom = new Rectangle(cell.X + 60, cell.Y + 32, cell.Width - 66, 18);
                Painter.DrawText(g, item.CustomerName, F.M(10.5f), Theme.InkBlue, top, StringAlignment.Near, StringAlignment.Center);
                Painter.DrawText(g, "CR-" + item.ContentRequestId.ToString("0000"), F.R(8.5f), Theme.StormBlue, bottom, StringAlignment.Near, StringAlignment.Center);
            }
            else if (column == "brief")
            {
                var top = new Rectangle(cell.X + 16, cell.Y + 12, cell.Width - 22, 20);
                var bottom = new Rectangle(cell.X + 16, cell.Y + 32, cell.Width - 22, 18);
                string oneLine = (item.Brief ?? "").Replace("\r", " ").Replace("\n", " ");
                Painter.DrawText(g, oneLine, F.M(10.5f), Theme.InkBlue, top, StringAlignment.Near, StringAlignment.Center);
                string platforms = item.Platforms != null && item.Platforms.Count > 0 ? "  -  " + string.Join(", ", item.Platforms.Select(p => p.Platform.ToString())) : "";
                Painter.DrawText(g, "Submitted " + TextUtil.Ago(item.CreatedAt) + platforms, F.R(8.5f), Theme.StormBlue, bottom, StringAlignment.Near, StringAlignment.Center);
            }
            else if (column == "due")
            {
                string due = item.DueDate.HasValue ? item.DueDate.Value.ToString("MMM d, yyyy") : "-";
                Painter.DrawText(g, due, F.R(10.5f), Theme.StormBlue, text, StringAlignment.Near, StringAlignment.Center);
            }
            else if (column == "requestedBy")
            {
                Painter.DrawText(g, item.RequestedByName, F.R(10.5f), Theme.InkBlue, text, StringAlignment.Near, StringAlignment.Center);
            }
            else if (column == "reviewed")
            {
                var top = new Rectangle(cell.X + 16, cell.Y + 12, cell.Width - 22, 20);
                var bottom = new Rectangle(cell.X + 16, cell.Y + 32, cell.Width - 22, 18);
                string when = item.ReviewedAt.HasValue ? DateTime.SpecifyKind(item.ReviewedAt.Value, DateTimeKind.Utc).ToLocalTime().ToString("MMM d, yyyy") : "";
                Painter.DrawText(g, item.ReviewedByName ?? "-", F.R(10.5f), Theme.InkBlue, top, StringAlignment.Near, StringAlignment.Center);
                Painter.DrawText(g, when, F.R(8.5f), Theme.StormBlue, bottom, StringAlignment.Near, StringAlignment.Center);
            }
            else if (column == "reason")
            {
                Painter.DrawText(g, item.ReviewNote ?? "-", F.R(10.5f), Theme.RedText, text, StringAlignment.Near, StringAlignment.Center);
            }
            else if (column == "actions")
            {
                List<RowAction> actions = ActionsFor(item);
                List<Rectangle> rects = ActionRects(cell.Width, cell.Height, actions);
                for (int i = 0; i < actions.Count; i++)
                {
                    Rectangle button = rects[i];
                    button.Offset(cell.Location);
                    Painter.DrawButton(g, button, actions[i].Label, actions[i].Kind, false, true, F.B(9f));
                }
            }
        }

        private bool IsOverAction(int col, int row, int x, int y, out string label)
        {
            label = null;
            if (col < 0 || row < 0 || row >= _shown.Count || grid.Columns[col].Name != "actions") return false;
            var cell = grid.GetCellDisplayRectangle(col, row, false);
            List<RowAction> actions = ActionsFor(_shown[row]);
            List<Rectangle> rects = ActionRects(cell.Width, cell.Height, actions);
            var point = new Point(x, y);
            for (int i = 0; i < actions.Count; i++)
            {
                if (rects[i].Contains(point))
                {
                    label = actions[i].Label;
                    return true;
                }
            }
            return false;
        }

        private void Grid_CellMouseMove(object sender, DataGridViewCellMouseEventArgs e)
        {
            grid.Cursor = IsOverAction(e.ColumnIndex, e.RowIndex, e.X, e.Y, out _) ? Cursors.Hand : Cursors.Default;
        }

        private async void Grid_CellMouseClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            if (e.RowIndex < 0 || e.RowIndex >= _shown.Count) return;
            if (grid.Columns[e.ColumnIndex].Name != "actions") return;

            if (IsOverAction(e.ColumnIndex, e.RowIndex, e.X, e.Y, out string label))
            {
                ContentRequest item = _shown[e.RowIndex];
                if (label == "View") ViewItem(item);
                else if (label == "Approve") await ReviewAsync(item, true);
                else if (label == "Reject") await ReviewAsync(item, false);
                else if (label == "Cancel") await CancelAsync(item);
                else await OpenDialogAsync(item); // Edit or Resubmit
            }
        }

        private void ViewItem(ContentRequest item)
        {
            var fields = new List<KeyValuePair<string, string>>
            {
                new KeyValuePair<string, string>("Request ID", "CR-" + item.ContentRequestId.ToString("0000")),
                new KeyValuePair<string, string>("Customer", item.CustomerName),
                new KeyValuePair<string, string>("Status", item.Status.ToString()),
                new KeyValuePair<string, string>("Brief", item.Brief),
                new KeyValuePair<string, string>("Suggested platforms", item.Platforms != null && item.Platforms.Count > 0 ? string.Join(", ", item.Platforms.Select(p => p.Platform.ToString())) : null),
                new KeyValuePair<string, string>("Due date", item.DueDate.HasValue ? item.DueDate.Value.ToString("MMM d, yyyy") : null),
                new KeyValuePair<string, string>("Requested by", item.RequestedByName),
                new KeyValuePair<string, string>("Submitted", TextUtil.Ago(item.CreatedAt))
            };

            if (item.Status != ContentRequestStatus.Pending)
            {
                string when = item.ReviewedAt.HasValue
                    ? DateTime.SpecifyKind(item.ReviewedAt.Value, DateTimeKind.Utc).ToLocalTime().ToString("MMM d, yyyy")
                    : null;
                fields.Add(new KeyValuePair<string, string>(item.Status == ContentRequestStatus.Approved ? "Approved by" : "Rejected by", item.ReviewedByName));
                fields.Add(new KeyValuePair<string, string>("Reviewed on", when));
                fields.Add(new KeyValuePair<string, string>("Review note", item.ReviewNote));
            }

            using (var dialog = new ViewDialog("Request details", fields))
                dialog.ShowDialog(FindForm());
        }

        private async Task OpenDialogAsync(ContentRequest existing)
        {
            using (var dialog = new ContentRequestDialog(_client, existing))
            {
                if (dialog.ShowDialog(FindForm()) == DialogResult.OK)
                    await LoadAsync();
            }
        }

        private async Task ReviewAsync(ContentRequest item, bool approve)
        {
            using (var dialog = new ReviewDialog(_client, item, approve))
            {
                if (dialog.ShowDialog(FindForm()) == DialogResult.OK)
                    await LoadAsync();
            }
        }

        private async Task CancelAsync(ContentRequest item)
        {
            string question = "Cancel the request from " + item.CustomerName + "?";
            if (MessageBox.Show(question, "Cancel request", MessageBoxButtons.YesNo) != DialogResult.Yes)
                return;

            var result = await _client.CancelAsync(item.ContentRequestId);
            if (!result.Success)
            {
                MessageBox.Show(result.Error, "Cancel request");
                return;
            }

            await LoadAsync();
        }

        public Task RefreshAsync() => LoadAsync();
        public void SetSearch(string text) => txtSearch.Text = text;
    }
}