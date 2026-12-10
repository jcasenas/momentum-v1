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
    // The production workflow. Staff see "My Tasks": the deliverables assigned to them and the one step they can do next.
    // Admin and Manager see "Production": every deliverable, with Approve / Reject at the review steps and Edit / Delete.
    public partial class ProductionScreen : ScreenBase, IRefreshable, ISearchable
    {
        private class RowAction
        {
            public string Id;
            public string Label;
            public ButtonKind Kind;
            public int Width;
        }

        private static readonly DeliverableStatus[] StatusNames =
        {
            DeliverableStatus.Assigned, DeliverableStatus.Filmed, DeliverableStatus.InEditing, DeliverableStatus.ForApproval,
            DeliverableStatus.Approved, DeliverableStatus.CaptionReview, DeliverableStatus.Scheduled
        };

        private ProductionClient _client;
        private PagerBar _pager;
        private string _role;
        private int _me;
        private bool _staff;
        private List<Deliverable> _all = new List<Deliverable>();
        private List<Deliverable> _shown = new List<Deliverable>();

        public ProductionScreen()
        {
            InitializeComponent();

            if (IsDesignTime) return;

            _client = new ProductionClient(App.Api);
            _role = App.Session.Role;
            _me = App.Session.EmployeeId;
            _staff = _role == "Staff";

            // Staff get the "My Tasks" wording, and no Add button (they don't assign teams)
            if (_staff)
            {
                lblEyebrow.Text = "PRODUCTION WORKFLOW";
                lblTitle.Text = "My Tasks";
                lblSubtitle.Text = "Your filming, editing and caption tasks, and the next step on each.";
                lblCardTitle.Text = "Assigned to you";
                btnAdd.Visible = false;
                grid.Columns["team"].HeaderText = "Your next step";
                grid.Columns["actions"].Width = 260;
            }

            _pager = new PagerBar();
            lblFooter.Controls.Add(_pager);
            _pager.PageChanged += (s, e) => ApplyFilter();

            NativeMethods.SetCue(txtSearch, "Search by customer, title or brief...");
            cboStatus.Items.Add("All statuses");
            cboStatus.Items.Add("Needs my action");
            foreach (DeliverableStatus name in StatusNames) cboStatus.Items.Add(TextUtil.Humanize(name.ToString()));
            cboStatus.SelectedIndex = 0;

            btnAdd.Click += async (s, e) => await OpenAssignDialogAsync(null);
            txtSearch.TextChanged += (s, e) => { _pager.Reset(); ApplyFilter(); };
            cboStatus.SelectedIndexChanged += (s, e) => { _pager.Reset(); ApplyFilter(); };

            grid.CellPainting += Grid_CellPainting;
            grid.CellMouseClick += Grid_CellMouseClick;
            grid.CellMouseMove += (s, e) => grid.Cursor = HitTest(e.ColumnIndex, e.RowIndex, e.X, e.Y) != null ? Cursors.Hand : Cursors.Default;
            grid.CellMouseLeave += (s, e) => grid.Cursor = Cursors.Default;

            Load += async (s, e) => await RunAsync(LoadAsync, "Production");
            ApplyFilter();
        }

        // ---------- the buttons ----------
        // The buttons a row gets depend on its step and on who is looking, left to right
        private List<RowAction> ActionsFor(Deliverable x)
        {
            var list = new List<RowAction>();
            string link = BestLink(x);
            if (!string.IsNullOrEmpty(link))
                list.Add(new RowAction { Id = "Open", Label = "Open", Kind = ButtonKind.Outline, Width = 56 });

            if (_staff)
            {
                if (x.VideographerId == _me && x.Status == DeliverableStatus.Assigned)
                    list.Add(new RowAction { Id = "SubmitFootage", Label = "Submit footage", Kind = ButtonKind.Primary, Width = 120 });
                if (x.EditorId == _me && x.Status == DeliverableStatus.Filmed)
                    list.Add(new RowAction { Id = "StartEditing", Label = "Start editing", Kind = ButtonKind.Primary, Width = 110 });
                if (x.EditorId == _me && x.Status == DeliverableStatus.InEditing)
                    list.Add(new RowAction { Id = "SubmitEdit", Label = "Submit edit", Kind = ButtonKind.Primary, Width = 100 });
                if (x.SocialMediaManagerId == _me && x.Status == DeliverableStatus.Approved)
                    list.Add(new RowAction { Id = "SubmitCaption", Label = "Write caption", Kind = ButtonKind.Primary, Width = 112 });
                return list;
            }

            if (x.Status == DeliverableStatus.ForApproval || x.Status == DeliverableStatus.CaptionReview)
            {
                bool video = x.Status == DeliverableStatus.ForApproval;
                list.Add(new RowAction { Id = video ? "ApproveVideo" : "ApproveCaption", Label = "Approve", Kind = ButtonKind.Primary, Width = 84 });
                list.Add(new RowAction { Id = video ? "RejectVideo" : "RejectCaption", Label = "Reject", Kind = ButtonKind.Outline, Width = 72 });
            }
            if (x.Status != DeliverableStatus.Scheduled)
                list.Add(new RowAction { Id = "Edit", Label = "Edit", Kind = ButtonKind.Outline, Width = 56 });
            if (x.Status == DeliverableStatus.Assigned)
                list.Add(new RowAction { Id = "Delete", Label = "Delete", Kind = ButtonKind.Danger, Width = 70 });
            return list;
        }

        // The edited video once there is one, otherwise the raw footage
        private static string BestLink(Deliverable x)
        {
            return !string.IsNullOrEmpty(x.EditedVideoLink) ? x.EditedVideoLink : x.RawFootageLink;
        }

        // The deliverable is waiting for this person
        private bool NeedsMe(Deliverable x)
        {
            return ActionsFor(x).Any(a => a.Kind == ButtonKind.Primary);
        }

        // Button positions inside the Actions cell, right-aligned (relative to the cell)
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

        // The button under the mouse, or null
        private RowAction HitTest(int col, int row, int x, int y)
        {
            if (col < 0 || row < 0 || row >= _shown.Count || grid.Columns[col].Name != "actions") return null;

            var cell = grid.GetCellDisplayRectangle(col, row, false);
            List<RowAction> actions = ActionsFor(_shown[row]);
            List<Rectangle> rects = ActionRects(cell.Width, cell.Height, actions);
            var point = new Point(x, y);

            for (int i = 0; i < actions.Count; i++)
                if (rects[i].Contains(point)) return actions[i];
            return null;
        }

        // ---------- painting ----------
        private static string FirstName(string full)
        {
            if (string.IsNullOrEmpty(full)) return "-";
            int space = full.IndexOf(' ');
            return space > 0 ? full.Substring(0, space) : full;
        }

        // "  -  posts Dec 12, 9:00 AM" when every platform goes out at the same time, otherwise "  -  posts Dec 12 to Dec 14"
        private static string PostText(Deliverable item)
        {
            var times = item.Platforms.Where(p => p.PostAt.HasValue).Select(p => p.PostAt.Value).ToList();
            if (times.Count == 0) return "";

            DateTime first = times.Min(), last = times.Max();
            if (first == last) return "  -  posts " + first.ToString("MMM d, h:mm tt");
            return "  -  posts " + first.ToString("MMM d") + " to " + last.ToString("MMM d");
        }

        private static string Shorten(string text, int length)
        {
            string one = (text ?? "").Replace("\r", " ").Replace("\n", " ");
            return one.Length > length ? one.Substring(0, length) + "..." : one;
        }

        private void Grid_CellPainting(object sender, DataGridViewCellPaintingEventArgs e)
        {
            if (e.ColumnIndex < 0 || e.RowIndex < 0 || e.RowIndex >= _shown.Count) return;
            e.Handled = true;

            Graphics g = e.Graphics;
            Painter.Prepare(g);
            Rectangle cell = e.CellBounds;
            Deliverable item = _shown[e.RowIndex];

            using (var back = new SolidBrush(grid.Rows[e.RowIndex].Selected ? Theme.Frost : Color.White))
                g.FillRectangle(back, cell);
            using (var line = new Pen(Theme.Frost))
                g.DrawLine(line, cell.X, cell.Bottom - 1, cell.Right, cell.Bottom - 1);

            string column = grid.Columns[e.ColumnIndex].Name;
            var text = new Rectangle(cell.X + 16, cell.Y, cell.Width - 20, cell.Height);
            var top = new Rectangle(cell.X + 16, cell.Y + 12, cell.Width - 22, 20);
            var bottom = new Rectangle(cell.X + 16, cell.Y + 34, cell.Width - 22, 18);

            if (column == "customer")
            {
                Painter.DrawAvatar(g, new Rectangle(cell.X + 16, cell.Y + (cell.Height - 34) / 2, 34, 34), item.CustomerName);
                var t = new Rectangle(cell.X + 60, cell.Y + 12, cell.Width - 66, 20);
                var b = new Rectangle(cell.X + 60, cell.Y + 34, cell.Width - 66, 18);
                Painter.DrawText(g, item.CustomerName, F.M(10.5f), Theme.InkBlue, t, StringAlignment.Near, StringAlignment.Center);
                Painter.DrawText(g, "DEL-" + item.DeliverableId.ToString("0000"), F.R(8.5f), Theme.StormBlue, b, StringAlignment.Near, StringAlignment.Center);
            }
            else if (column == "deliverable")
            {
                string first = !string.IsNullOrEmpty(item.Title) ? item.Title : Shorten(item.Brief, 60);
                Painter.DrawText(g, first, F.M(10.5f), Theme.InkBlue, top, StringAlignment.Near, StringAlignment.Center);

                bool sentBack = !string.IsNullOrEmpty(item.ReviewNote) && (item.Status == DeliverableStatus.InEditing || item.Status == DeliverableStatus.Approved);
                if (sentBack)
                {
                    Painter.DrawText(g, "Sent back: " + Shorten(item.ReviewNote, 70), F.R(8.5f), Theme.RedText, bottom, StringAlignment.Near, StringAlignment.Center);
                }
                else
                {
                    string second = item.PlatformNames();
                    if (item.Status == DeliverableStatus.CaptionReview && !string.IsNullOrEmpty(item.Caption)) second += "  -  " + Shorten(item.Caption, 50);
                    if (item.Status == DeliverableStatus.Scheduled) second += PostText(item);
                    Painter.DrawText(g, second, F.R(8.5f), Theme.StormBlue, bottom, StringAlignment.Near, StringAlignment.Center);
                }
            }
            else if (column == "team" && !_staff)
            {
                Painter.DrawText(g, FirstName(item.VideographerName) + " (film)  -  " + FirstName(item.EditorName) + " (edit)", F.R(9.5f), Theme.InkBlue, top, StringAlignment.Near, StringAlignment.Center);
                Painter.DrawText(g, FirstName(item.SocialMediaManagerName) + " (captions)", F.R(8.5f), Theme.StormBlue, bottom, StringAlignment.Near, StringAlignment.Center);
            }
            else if (column == "team")
            {
                // Staff: the step they can do next
                RowAction step = ActionsFor(item).FirstOrDefault(a => a.Kind == ButtonKind.Primary);
                if (step != null) Painter.DrawText(g, step.Label, F.M(10.5f), Theme.Base, text, StringAlignment.Near, StringAlignment.Center);
                else Painter.DrawText(g, item.Status == DeliverableStatus.Scheduled ? "Done" : "Waiting", F.R(10.5f), Theme.StormBlue, text, StringAlignment.Near, StringAlignment.Center);
            }
            else if (column == "status")
            {
                Color back, fore;
                Painter.DeliverableStatusColors(item.Status.ToString(), out back, out fore);
                Painter.DrawBadge(g, cell, TextUtil.Humanize(item.Status.ToString()), back, fore);
            }
            else if (column == "due")
            {
                Painter.DrawText(g, item.DueDate.HasValue ? item.DueDate.Value.ToString("MMM d, yyyy") : "-", F.R(10.5f), Theme.StormBlue,
                                 text, StringAlignment.Near, StringAlignment.Center);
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

        private async void Grid_CellMouseClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            RowAction action = HitTest(e.ColumnIndex, e.RowIndex, e.X, e.Y);
            if (action == null) return;
            await RunActionAsync(_shown[e.RowIndex], action.Id);
        }

        private async Task RunActionAsync(Deliverable item, string id)
        {
            switch (id)
            {
                case "SubmitFootage":
                case "SubmitEdit":
                case "SubmitCaption":
                    using (var dialog = new DeliverableActionDialog(_client, item, id))
                    {
                        if (dialog.ShowDialog(FindForm()) == DialogResult.OK) await LoadAsync();
                    }
                    break;

                case "RejectVideo":
                case "RejectCaption":
                    using (var dialog = new DeliverableReviewDialog(_client, item, id))
                    {
                        if (dialog.ShowDialog(FindForm()) == DialogResult.OK) await LoadAsync();
                    }
                    break;

                case "StartEditing":
                case "ApproveVideo":
                case "ApproveCaption":
                    var result = await _client.ActAsync(item.DeliverableId, id, null, null);
                    if (!IsAlive) return;
                    if (!result.Success) ShowError(result.Error, "Production");
                    await LoadAsync();
                    break;

                case "Open":
                    LinkUtil.Open(BestLink(item));
                    break;

                case "Edit":
                    await OpenAssignDialogAsync(item);
                    break;

                case "Delete":
                    if (MessageBox.Show("Delete this deliverable? This cannot be undone.", "Delete deliverable", MessageBoxButtons.YesNo) != DialogResult.Yes)
                        return;
                    var deleted = await _client.DeleteAsync(item.DeliverableId);
                    if (!IsAlive) return;
                    if (!deleted.Success) ShowError(deleted.Error, "Delete deliverable");
                    await LoadAsync();
                    break;
            }
        }

        // ---------- data ----------
        private async Task LoadAsync()
        {
            int id = BeginLoad();
            var result = await _client.ListAsync(App.BranchId);
            if (!IsLatest(id)) return;

            if (!result.Success)
            {
                ShowError(result.Error, "Production");
                return;
            }

            _all = result.Data ?? new List<Deliverable>();
            ApplyFilter();
        }

        public Task RefreshAsync()
        {
            return RunAsync(LoadAsync, "Production");
        }

        public void SetSearch(string text)
        {
            txtSearch.Text = text;
        }

        private void ApplyFilter()
        {
            if (!IsUsable(grid)) return;

            string term = txtSearch.Text.Trim();
            bool needsMe = cboStatus.SelectedIndex == 1;
            DeliverableStatus? status = cboStatus.SelectedIndex > 1 ? (DeliverableStatus?)StatusNames[cboStatus.SelectedIndex - 2] : null;

            var filtered = _all
                .Where(x => term == ""
                    || (x.CustomerName != null && x.CustomerName.IndexOf(term, StringComparison.OrdinalIgnoreCase) >= 0)
                    || (x.Title != null && x.Title.IndexOf(term, StringComparison.OrdinalIgnoreCase) >= 0)
                    || (x.Brief != null && x.Brief.IndexOf(term, StringComparison.OrdinalIgnoreCase) >= 0))
                .Where(x => status == null || x.Status == status)
                .Where(x => !needsMe || NeedsMe(x))
                .ToList();
            _shown = _pager.Slice(filtered);

            grid.Rows.Clear();
            if (_shown.Count > 0) grid.Rows.Add(_shown.Count);
            grid.ClearSelection();

            int waiting = _all.Count(x => NeedsMe(x));
            lblCardCount.Text = _all.Count + (_staff ? " tasks, " + waiting + " need your action" : " deliverables, " + waiting + " waiting for your review");
            lblFooter.Text = _pager.Summary("deliverables");
        }

        // ---------- add and edit ----------
        private async Task OpenAssignDialogAsync(Deliverable existing)
        {
            using (var dialog = new DeliverableDialog(_client, new ContentRequestClient(App.Api), existing, null))
            {
                if (dialog.ShowDialog(FindForm()) == DialogResult.OK)
                    await LoadAsync();
            }
        }
    }
}