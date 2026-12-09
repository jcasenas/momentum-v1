using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using MomentumCRM.Forms;
using MomentumCRM.Helpers;
using MomentumCRM.Models;
using MomentumCRM.Services;
using MomentumCRM.UIComponents;

namespace MomentumCRM.UserControls
{
    // The Admin's notices about overdue payments. A reminder is information. A pause or termination notice waits for the
    // Admin to approve it (Momentum then pauses the work or ends the contract) or dismiss it.
    public partial class NotificationsScreen : ScreenBase, IRefreshable
    {
        // The bell in the top bar listens to this
        public static event Action<int> UnreadCountChanged;

        private static readonly string[] ShowOptions = { "Needs my decision", "Everything" };

        private NotificationClient _client;
        private PagerBar _pager;
        private List<NotificationDto> _all = new List<NotificationDto>();
        private List<NotificationDto> _shown = new List<NotificationDto>();

        public NotificationsScreen()
        {
            InitializeComponent();

            lblTitle.Font = F.B(21f);
            lblTitle.ForeColor = Theme.InkBlue;

            if (IsDesignTime) return;

            _client = new NotificationClient(App.Api);

            bool admin = App.Session.Role == "Admin";
            btnCheck.Visible = admin;   // the overdue check is the Admin's
            lblSubtitle.Text = admin ? "Overdue payments and void requests that need your decision." : "Answers to your payment void requests.";
            _pager = new PagerBar();
            lblFooter.Controls.Add(_pager);
            _pager.PageChanged += (s, e) => ApplyFilter();

            cboShow.Items.AddRange(ShowOptions);
            cboShow.SelectedIndex = 0;
            cboShow.SelectedIndexChanged += async (s, e) => { _pager.Reset(); await RunAsync(LoadAsync, "Notifications"); };

            btnCheck.Click += async (s, e) => await RunAsync(CheckNowAsync, "Notifications");

            grid.CellPainting += Grid_CellPainting;
            grid.CellMouseClick += Grid_CellMouseClick;
            grid.CellMouseMove += (s, e) => grid.Cursor = HitTest(e.ColumnIndex, e.RowIndex, e.X, e.Y) != null ? Cursors.Hand : Cursors.Default;
            grid.CellMouseLeave += (s, e) => grid.Cursor = Cursors.Default;

            Load += async (s, e) => await RunAsync(LoadAsync, "Notifications");
            ApplyFilter();
        }

        public Task RefreshAsync()
        {
            return RunAsync(LoadAsync, "Notifications");
        }

        private async Task LoadAsync()
        {
            int id = BeginLoad();
            var result = await _client.ListAsync(cboShow.SelectedIndex == 0, App.BranchId);
            if (!IsLatest(id)) return;

            if (!result.Success) { ShowError(result.Error, "Notifications"); return; }
            _all = result.Data ?? new List<NotificationDto>();
            ApplyFilter();

            // Opening the page counts as reading it. What is still waiting stays in the list.
            var read = await _client.MarkAllReadAsync();
            if (IsAlive && read.Success && UnreadCountChanged != null) UnreadCountChanged(0);
        }

        private async Task CheckNowAsync()
        {
            var result = await _client.CheckNowAsync();
            if (!IsAlive) return;

            if (!result.Success) { ShowError(result.Error, "Notifications"); return; }
            MessageBox.Show(FindForm(), result.Data == 0 ? "No new overdue payments need your attention." : result.Data + " new notice(s) were added.", "Notifications");
            await LoadAsync();
        }

        private void ApplyFilter()
        {
            if (!IsUsable(grid)) return;

            _shown = _pager.Slice(_all);
            grid.Rows.Clear();
            if (_shown.Count > 0) grid.Rows.Add(_shown.Count);
            grid.ClearSelection();

            int open = _all.Count(x => x.Status == "Open");
            lblCardCount.Text = _all.Count + (_all.Count == 1 ? " notice" : " notices") + "  -  " + open + " waiting for you";
            lblFooter.Text = _pager.Summary("records");
        }

