using System;
using System.Collections.Generic;
using System.ComponentModel;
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
    public partial class PaymentsScreen : ScreenBase, IRefreshable, ISearchable
    {
        private static readonly string[] StatusFilter = { "All statuses", "Pending", "Overdue", "Void requested", "Paid", "Voided" };

        // An Admin voids a payment at once (with a reason). A Manager only asks, and the Admin approves. The API enforces both.
        private static bool IsAdmin { get { return App.Session.Role == "Admin"; } }
        private static bool CanVoid { get { return App.Session.Role == "Admin" || App.Session.Role == "Manager"; } }

        private enum ActionKind { None, View, Void, Review }

        private PaymentClient _client;
        private PaymentPolicyClient _policyClient;
        private readonly Dictionary<string, OverdueDto> _late = new Dictionary<string, OverdueDto>();
        private PagerBar _pager;
        private List<PaymentDto> _allPayments = new List<PaymentDto>();
        private List<PaymentDto> _shown = new List<PaymentDto>();

        public PaymentsScreen()
        {
            InitializeComponent();

            if (IsDesignTime) return;

            _client = new PaymentClient(App.Api);
            _policyClient = new PaymentPolicyClient(App.Api);
            _pager = new PagerBar();
            lblFooter.Controls.Add(_pager);
            _pager.PageChanged += (s, e) => ApplyFilter();

            NativeMethods.SetCue(txtSearch, "Search by customer...");
            cboStatus.Items.AddRange(StatusFilter);
            cboStatus.SelectedIndex = 0;

            btnRecord.Click += async (s, e) => await OpenDialogAsync(null);
            txtSearch.TextChanged += (s, e) => { _pager.Reset(); ApplyFilter(); };
            cboStatus.SelectedIndexChanged += (s, e) => { _pager.Reset(); ApplyFilter(); };

            grid.CellPainting += Grid_CellPainting;
            grid.CellMouseClick += Grid_CellMouseClick;
            grid.CellMouseMove += (s, e) => grid.Cursor = HitTestAction(e.ColumnIndex, e.RowIndex, e.X, e.Y) != ActionKind.None ? Cursors.Hand : Cursors.Default;
            grid.CellMouseLeave += (s, e) => grid.Cursor = Cursors.Default;

            Load += async (s, e) => await RunAsync(LoadAllAsync, "Payments");
            ApplyFilter();
        }

        private async Task LoadAllAsync()
        {
            // Use LedgerAsync, which returns a PaymentLedgerDto
            int id = BeginLoad();
            var result = await _client.LedgerAsync(App.BranchId);
            if (!IsLatest(id)) return;

            if (!result.Success)
            {
                ShowError(result.Error, "Payments");
                return;
            }

            // Extract the list of payments from the ledger
            _allPayments = result.Data?.Payments ?? new List<PaymentDto>();

            // Late payments (the lapse policy): the oldest unpaid month of each retainer. Months before this one
            // have no row in the ledger yet, so they are added here as Pending rows.
            var late = await _policyClient.OverdueAsync(App.BranchId);
            if (!IsLatest(id)) return;

            _late.Clear();
            if (late.Success && late.Data != null)
            {
                foreach (OverdueDto o in late.Data)
                {
                    _late[LateKey(o.RetainerId, o.ForMonth)] = o;
                    if (!_allPayments.Any(p => p.RetainerId == o.RetainerId && p.ForMonth == o.ForMonth && p.Status != "Voided"))
                        _allPayments.Add(new PaymentDto { PaymentId = 0, RetainerId = o.RetainerId, CustomerId = o.CustomerId, CustomerName = o.CustomerName, ForMonth = o.ForMonth, Amount = o.Amount, Status = "Pending" });
                }
                _allPayments = _allPayments
                    .OrderByDescending(p => p.ForMonth)
                    .ThenBy(p => p.Status == "Pending" ? 0 : 1)
                    .ThenByDescending(p => p.PaidDate)
                    .ToList();
            }

            ApplyFilter();
        }

        private void ApplyFilter()
        {
            if (!IsUsable(grid)) return;
            string term = txtSearch.Text.Trim();

            string status = cboStatus.SelectedIndex > 0 ? cboStatus.SelectedItem as string : null;

            var filtered = _allPayments
                .Where(x => term == "" || (x.CustomerName != null && x.CustomerName.IndexOf(term, StringComparison.OrdinalIgnoreCase) >= 0))
                .Where(x => status == null
                         || (status == "Overdue" ? LateFor(x) != null
                           : status == "Void requested" ? x.VoidRequested
                           : (x.Status ?? "Pending") == status))
                .ToList();
            _shown = _pager.Slice(filtered);

            grid.Rows.Clear();
            if (_shown.Count > 0) grid.Rows.Add(_shown.Count);
            grid.ClearSelection();

            lblCardCount.Text = filtered.Count + " of " + _allPayments.Count + " payments";
            lblFooter.Text = _pager.Summary("records");
        }

        private void Grid_CellPainting(object sender, DataGridViewCellPaintingEventArgs e)
        {
            if (e.ColumnIndex < 0 || e.RowIndex < 0 || e.RowIndex >= _shown.Count) return;
            e.Handled = true;

            e.PaintBackground(e.CellBounds, true);
            string column = grid.Columns[e.ColumnIndex].Name;
            PaymentDto item = _shown[e.RowIndex];

            string text = "";

            if (column == "customer")
                text = item.CustomerName ?? "—";
            else if (column == "month")
                text = item.ForMonth.ToString("MMMM yyyy");
            else if (column == "amount")
                text = "PHP " + item.Amount.ToString("N2");
            else if (column == "date")
                text = item.PaidDate.HasValue ? item.PaidDate.Value.ToString("MMM d, yyyy") : "—";
            else if (column == "status")
            {
                text = item.Status ?? "Pending";
                OverdueDto late = LateFor(item);
                if (late != null) { PaintLate(e, late); return; }
                if (item.VoidRequested) { PaintVoidRequested(e); return; }
            }
            else if (column == "actions")
            {
                PaintActions(e, item);
                return;
            }

            Rectangle b = e.CellBounds;
            using (var pen = new Pen(ColorTranslator.FromHtml("#E5E8F0")))
                e.Graphics.DrawLine(pen, b.Left, b.Bottom - 1, b.Right, b.Bottom - 1);

            var textBounds = new Rectangle(b.X + 12, b.Y, b.Width - 16, b.Height - 1);
            TextRenderer.DrawText(e.Graphics, text, grid.Font, textBounds, Color.Black, TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);
        }

        private static string LateKey(int retainerId, DateTime month)
        {
            return retainerId + "|" + month.ToString("yyyyMM");
        }

        // The late-payment details for a Pending row (null when it is not late)
        private OverdueDto LateFor(PaymentDto p)
        {
            OverdueDto late;
            return p.PaymentId == 0 && _late.TryGetValue(LateKey(p.RetainerId, p.ForMonth), out late) ? late : null;
        }

        // A Manager asked to void this payment and the Admin has not decided yet
        private void PaintVoidRequested(DataGridViewCellPaintingEventArgs e)
        {
            Rectangle b = e.CellBounds;
            using (var pen = new Pen(ColorTranslator.FromHtml("#E5E8F0")))
                e.Graphics.DrawLine(pen, b.Left, b.Bottom - 1, b.Right, b.Bottom - 1);

            Painter.Prepare(e.Graphics);
            Painter.DrawBadge(e.Graphics, b, "Void requested", Theme.AmberTint, Theme.AmberText);
        }

        // "Overdue (12 days)": grey while it is inside the grace period, amber from the reminder, red from the pause
        private void PaintLate(DataGridViewCellPaintingEventArgs e, OverdueDto late)
        {
            Rectangle b = e.CellBounds;
            using (var pen = new Pen(ColorTranslator.FromHtml("#E5E8F0")))
                e.Graphics.DrawLine(pen, b.Left, b.Bottom - 1, b.Right, b.Bottom - 1);

            string days = late.DaysOverdue + (late.DaysOverdue == 1 ? " day" : " days");
            string label = late.IsLapsePaused ? "Paused - " + days : (late.Stage == "None" ? "Late - " : "Overdue - ") + days;
            Color back, fore;
            if (late.IsLapsePaused || late.Stage == "Pause" || late.Stage == "Terminate") { back = Theme.RedTint; fore = Theme.RedText; }
            else if (late.Stage == "Reminder") { back = Theme.AmberTint; fore = Theme.AmberText; }
            else { back = Theme.Frost; fore = Theme.StormBlue; }

            Painter.Prepare(e.Graphics);
            Painter.DrawBadge(e.Graphics, b, label, back, fore);
        }

        // Every row has View. A Paid row has a second button: Void (Admin or Manager), or Review when a Manager's
        // void request is waiting (Admin only). It sits at the far right.
        private enum Second { None, Void, Review }

        private static Second SecondFor(PaymentDto p)
        {
            if (!IsPaid(p)) return Second.None;
            if (p.VoidRequested) return IsAdmin ? Second.Review : Second.None;
            return CanVoid ? Second.Void : Second.None;
        }

        private static void ActionRects(int cellWidth, int cellHeight, bool hasSecond, out Rectangle view, out Rectangle second)
        {
            int y = (cellHeight - 30) / 2;
            if (hasSecond)
            {
                second = new Rectangle(cellWidth - 16 - 64, y, 64, 30);
                view = new Rectangle(second.X - 8 - 56, y, 56, 30);
            }
            else
            {
                second = Rectangle.Empty;
                view = new Rectangle(cellWidth - 16 - 56, y, 56, 30);
            }
        }

        private static bool IsPaid(PaymentDto p) { return p.PaymentId > 0 && p.Status == "Paid"; }

        private void PaintActions(DataGridViewCellPaintingEventArgs e, PaymentDto item)
        {
            Rectangle b = e.CellBounds;
            using (var pen = new Pen(ColorTranslator.FromHtml("#E5E8F0")))
                e.Graphics.DrawLine(pen, b.Left, b.Bottom - 1, b.Right, b.Bottom - 1);

            Second kind = SecondFor(item);
            Rectangle view, second;
            ActionRects(b.Width, b.Height, kind != Second.None, out view, out second);
            view.Offset(b.X, b.Y);
            Painter.Prepare(e.Graphics);
            Painter.DrawButton(e.Graphics, view, "View", ButtonKind.Outline, false, true, F.B(9f));

            if (kind != Second.None)
            {
                second.Offset(b.X, b.Y);
                if (kind == Second.Void) Painter.DrawButton(e.Graphics, second, "Void", ButtonKind.Danger, false, true, F.B(9f));
                else Painter.DrawButton(e.Graphics, second, "Review", ButtonKind.Primary, false, true, F.B(9f));
            }
        }

        private ActionKind HitTestAction(int col, int row, int x, int y)
        {
            if (col < 0 || row < 0 || row >= _shown.Count || grid.Columns[col].Name != "actions") return ActionKind.None;

            Second kind = SecondFor(_shown[row]);
            var cell = grid.GetCellDisplayRectangle(col, row, false);
            Rectangle view, second;
            ActionRects(cell.Width, cell.Height, kind != Second.None, out view, out second);

            var point = new Point(x, y);
            if (view.Contains(point)) return ActionKind.View;
            if (second.Contains(point)) return kind == Second.Review ? ActionKind.Review : ActionKind.Void;
            return ActionKind.None;
        }

        private async void Grid_CellMouseClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            var action = HitTestAction(e.ColumnIndex, e.RowIndex, e.X, e.Y);
            if (action == ActionKind.View) ShowDetails(_shown[e.RowIndex]);
            else if (action == ActionKind.Void) await VoidAsync(_shown[e.RowIndex]);
            else if (action == ActionKind.Review) await ReviewAsync(_shown[e.RowIndex]);
        }

        private static string Local(DateTime? utc)
        {
            return utc.HasValue ? DateTime.SpecifyKind(utc.Value, DateTimeKind.Utc).ToLocalTime().ToString("MMM d, yyyy h:mm tt") : "-";
        }

        // The full story of one payment, including the due date and how late (or early) it was
        private void ShowDetails(PaymentDto item)
        {
            OverdueDto late = LateFor(item);
            DateTime today = DateTime.Today;
            DateTime due = late != null ? today.AddDays(-late.DaysOverdue) : item.ForMonth.Date;   // a retainer's first month is due on its start date

            string status = item.Status ?? "Pending";
            if (late != null)
            {
                string days = late.DaysOverdue + (late.DaysOverdue == 1 ? " day" : " days");
                status = late.IsLapsePaused ? "Pending - retainer paused, " + days + " late" : "Pending - " + days + " late";
            }

            if (item.VoidRequested) status = "Paid - void requested, waiting for the Admin";

            var fields = new List<KeyValuePair<string, string>>();
            fields.Add(new KeyValuePair<string, string>("Payment", item.PaymentId > 0 ? "PAY-" + item.PaymentId.ToString("0000") : "Not recorded yet"));
            fields.Add(new KeyValuePair<string, string>("Customer", item.CustomerName));
            if (item.RetainerId > 0) fields.Add(new KeyValuePair<string, string>("Retainer", "RET-" + item.RetainerId.ToString("0000")));
            if (!string.IsNullOrEmpty(item.TierName)) fields.Add(new KeyValuePair<string, string>("Tier", item.TierName));
            fields.Add(new KeyValuePair<string, string>("For month", item.ForMonth.ToString("MMMM yyyy")));
            fields.Add(new KeyValuePair<string, string>("Amount", "PHP " + item.Amount.ToString("N2")));
            fields.Add(new KeyValuePair<string, string>("Due date", due.ToString("MMM d, yyyy")));
            fields.Add(new KeyValuePair<string, string>("Date paid", item.PaidDate.HasValue ? item.PaidDate.Value.ToString("MMM d, yyyy") : "Not paid yet"));
            fields.Add(new KeyValuePair<string, string>("Status", status));
            if (!string.IsNullOrEmpty(item.RecordedByName)) fields.Add(new KeyValuePair<string, string>("Recorded by", item.RecordedByName));

            // Void: who asked, who voided it, when and why
            if (!string.IsNullOrEmpty(item.VoidRequestedByName))
            {
                fields.Add(new KeyValuePair<string, string>("Void requested by", item.VoidRequestedByName));
                fields.Add(new KeyValuePair<string, string>("Requested on", Local(item.VoidRequestedAt)));
                if (item.VoidRequested) fields.Add(new KeyValuePair<string, string>("Request reason", item.VoidRequestReason));
            }
            if (item.Status == "Voided")
            {
                fields.Add(new KeyValuePair<string, string>("Voided by", item.VoidedByName ?? "-"));
                fields.Add(new KeyValuePair<string, string>("Voided on", Local(item.VoidedAt)));
                fields.Add(new KeyValuePair<string, string>("Void reason", item.VoidReason ?? "-"));
            }

            if (item.PaidDate.HasValue)
            {
                int diff = (item.PaidDate.Value.Date - due).Days;
                fields.Add(new KeyValuePair<string, string>("Timing",
                    diff <= 0 ? "Paid on time" : "Paid " + diff + (diff == 1 ? " day" : " days") + " after the due date"));
            }

            if (late != null)
            {
                string stage = late.Stage == "Reminder" ? "Reminder stage (the Admin was notified)"
                             : late.Stage == "Pause" ? "Pause stage (waiting for the Admin to approve pausing work)"
                             : late.Stage == "Terminate" ? "Terminate stage (waiting for the Admin to decide on the contract)"
                             : "Within the grace period";
                fields.Add(new KeyValuePair<string, string>("Payment policy", stage));
            }

            using (var dialog = new ViewDialog("Payment details", fields))
                dialog.ShowDialog(FindForm());
            grid.ClearSelection();
        }

        // Admin: asks for a reason, then voids at once. Manager: asks for a reason, then sends a request to the Admin.
        private async Task VoidAsync(PaymentDto item)
        {
            bool admin = IsAdmin;
            string note = "Void the PHP " + item.Amount.ToString("N2") + " payment from " + item.CustomerName
                        + " for " + item.ForMonth.ToString("MMMM yyyy") + "?\n\n"
                        + (admin ? "It stays in the history as Voided, with your name and this reason. You can record that month again."
                                 : "The Admin has to approve this first. Until then the payment stays as it is.");

            string reason;
            using (var dialog = new VoidReasonDialog(admin ? "Void payment" : "Ask to void payment", note, admin ? "Void payment" : "Send request"))
            {
                if (dialog.ShowDialog(FindForm()) != DialogResult.OK) return;
                reason = dialog.Reason;
            }

            var result = admin ? await _client.VoidAsync(item.PaymentId, reason) : await _client.RequestVoidAsync(item.PaymentId, reason);
            if (!IsAlive) return;

            if (!result.Success)
            {
                ShowError(result.Error, "Void payment");
                return;
            }

            if (!admin)
                MessageBox.Show(FindForm(), "Your request was sent to the Admin. You will get a notice when they decide.", "Void payment");

            await LoadAllAsync();
        }

        // Admin: approve (the payment is voided, with the Manager's reason) or reject (with a reason; the Manager is told)
        private async Task ReviewAsync(PaymentDto item)
        {
            string who = string.IsNullOrEmpty(item.VoidRequestedByName) ? "A Manager" : item.VoidRequestedByName;
            string msg = who + " asked to void the PHP " + item.Amount.ToString("N2") + " payment from " + item.CustomerName
                       + " for " + item.ForMonth.ToString("MMMM yyyy") + ".\n\nReason: " + item.VoidRequestReason
                       + "\n\nYes = approve and void it\nNo = reject the request\nCancel = decide later";
            DialogResult answer = MessageBox.Show(FindForm(), msg, "Void request", MessageBoxButtons.YesNoCancel, MessageBoxIcon.Question, MessageBoxDefaultButton.Button3);
            if (answer == DialogResult.Cancel) return;

            ApiResponse<object> result;
            if (answer == DialogResult.Yes)
            {
                result = await _client.ApproveVoidAsync(item.PaymentId);
            }
            else
            {
                string reason;
                using (var dialog = new VoidReasonDialog("Reject void request", "Tell " + who + " why the request is rejected.", "Reject"))
                {
                    if (dialog.ShowDialog(FindForm()) != DialogResult.OK) return;
                    reason = dialog.Reason;
                }
                result = await _client.RejectVoidAsync(item.PaymentId, reason);
            }
            if (!IsAlive) return;

            if (!result.Success)
            {
                ShowError(result.Error, "Void request");
                return;
            }

            await LoadAllAsync();
        }

        private async Task OpenDialogAsync(PaymentDto existing)
        {
            using (var dialog = new PaymentDialog(_client, existing))
            {
                if (dialog.ShowDialog(FindForm()) == DialogResult.OK)
                    await LoadAllAsync();
            }
        }

        public Task RefreshAsync() => RunAsync(LoadAllAsync, "Payments");
        public void SetSearch(string text) => txtSearch.Text = text;
    }
}