using MomentumCRM.domain.entities;
using MomentumCRM.domain.enums;
using MomentumCRM.Forms;
using MomentumCRM.Helpers;
using MomentumCRM.Models;
using MomentumCRM.Services;
using MomentumCRM.UIComponents;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace MomentumCRM.UserControls
{
    public partial class RetainersContractsScreen : ScreenBase, IRefreshable, ISearchable, IPresetScreen
    {
        private enum View { Retainers, Contracts, Tiers }
        private enum ActionKind { None, View, Edit, Archive, Restore }

        private AgreementClient _client;
        private CustomerClient _customers;
        private View[] _views;
        private string[] _tabNames;
        private View _view = View.Retainers;

        private List<Retainer> _retainers = new List<Retainer>();
        private List<Contract> _contracts = new List<Contract>();
        private List<RetainerTier> _tiers = new List<RetainerTier>();
        private List<Retainer> _shownRetainers = new List<Retainer>();
        private List<Contract> _shownContracts = new List<Contract>();
        private List<RetainerTier> _shownTiers = new List<RetainerTier>();

        // Archived records are loaded only when the "Archived" status is picked
        private List<Retainer> _arcRetainers = new List<Retainer>();
        private List<Contract> _arcContracts = new List<Contract>();
        private List<RetainerTier> _arcTiers = new List<RetainerTier>();
        private bool _arcLoaded;

        private PagerBar _pager;
        private bool _presetExpiring;   // sent by the Dashboard: contracts expiring soon
        private static readonly string[] ExpiryFilter = { "All expiry dates", "Expiring soon", "Expiring later" };
        private const int SoonDays = 30;

        public RetainersContractsScreen()
        {
            InitializeComponent();

            // In a Label, "&" marks a keyboard shortcut and is swallowed ("Retainers & Contracts" showed as "Retainers  Contracts"). Show it literally.
            ShowAmpersandsLiterally(this);

            if (IsDesignTime) return;

            _client = new AgreementClient(App.Api);
            _customers = new CustomerClient(App.Api);
            _pager = new PagerBar();
            lblFooter.Controls.Add(_pager);
            _pager.PageChanged += (s, e) => ApplyFilter();

            if (App.Session.Role == "Admin")
            {
                _views = new[] { View.Retainers, View.Contracts, View.Tiers };
                _tabNames = new[] { "Retainers", "Contracts", "Tiers" };
            }
            else
            {
                _views = new[] { View.Retainers, View.Contracts };
                _tabNames = new[] { "Retainers", "Contracts" };
            }

            tabs.SetTabs(_tabNames, new int[_tabNames.Length]);
            tabs.SelectedIndexChanged += (s, e) => SelectTab(tabs.SelectedIndex);
            cboExpiry.Items.AddRange(ExpiryFilter);
            cboExpiry.SelectedIndex = 0;
            SelectTab(0);

            NativeMethods.SetCue(txtSearch, "Search by customer or tier...");

            btnAdd.Click += async (s, e) => await OpenDialogAsync(null);
            txtSearch.TextChanged += (s, e) => { _pager.Reset(); ApplyFilter(); };
            cboStatus.SelectedIndexChanged += async (s, e) => await StatusChangedAsync();
            cboExpiry.SelectedIndexChanged += (s, e) => { _pager.Reset(); ApplyFilter(); };

            grid.CellPainting += Grid_CellPainting;
            grid.CellMouseClick += Grid_CellMouseClick;
            grid.CellMouseMove += Grid_CellMouseMove;
            grid.CellMouseLeave += (s, e) => grid.Cursor = Cursors.Default;

            Load += async (s, e) => { UsePreset(); await RunAsync(LoadAllAsync, "Retainers & Contracts"); };
        }

        // Managers can only read contracts; Admins create and update them.
        private bool ReadOnlyView { get { return _view == View.Contracts && App.Session.Role == "Manager"; } }

        private bool ShowingArchived { get { return cboStatus.SelectedItem as string == "Archived"; } }

        private async Task StatusChangedAsync()
        {
            _pager.Reset();
            if (ShowingArchived && !_arcLoaded)
            {
                await RunAsync(LoadArchivedAsync, "Retainers & Contracts");
                return;
            }
            ApplyFilter();
        }

        private async Task LoadArchivedAsync()
        {
            string error = null;

            var retainers = await _client.RetainersAsync(App.BranchId, true);
            if (!IsAlive) return;
            if (!retainers.Success) error = retainers.Error;
            _arcRetainers = retainers.Data ?? new List<Retainer>();

            var contracts = await _client.ContractsAsync(App.BranchId, true);
            if (!IsAlive) return;
            if (!contracts.Success && error == null) error = contracts.Error;
            _arcContracts = contracts.Data ?? new List<Contract>();

            if (Array.IndexOf(_views, View.Tiers) >= 0)
            {
                var tiers = await _client.TiersAsync(false, true);
                if (!IsAlive) return;
                if (!tiers.Success && error == null) error = tiers.Error;
                _arcTiers = tiers.Data ?? new List<RetainerTier>();
            }

            _arcLoaded = true;
            ApplyFilter();
            if (error != null) ShowError(error, "Retainers & Contracts");
        }

        private static void ShowAmpersandsLiterally(Control parent)
        {
            foreach (Control c in parent.Controls)
            {
                var label = c as Label;
                if (label != null) label.UseMnemonic = false;
                ShowAmpersandsLiterally(c);
            }
        }

        private void SelectTab(int index)
        {
            _view = _views[index];
            btnAdd.Text = _view == View.Retainers ? "+ Add retainer" : _view == View.Contracts ? "+ Add contract" : "+ Add tier";
            btnAdd.Visible = !ReadOnlyView;
            BuildColumns();
            ResetFilters();
        }

        private void UpdateTabs()
        {
            var counts = new int[_views.Length];
            for (int i = 0; i < _views.Length; i++)
            {
                counts[i] = _views[i] == View.Retainers ? _retainers.Count
                          : _views[i] == View.Contracts ? _contracts.Count
                          : _tiers.Count;
            }

            tabs.SetTabs(_tabNames, counts);
        }

        private async Task LoadAllAsync()
        {
            string error = null;
            _arcLoaded = false;

            var retainers = await _client.RetainersAsync(App.BranchId);
            if (!IsAlive) return;
            if (!retainers.Success) error = retainers.Error;
            _retainers = retainers.Data ?? new List<Retainer>();

            var contracts = await _client.ContractsAsync(App.BranchId);
            if (!IsAlive) return;
            if (!contracts.Success && error == null) error = contracts.Error;
            _contracts = contracts.Data ?? new List<Contract>();

            if (Array.IndexOf(_views, View.Tiers) >= 0)
            {
                var tiers = await _client.TiersAsync(false);
                if (!IsAlive) return;
                if (!tiers.Success && error == null) error = tiers.Error;
                _tiers = tiers.Data ?? new List<RetainerTier>();
            }

            UpdateTabs();
            if (ShowingArchived) await LoadArchivedAsync();
            else ApplyFilter();
            if (error != null) ShowError(error, "Retainers & Contracts");
        }

        private void ResetFilters()
        {
            _pager.Reset();
            txtSearch.Clear();
            cboStatus.Items.Clear();
            cboStatus.Items.Add("All statuses");
            if (_view == View.Retainers) cboStatus.Items.AddRange(new object[] { "Active", "Paused", "Cancelled", "Archived" });
            else if (_view == View.Contracts) cboStatus.Items.AddRange(new object[] { "Active", "Expired", "Terminated", "Archived" });
            else cboStatus.Items.AddRange(new object[] { "Active", "Inactive", "Archived" });
            cboStatus.SelectedIndex = 0;
            cboExpiry.Visible = _view == View.Contracts;
            cboExpiry.SelectedIndex = 0;
            ApplyFilter();
        }

        private void ApplyFilter()
        {
            if (!IsUsable(grid)) return;
            string term = txtSearch.Text.Trim();
            bool archived = ShowingArchived;
            string status = cboStatus.SelectedIndex > 0 && !archived ? cboStatus.SelectedItem as string : null;
            if (archived && !_arcLoaded) return;
            var retainerSource = archived ? _arcRetainers : _retainers;
            var contractSource = archived ? _arcContracts : _contracts;
            var tierSource = archived ? _arcTiers : _tiers;
            int total;

            if (_view == View.Retainers)
            {
                _shownRetainers = retainerSource
                    .Where(x => term == "" || Has(x.CustomerName, term) || Has(x.TierName, term))
                    .Where(x => status == null || x.Status.ToString() == status)
                    .ToList();
                total = retainerSource.Count;
            }
            else if (_view == View.Contracts)
            {
                int expiry = archived ? 0 : cboExpiry.SelectedIndex;   // 1 = expiring soon, 2 = expiring later (Active contracts only)
                DateTime today = DateTime.Today;
                DateTime limit = today.AddDays(SoonDays);
                var contractQuery = contractSource
                    .Where(x => term == "" || Has(x.CustomerName, term))
                    .Where(x => status == null || x.Status.ToString() == status);
                if (expiry == 1) contractQuery = contractQuery.Where(x => x.Status == ContractStatus.Active && x.ExpiryDate.Date <= limit).OrderBy(x => x.ExpiryDate);
                else if (expiry == 2) contractQuery = contractQuery.Where(x => x.Status == ContractStatus.Active && x.ExpiryDate.Date > limit).OrderBy(x => x.ExpiryDate);
                _shownContracts = contractQuery.ToList();
                total = contractSource.Count;
            }
            else
            {
                _shownTiers = tierSource
                    .Where(x => term == "" || Has(x.Name, term))
                    .Where(x => status == null || (x.IsActive ? "Active" : "Inactive") == status)
                    .ToList();
                total = tierSource.Count;
            }

            int filtered = ShownCount();
            if (_view == View.Retainers) _shownRetainers = _pager.Slice(_shownRetainers);
            else if (_view == View.Contracts) _shownContracts = _pager.Slice(_shownContracts);
            else _shownTiers = _pager.Slice(_shownTiers);

            grid.Rows.Clear();
            int shown = ShownCount();
            if (shown > 0) grid.Rows.Add(shown);
            grid.ClearSelection();

            string name = _tabNames[Array.IndexOf(_views, _view)].ToLower();
            lblCardCount.Text = filtered + " of " + total + " " + name;
            lblFooter.Text = _pager.Summary("records");
        }

        private static bool Has(string text, string term) => text != null && text.IndexOf(term, StringComparison.OrdinalIgnoreCase) >= 0;

        private void BuildColumns()
        {
            grid.Rows.Clear();
            grid.Columns.Clear();

            if (_view == View.Retainers)
            {
                AddColumn("customer", "Customer", 26);
                AddColumn("tier", "Tier", 13);
                AddColumn("fee", "Monthly fee", 14);
                AddColumn("promotion", "Promotion", 13);
                AddColumn("start", "Start date", 13);
                AddColumn("end", "End date", 13);
                AddColumn("status", "Status", 12);
            }
            else if (_view == View.Contracts)
            {
                AddColumn("customer", "Customer", 28);
                AddColumn("version", "Version", 10);
                AddColumn("signed", "Signed", 16);
                AddColumn("expiry", "Expiry", 18);
                AddColumn("status", "Status", 18);
            }
            else
            {
                AddColumn("name", "Tier", 30);
                AddColumn("fee", "Monthly fee", 22);
                AddColumn("videos", "Videos per month", 22);
                AddColumn("status", "Status", 16);
            }

            // Always present: everyone can View, only editors get Edit / Archive (Restore when archived).
            grid.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "actions",
                HeaderText = "Actions",
                SortMode = DataGridViewColumnSortMode.NotSortable,
                AutoSizeMode = DataGridViewAutoSizeColumnMode.None,
                Width = ReadOnlyView ? 110 : 250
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

        private int ShownCount() => _view == View.Retainers ? _shownRetainers.Count : _view == View.Contracts ? _shownContracts.Count : _shownTiers.Count;

        private object ShownItem(int row)
        {
            return _view == View.Retainers ? (object)_shownRetainers[row]
                 : _view == View.Contracts ? (object)_shownContracts[row]
                 : _shownTiers[row];
        }

        // Managers see only "View" on contracts; archived rows get View / Restore; everyone else View / Edit / Archive.
        // "last" is the Archive or Restore button.
        private static void ActionRects(int cellWidth, int cellHeight, bool readOnly, bool archived,
                                        out Rectangle view, out Rectangle edit, out Rectangle last)
        {
            int y = (cellHeight - 30) / 2;
            if (readOnly)
            {
                view = new Rectangle(cellWidth - 16 - 56, y, 56, 30);
                edit = Rectangle.Empty;
                last = Rectangle.Empty;
                return;
            }

            last = new Rectangle(cellWidth - 16 - 74, y, 74, 30);
            if (archived)
            {
                edit = Rectangle.Empty;
                view = new Rectangle(last.X - 8 - 56, y, 56, 30);
                return;
            }

            edit = new Rectangle(last.X - 8 - 56, y, 56, 30);
            view = new Rectangle(edit.X - 8 - 56, y, 56, 30);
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

            if (e.RowIndex >= ShownCount()) return;

            using (var back = new SolidBrush(grid.Rows[e.RowIndex].Selected ? Theme.Frost : Color.White))
                g.FillRectangle(back, cell);
            using (var line = new Pen(Theme.Frost))
                g.DrawLine(line, cell.X, cell.Bottom - 1, cell.Right, cell.Bottom - 1);

            string column = grid.Columns[e.ColumnIndex].Name;

            if (column == "actions")
            {
                Rectangle view, edit, last;
                ActionRects(cell.Width, cell.Height, ReadOnlyView, ShowingArchived, out view, out edit, out last);
                view.Offset(cell.Location);
                Painter.DrawButton(g, view, "View", ButtonKind.Outline, false, true, F.B(9f));

                if (!ReadOnlyView)
                {
                    last.Offset(cell.Location);
                    if (ShowingArchived)
                    {
                        Painter.DrawButton(g, last, "Restore", ButtonKind.Outline, false, true, F.B(9f));
                    }
                    else
                    {
                        edit.Offset(cell.Location);
                        Painter.DrawButton(g, edit, "Edit", ButtonKind.Outline, false, true, F.B(9f));
                        Painter.DrawButton(g, last, "Archive", ButtonKind.Danger, false, true, F.B(9f));
                    }
                }
            }
            else if (_view == View.Retainers) PaintRetainer(g, cell, column, _shownRetainers[e.RowIndex]);
            else if (_view == View.Contracts) PaintContract(g, cell, column, _shownContracts[e.RowIndex]);
            else PaintTier(g, cell, column, _shownTiers[e.RowIndex]);
        }

        private static void PaintCustomer(Graphics g, Rectangle cell, string name, string code)
        {
            Painter.DrawAvatar(g, new Rectangle(cell.X + 16, cell.Y + (cell.Height - 34) / 2, 34, 34), name);
            var top = new Rectangle(cell.X + 60, cell.Y + 10, cell.Width - 66, 20);
            var bottom = new Rectangle(cell.X + 60, cell.Y + 30, cell.Width - 66, 18);
            Painter.DrawText(g, name, F.M(10.5f), Theme.InkBlue, top, StringAlignment.Near, StringAlignment.Center);
            Painter.DrawText(g, code, F.R(8.5f), Theme.StormBlue, bottom, StringAlignment.Near, StringAlignment.Center);
        }

        private static void PaintText(Graphics g, Rectangle cell, string text, Color color, bool medium)
        {
            var area = new Rectangle(cell.X + 16, cell.Y, cell.Width - 20, cell.Height);
            Painter.DrawText(g, text, medium ? F.M(10.5f) : F.R(10.5f), color, area, StringAlignment.Near, StringAlignment.Center);
        }

        private static void PaintStatus(Graphics g, Rectangle cell, string status, string label)
        {
            Color back, fore;
            Painter.SimpleStatusColors(status, out back, out fore);
            Painter.DrawBadge(g, cell, label, back, fore);
        }

        private static void PaintRetainer(Graphics g, Rectangle cell, string column, Retainer x)
        {
            if (column == "customer") PaintCustomer(g, cell, x.CustomerName, "RET-" + x.RetainerId.ToString("0000"));
            else if (column == "tier") Painter.DrawBadge(g, cell, x.TierName, Theme.BlueTint, Theme.Base);
            else if (column == "fee") PaintText(g, cell, Painter.Money(x.MonthlyFee), Theme.InkBlue, true);
            else if (column == "promotion")
            {
                if (x.PercentOff.HasValue) Painter.DrawBadge(g, cell, x.PercentOff.Value.ToString("0.##") + "% off", Theme.GreenTint, Theme.GreenText);
                else PaintText(g, cell, "-", Theme.StormBlue, false);
            }
            else if (column == "start") PaintText(g, cell, x.StartDate.ToString("MMM d, yyyy"), Theme.StormBlue, false);
            else if (column == "end") PaintText(g, cell, x.EndDate.HasValue ? x.EndDate.Value.ToString("MMM d, yyyy") : "Ongoing", Theme.StormBlue, false);
            else if (column == "status") PaintStatus(g, cell, x.Status.ToString(), x.Status.ToString());
        }

        private static void PaintContract(Graphics g, Rectangle cell, string column, Contract x)
        {
            DateTime today = DateTime.Today;
            bool active = x.Status == ContractStatus.Active;
            bool past = active && x.ExpiryDate.Date < today;
            bool soon = active && !past && x.ExpiryDate.Date <= today.AddDays(30);

            if (column == "customer") PaintCustomer(g, cell, x.CustomerName, "CON-" + x.ContractId.ToString("0000"));
            else if (column == "version") PaintText(g, cell, "v" + x.Version, Theme.InkBlue, false);
            else if (column == "signed") PaintText(g, cell, x.SignedDate.ToString("MMM d, yyyy"), Theme.StormBlue, false);
            else if (column == "expiry") PaintText(g, cell, x.ExpiryDate.ToString("MMM d, yyyy"), past ? Theme.RedText : soon ? Theme.AmberText : Theme.InkBlue, true);
            else if (column == "status")
            {
                if (past) Painter.DrawBadge(g, cell, "Past expiry", Theme.RedTint, Theme.RedText);
                else if (soon) Painter.DrawBadge(g, cell, "Expiring soon", Theme.AmberTint, Theme.AmberText);
                else PaintStatus(g, cell, x.Status.ToString(), x.Status.ToString());
            }
        }

        private static void PaintTier(Graphics g, Rectangle cell, string column, RetainerTier x)
        {
            if (column == "name") PaintText(g, cell, x.Name, Theme.InkBlue, true);
            else if (column == "fee") PaintText(g, cell, Painter.Money(x.MonthlyFee), Theme.InkBlue, false);
            else if (column == "videos") PaintText(g, cell, x.VideosPerMonth + " videos", Theme.StormBlue, false);
            else if (column == "status") PaintStatus(g, cell, x.IsActive ? "Active" : "Inactive", x.IsActive ? "Active" : "Inactive");
        }

        private ActionKind HitTestAction(int col, int row, int x, int y)
        {
            if (col < 0 || row < 0 || row >= ShownCount() || grid.Columns[col].Name != "actions") return ActionKind.None;

            var cell = grid.GetCellDisplayRectangle(col, row, false);
            Rectangle view, edit, last;
            ActionRects(cell.Width, cell.Height, ReadOnlyView, ShowingArchived, out view, out edit, out last);

            var point = new Point(x, y);
            if (view.Contains(point)) return ActionKind.View;
            if (edit.Contains(point)) return ActionKind.Edit;
            if (last.Contains(point)) return ShowingArchived ? ActionKind.Restore : ActionKind.Archive;
            return ActionKind.None;
        }

        private void Grid_CellMouseMove(object sender, DataGridViewCellMouseEventArgs e)
        {
            grid.Cursor = HitTestAction(e.ColumnIndex, e.RowIndex, e.X, e.Y) != ActionKind.None ? Cursors.Hand : Cursors.Default;
        }

        private async void Grid_CellMouseClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            if (e.RowIndex < 0 || e.RowIndex >= ShownCount()) return;

            var action = HitTestAction(e.ColumnIndex, e.RowIndex, e.X, e.Y);
            if (action == ActionKind.None) return;

            object item = ShownItem(e.RowIndex);

            if (action == ActionKind.View) ShowDetails(item);
            else if (action == ActionKind.Edit) await OpenDialogAsync(item);
            else await ArchiveAsync(item, action == ActionKind.Archive);
        }

        private static void AddField(List<KeyValuePair<string, string>> list, string label, string value)
        {
            list.Add(new KeyValuePair<string, string>(label, value));
        }

        // Uses the same ViewDialog as the Customers screen.
        private void ShowDetails(object item)
        {
            string title;
            var fields = new List<KeyValuePair<string, string>>();

            if (item is Retainer r)
            {
                title = "Retainer details";
                AddField(fields, "Retainer ID", "RET-" + r.RetainerId.ToString("0000"));
                AddField(fields, "Customer", r.CustomerName);
                AddField(fields, "Tier", r.TierName);
                AddField(fields, "Monthly fee", Painter.Money(r.MonthlyFee));
                AddField(fields, "Promotion", r.PercentOff.HasValue ? r.PercentOff.Value.ToString("0.##") + "% off" : "None");
                AddField(fields, "Start date", r.StartDate.ToString("MMM d, yyyy"));
                AddField(fields, "End date", r.EndDate.HasValue ? r.EndDate.Value.ToString("MMM d, yyyy") : "Ongoing");
                AddField(fields, "Status", r.Status.ToString() + (r.IsArchived ? " (archived)" : ""));
            }
            else if (item is Contract c)
            {
                title = "Contract details";

                DateTime today = DateTime.Today;
                bool active = c.Status == ContractStatus.Active;
                string note = active && c.ExpiryDate.Date < today ? " (past expiry)"
                            : active && c.ExpiryDate.Date <= today.AddDays(30) ? " (expiring soon)"
                            : "";

                AddField(fields, "Contract ID", "CON-" + c.ContractId.ToString("0000"));
                AddField(fields, "Customer", c.CustomerName);
                AddField(fields, "Version", "v" + c.Version);
                AddField(fields, "Signed", c.SignedDate.ToString("MMM d, yyyy"));
                AddField(fields, "Expiry", c.ExpiryDate.ToString("MMM d, yyyy") + note);
                AddField(fields, "Status", c.Status.ToString() + (c.IsArchived ? " (archived)" : ""));
            }
            else
            {
                var t = (RetainerTier)item;
                title = "Tier details";
                AddField(fields, "Tier", t.Name);
                AddField(fields, "Monthly fee", Painter.Money(t.MonthlyFee));
                AddField(fields, "Videos per month", t.VideosPerMonth + " videos");
                AddField(fields, "Status", (t.IsActive ? "Active" : "Inactive") + (t.IsArchived ? " (archived)" : ""));
            }

            using (var dialog = new ViewDialog(title, fields))
                dialog.ShowDialog(FindForm());
        }

        private async Task OpenDialogAsync(object existing)
        {
            Form dialog;
            if (_view == View.Retainers) dialog = new RetainerDialog(_client, _customers, existing as Retainer);
            else if (_view == View.Contracts) dialog = new ContractDialog(_client, _customers, existing as Contract);
            else dialog = new TierDialog(_client, existing as RetainerTier);

            using (dialog)
            {
                if (dialog.ShowDialog(FindForm()) == DialogResult.OK)
                    await LoadAllAsync();
            }
        }

        private async Task ArchiveAsync(object item, bool archive)
        {
            string label;
            if (_view == View.Retainers) label = "this retainer";
            else if (_view == View.Contracts) label = "this contract";
            else label = "the tier \"" + ((RetainerTier)item).Name + "\"";

            string verb = archive ? "Archive" : "Restore";
            string note = archive ? " It will be hidden from the list but kept, and can be restored later." : "";
            if (MessageBox.Show(verb + " " + label + "?" + note, verb, MessageBoxButtons.YesNo) != DialogResult.Yes)
                return;

            ApiResponse<object> result;
            if (_view == View.Retainers) result = await _client.ArchiveRetainerAsync(((Retainer)item).RetainerId, archive);
            else if (_view == View.Contracts) result = await _client.ArchiveContractAsync(((Contract)item).ContractId, archive);
            else result = await _client.ArchiveTierAsync(((RetainerTier)item).RetainerTierId, archive);
            if (!IsAlive) return;

            if (!result.Success)
            {
                ShowError(result.Error, verb);
                return;
            }

            await LoadAllAsync();
        }

        // From the Dashboard: "ExpiringSoon" opens the Contracts tab with the Expiring soon filter
        public void ApplyPreset(string preset) { _presetExpiring = preset == "ExpiringSoon"; }

        private void UsePreset()
        {
            if (!_presetExpiring) return;
            _presetExpiring = false;
            int contracts = Array.IndexOf(_views, View.Contracts);
            if (contracts < 0) return;
            if (tabs.SelectedIndex != contracts) tabs.SelectedIndex = contracts;   // raises SelectedIndexChanged -> SelectTab
            else SelectTab(contracts);
            cboExpiry.SelectedIndex = 1;
        }

        public Task RefreshAsync() => RunAsync(LoadAllAsync, "Retainers & Contracts");
        public void SetSearch(string text) => txtSearch.Text = text;
    }
}