        // ---------- painting ----------
        private static string TypeText(NotificationDto x)
        {
            return x.Type == "TerminatePending" ? "End contract" : x.Type == "PausePending" ? "Pause work"
                 : x.Type == "VoidRequested" ? "Void request" : x.Type == "VoidApproved" ? "Void approved" : x.Type == "VoidRejected" ? "Void rejected" : "Reminder";
        }

        private void Grid_CellPainting(object sender, DataGridViewCellPaintingEventArgs e)
        {
            if (e.ColumnIndex < 0 || e.RowIndex < 0 || e.RowIndex >= _shown.Count) return;
            e.Handled = true;

            e.PaintBackground(e.CellBounds, true);
            Graphics g = e.Graphics;
            Painter.Prepare(g);
            Rectangle b = e.CellBounds;
            string column = grid.Columns[e.ColumnIndex].Name;
            NotificationDto x = _shown[e.RowIndex];

            using (var pen = new Pen(Theme.Frost))
                g.DrawLine(pen, b.Left, b.Bottom - 1, b.Right, b.Bottom - 1);

            var text = new Rectangle(b.X + 12, b.Y, b.Width - 16, b.Height - 1);

            if (column == "type")
            {
                if (x.Type == "TerminatePending") Painter.DrawBadge(g, b, TypeText(x), Theme.RedTint, Theme.RedText);
                else if (x.Type == "PausePending" || x.Type == "VoidRequested") Painter.DrawBadge(g, b, TypeText(x), Theme.AmberTint, Theme.AmberText);
                else if (x.Type == "VoidApproved") Painter.DrawBadge(g, b, TypeText(x), Theme.GreenTint, Theme.GreenText);
                else if (x.Type == "VoidRejected") Painter.DrawBadge(g, b, TypeText(x), Theme.RedTint, Theme.RedText);
                else Painter.DrawBadge(g, b, TypeText(x), Theme.BlueTint, Theme.Base);
            }
            else if (column == "customer")
            {
                Painter.DrawText(g, x.CustomerName ?? "", x.IsRead ? F.R(10.5f) : F.B(10.5f), Theme.InkBlue, text, StringAlignment.Near, StringAlignment.Center);
            }
            else if (column == "message")
            {
                TextRenderer.DrawText(g, x.Message ?? "", F.R(9.5f), text, Theme.InkBlue,
                                      TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.WordBreak | TextFormatFlags.EndEllipsis);
            }
            else if (column == "date")
            {
                string when = DateTime.SpecifyKind(x.CreatedAt, DateTimeKind.Utc).ToLocalTime().ToString("MMM d, yyyy");
                Painter.DrawText(g, when, F.R(9.5f), Theme.StormBlue, text, StringAlignment.Near, StringAlignment.Center);
            }
            else if (column == "actions")
            {
                if (x.Status == "Open")
                {
                    Rectangle approve, dismiss;
                    ActionRects(b.Width, b.Height, x, out approve, out dismiss);
                    if (!approve.IsEmpty)
                    {
                        approve.Offset(b.X, b.Y);
                        Painter.DrawButton(g, approve, x.Type == "TerminatePending" ? "End it" : x.Type == "VoidRequested" ? "Approve" : "Pause", x.Type == "TerminatePending" ? ButtonKind.Danger : ButtonKind.Primary, false, true, F.B(9f));
                    }
                    dismiss.Offset(b.X, b.Y);
                    string dismissText = x.Type == "VoidRequested" ? "Reject"
                                       : (x.Type == "PaymentReminder" || x.Type == "VoidApproved" || x.Type == "VoidRejected") ? "Noted" : "Dismiss";
                    Painter.DrawButton(g, dismiss, dismissText, ButtonKind.Outline, false, true, F.B(9f));
                }
                else
                {
                    string label = x.Status == "Approved" ? "Approved"
                                 : x.Status == "Dismissed" ? (x.Type == "VoidRequested" ? "Rejected" : "Dismissed") : "Settled";
                    Color back = x.Status == "Approved" ? Theme.GreenTint : Theme.Frost;
                    Color fore = x.Status == "Approved" ? Theme.GreenText : Theme.StormBlue;
                    Painter.DrawBadge(g, b, label, back, fore);
                }
            }
        }

        // The buttons sit at the right of an Open row. A reminder only has "Noted".
        private static void ActionRects(int cellWidth, int cellHeight, NotificationDto x, out Rectangle approve, out Rectangle dismiss)
        {
            int top = (cellHeight - 30) / 2;
            dismiss = new Rectangle(cellWidth - 16 - 84, top, 84, 30);
            bool decides = x.Type == "PausePending" || x.Type == "TerminatePending" || x.Type == "VoidRequested";
            approve = decides ? new Rectangle(dismiss.X - 8 - 78, top, 78, 30) : Rectangle.Empty;
        }

        // "approve", "dismiss" or null
        private string HitTest(int col, int row, int x, int y)
        {
            if (col < 0 || row < 0 || row >= _shown.Count || grid.Columns[col].Name != "actions") return null;
            NotificationDto n = _shown[row];
            if (n.Status != "Open") return null;

            var cell = grid.GetCellDisplayRectangle(col, row, false);
            Rectangle approve, dismiss;
            ActionRects(cell.Width, cell.Height, n, out approve, out dismiss);
            var p = new Point(x, y);
            if (!approve.IsEmpty && approve.Contains(p)) return "approve";
            if (dismiss.Contains(p)) return "dismiss";
            return null;
        }

        private async void Grid_CellMouseClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            string hit = HitTest(e.ColumnIndex, e.RowIndex, e.X, e.Y);
            if (hit == null) return;

            NotificationDto n = _shown[e.RowIndex];
            if (hit == "approve") await RunAsync(() => ApproveAsync(n), "Notifications");
            else await RunAsync(() => DismissAsync(n), "Notifications");
        }

        private async Task ApproveAsync(NotificationDto n)
        {
            if (n.Type == "VoidRequested") { await ApproveVoidAsync(n); return; }

            string message;
            if (n.Type == "TerminatePending")
                message = "End the agreement with " + n.CustomerName + "?\n\nTheir contract becomes Terminated, their retainers Cancelled and the customer Churned. "
                        + "What they owe stays on record. This is hard to undo.";
            else
                message = "Pause the work for " + n.CustomerName + "?\n\nTheir retainer and customer record become Paused, and new requests and production steps are blocked. "
                        + "Recording their payment resumes everything.";

            if (MessageBox.Show(FindForm(), message, "Notifications", MessageBoxButtons.YesNo, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button2) != DialogResult.Yes)
                return;

            var result = await _client.ApproveAsync(n.NotificationId);
            if (!IsAlive) return;

            if (!result.Success) ShowError(result.Error, "Notifications");
            await LoadAsync();
        }

        // The Admin approves a Manager's request: the payment is voided with the Manager's reason
        private async Task ApproveVoidAsync(NotificationDto n)
        {
            if (!n.PaymentId.HasValue) return;
            string question = n.Message + "\n\nApprove and void this payment? You will be recorded as the one who voided it.";
            if (MessageBox.Show(FindForm(), question, "Void request", MessageBoxButtons.YesNo, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button2) != DialogResult.Yes)
                return;

            var result = await new PaymentClient(App.Api).ApproveVoidAsync(n.PaymentId.Value);
            if (!IsAlive) return;

            if (!result.Success) ShowError(result.Error, "Void request");
            await LoadAsync();
        }

        // The Admin rejects it, and says why. The Manager is told.
        private async Task RejectVoidAsync(NotificationDto n)
        {
            if (!n.PaymentId.HasValue) return;

            string reason;
            using (var dialog = new VoidReasonDialog("Reject void request", n.Message + "\n\nTell the Manager why it is rejected.", "Reject"))
            {
                if (dialog.ShowDialog(FindForm()) != DialogResult.OK) return;
                reason = dialog.Reason;
            }

            var result = await new PaymentClient(App.Api).RejectVoidAsync(n.PaymentId.Value, reason);
            if (!IsAlive) return;

            if (!result.Success) ShowError(result.Error, "Void request");
            await LoadAsync();
        }

        private async Task DismissAsync(NotificationDto n)
        {
            if (n.Type == "VoidRequested") { await RejectVoidAsync(n); return; }

            var result = await _client.DismissAsync(n.NotificationId);
            if (!IsAlive) return;

            if (!result.Success) ShowError(result.Error, "Notifications");
            await LoadAsync();
        }
    }
}