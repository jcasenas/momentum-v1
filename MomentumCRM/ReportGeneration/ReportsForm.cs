using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using MomentumCRM.domain.entities;
using MomentumCRM.Helpers;
using MomentumCRM.Models;
using MomentumCRM.Services;
using MomentumCRM.UIComponents;

namespace MomentumCRM.Forms
{
    // Pick a report and a period, see it in a table, and save it as a PDF (Admin and Manager, from the Dashboard).
    // Every saved PDF is added to the export history at the bottom: open it again, or re-generate it from the same filters.
    public partial class ReportsForm : Form
    {
        private static readonly string[] Titles = { "Payments Report", "Customer Interactions Report", "Production Output Report", "Contracts & Retainers Report", "Content Requests Report", "Retention Report" };
        private static readonly string[] Kinds = { "payments", "interactions", "production", "contracts", "requests", "retention" };

        private ReportClient _client;
        private ReportTable _report;

        // What the report on screen was run with (the pickers may have changed since)
        private string _runKind;
        private DateTime _runFrom, _runTo;
        private int? _runBranch;

        private List<ReportExport> _history = new List<ReportExport>();
        private List<ReportExport> _shownHistory = new List<ReportExport>();

        public ReportsForm()
        {
            InitializeComponent();

            // Colors from the theme (the Designer only places things)
            lblReport.ForeColor = lblFrom.ForeColor = lblTo.ForeColor = Theme.StormBlue;
            lblReport.Font = lblFrom.Font = lblTo.Font = F.M(9f);
            foreach (DataGridView table in new[] { grid, gridHistory })
            {
                table.ColumnHeadersDefaultCellStyle.BackColor = Theme.Navy;
                table.ColumnHeadersDefaultCellStyle.ForeColor = Theme.LightPeriwinkle;
                table.ColumnHeadersDefaultCellStyle.SelectionBackColor = Theme.Navy;
                table.ColumnHeadersDefaultCellStyle.Font = F.M(8.5f);
                table.DefaultCellStyle.ForeColor = Theme.InkBlue;
                table.DefaultCellStyle.SelectionBackColor = Theme.Frost;
                table.DefaultCellStyle.SelectionForeColor = Theme.InkBlue;
                table.GridColor = Theme.Frost;
            }
            grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
            lblHistory.ForeColor = Theme.InkBlue;
            lblHistory.Font = F.B(10.5f);
            lblHistoryCount.ForeColor = Theme.StormBlue;
            lblHistoryCount.Font = F.M(9f);

            // The history table lines up with the title above it: the first column starts where "Recent exports" does
            gridHistory.ColumnHeadersDefaultCellStyle.Padding = new Padding(12, 0, 0, 0);
            gridHistory.DefaultCellStyle.Padding = new Padding(12, 0, 0, 0);
            colWhen.HeaderCell.Style.Padding = new Padding(24, 0, 0, 0);
            colWhen.DefaultCellStyle.Padding = new Padding(24, 0, 0, 0);

            if (DesignMode || LicenseManager.UsageMode == LicenseUsageMode.Designtime) return;

            _client = new ReportClient(App.Api);

            cboReport.Items.AddRange(Titles);
            cboReport.SelectedIndex = 0;
            SetDefaultDates();
            cboReport.SelectedIndexChanged += (s, e) => SetDefaultDates();

            btnRun.Click += async (s, e) => await RunAsync();
            btnExport.Click += async (s, e) => await ExportAsync();

            // The export history. A Manager only has their own lines, so the "By" column is for the Admin.
            colBy.Visible = App.Session.Role == "Admin";
            NativeMethods.SetCue(txtHistorySearch, "Search exports...");
            txtHistorySearch.TextChanged += (s, e) => ApplyHistoryFilter();
            gridHistory.SelectionChanged += (s, e) => UpdateHistoryButtons();
            gridHistory.CellDoubleClick += async (s, e) => { if (e.RowIndex >= 0) await OpenSelectedAsync(); };
            btnOpen.Click += async (s, e) => await OpenSelectedAsync();
            btnRegenerate.Click += async (s, e) => await RegenerateSelectedAsync();
            Load += async (s, e) => await LoadHistoryAsync();
        }

        // Contracts look ahead; everything else looks at the last 30 days
        private void SetDefaultDates()
        {
            if (Kinds[cboReport.SelectedIndex] == "contracts")
            {
                dtpFrom.Value = DateTime.Today;
                dtpTo.Value = DateTime.Today.AddDays(60);
            }
            else
            {
                dtpFrom.Value = DateTime.Today.AddDays(-30);
                dtpTo.Value = DateTime.Today;
            }
        }

        private async Task RunAsync()
        {
            if (dtpTo.Value.Date < dtpFrom.Value.Date)
            {
                MessageBox.Show(this, "The end date can't be before the start date.", "Reports");
                return;
            }

            string kind = Kinds[cboReport.SelectedIndex];
            DateTime from = dtpFrom.Value.Date;
            DateTime to = dtpTo.Value.Date;
            int? branchId = App.BranchId;

            btnRun.Enabled = false;
            btnExport.Enabled = false;
            ReportResult result;
            try
            {
                result = await _client.GetAsync(kind, from, to, branchId);
            }
            finally
            {
                if (!IsDisposed) btnRun.Enabled = true;
            }
            if (IsDisposed) return;   // the window was closed while the report was loading

            if (!result.Success || result.Data == null)
            {
                MessageBox.Show(this, result.Error, "Reports");
                btnExport.Enabled = _report != null;
                return;
            }

            _report = Scoped(result.Data);
            _runKind = kind;
            _runFrom = from;
            _runTo = to;
            _runBranch = branchId;
            lblTitle.Text = _report.Title;
            lblSubtitle.Text = _report.Subtitle;
            lblSummary.Text = _report.Summary;

            grid.SuspendLayout();
            grid.Rows.Clear();
            grid.Columns.Clear();
            foreach (string column in _report.Columns)
                grid.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = column.ToUpper(), SortMode = DataGridViewColumnSortMode.Automatic });
            foreach (var row in _report.Rows)
                grid.Rows.Add(row.ToArray());
            grid.ResumeLayout();

            btnExport.Enabled = true;
        }

        // A Manager's report only covers their own customers, and the PDF says so
        private static ReportTable Scoped(ReportTable table)
        {
            if (App.Session.Role == "Manager")
                table.Subtitle += "  |  Customers handled by " + App.Session.FullName;
            return table;
        }

        // =============== saving ===============
        // Where PDFs go unless the user picks another place: Documents\MomentumCRM\Exports\<agency>
        private static string ExportFolder()
        {
            string code = App.Session.CompanyCode ?? "";
            foreach (char c in Path.GetInvalidFileNameChars()) code = code.Replace(c, '_');

            string folder = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), "MomentumCRM", "Exports", code.Length == 0 ? "Agency" : code);
            try { Directory.CreateDirectory(folder); }
            catch (Exception) { }
            return folder;
        }

        private static string FileNameFor(string kind, DateTime from, DateTime to)
        {
            return kind + "_" + from.ToString("yyyy-MM-dd") + "_to_" + to.ToString("yyyy-MM-dd") + "_" + DateTime.Now.ToString("yyyyMMdd-HHmmss") + ".pdf";
        }

        // Saves the report on screen as a PDF (the folder is the user's choice), logs it, then offers to open it
        private async Task ExportAsync()
        {
            if (_report == null) return;

            string path;
            using (var dialog = new SaveFileDialog())
            {
                dialog.Filter = "PDF files (*.pdf)|*.pdf";
                dialog.InitialDirectory = ExportFolder();
                dialog.FileName = FileNameFor(_runKind, _runFrom, _runTo);
                if (dialog.ShowDialog(this) != DialogResult.OK) return;
                path = dialog.FileName;
            }

            await SaveAndOfferAsync(_report, _runKind, _runFrom, _runTo, _runBranch, path);
        }

        private async Task SaveAndOfferAsync(ReportTable report, string kind, DateTime from, DateTime to, int? branchId, string path)
        {
            try
            {
                ReportPdf.Save(report, App.Session.CompanyName, App.Session.FullName, path);
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, "Could not save the file. Is it open in a PDF viewer?\n\n" + ex.Message, "Reports");
                return;
            }

            var logged = await _client.LogExportAsync(new ReportExport
            {
                Kind = kind,
                Title = report.Title,
                DateFrom = from,
                DateTo = to,
                BranchId = branchId,
                RowCount = report.Rows.Count,
                FileName = Path.GetFileName(path),
                FilePath = path
            });
            if (IsDisposed) return;

            if (!logged.Success)
                MessageBox.Show(this, "The PDF was saved, but it could not be added to the export history.\n\n" + logged.Error, "Reports");
            await LoadHistoryAsync();
            if (IsDisposed) return;

            if (MessageBox.Show(this, "Saved " + report.Rows.Count + " rows. Open the PDF now?", "Reports", MessageBoxButtons.YesNo) == DialogResult.Yes)
                OpenFile(path);
        }

        private void OpenFile(string path)
        {
            try
            {
                Process.Start(new ProcessStartInfo(path) { UseShellExecute = true });
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, "Could not open the file.\n\n" + ex.Message, "Reports");
            }
        }

        // =============== the export history ===============
        private async Task LoadHistoryAsync()
        {
            var result = await _client.ExportsAsync();
            if (IsDisposed) return;

            if (!result.Success)
            {
                lblHistoryCount.Text = "History unavailable: " + result.Error;
                return;
            }

            _history = result.Data ?? new List<ReportExport>();
            ApplyHistoryFilter();
        }

        private static bool Has(string text, string term)
        {
            return text != null && text.IndexOf(term, StringComparison.OrdinalIgnoreCase) >= 0;
        }

        private static string Period(ReportExport h)
        {
            if (!h.DateFrom.HasValue || !h.DateTo.HasValue) return "All dates";
            return h.DateFrom.Value.ToString("MMM d, yyyy") + " - " + h.DateTo.Value.ToString("MMM d, yyyy");
        }

        private void ApplyHistoryFilter()
        {
            string term = txtHistorySearch.Text.Trim();
            _shownHistory = _history
                .Where(h => term == "" || Has(h.Title, term) || Has(h.FileName, term) || Has(h.ExportedByName, term))
                .ToList();

            gridHistory.Rows.Clear();
            foreach (var h in _shownHistory)
            {
                DateTime when = DateTime.SpecifyKind(h.ExportedAt, DateTimeKind.Utc).ToLocalTime();
                bool here = !string.IsNullOrEmpty(h.FilePath) && File.Exists(h.FilePath);
                gridHistory.Rows.Add(when.ToString("MMM d, yyyy h:mm tt"), h.Title, Period(h), h.RowCount.ToString(), h.ExportedByName ?? "", here ? "On this computer" : "Not on this computer");
            }
            gridHistory.CurrentCell = null;

            lblHistoryCount.Text = _history.Count == 0 ? "No exports yet." : _shownHistory.Count + " of " + _history.Count + " exports";
            UpdateHistoryButtons();
        }

        private ReportExport SelectedHistory()
        {
            if (gridHistory.CurrentRow == null) return null;
            int i = gridHistory.CurrentRow.Index;
            return i >= 0 && i < _shownHistory.Count ? _shownHistory[i] : null;
        }

        private void UpdateHistoryButtons()
        {
            bool selected = SelectedHistory() != null;
            btnOpen.Enabled = selected;
            btnRegenerate.Enabled = selected;
        }

        private void SetBusy(bool busy)
        {
            btnRun.Enabled = !busy;
            btnExport.Enabled = !busy && _report != null;
            btnOpen.Enabled = !busy && SelectedHistory() != null;
            btnRegenerate.Enabled = !busy && SelectedHistory() != null;
        }

        // Opens the saved PDF. If it is not on this computer any more, offers to build it again.
        private async Task OpenSelectedAsync()
        {
            var h = SelectedHistory();
            if (h == null) return;

            if (!string.IsNullOrEmpty(h.FilePath) && File.Exists(h.FilePath))
            {
                OpenFile(h.FilePath);
                return;
            }

            if (MessageBox.Show(this, "That file isn't on this computer (it was moved, deleted, or saved on another computer).\n\nRe-generate it with the same report and dates?",
                                "Reports", MessageBoxButtons.YesNo) == DialogResult.Yes)
                await RegenerateAsync(h);
        }

        private async Task RegenerateSelectedAsync()
        {
            var h = SelectedHistory();
            if (h != null) await RegenerateAsync(h);
        }

        // Runs the same report again with the same dates (so it shows the data as it is now), saves a new PDF and logs it
        private async Task RegenerateAsync(ReportExport h)
        {
            DateTime from = (h.DateFrom ?? DateTime.Today).Date;
            DateTime to = (h.DateTo ?? DateTime.Today).Date;

            SetBusy(true);
            try
            {
                var result = await _client.GetAsync(h.Kind, from, to, h.BranchId);
                if (IsDisposed) return;

                if (!result.Success || result.Data == null)
                {
                    MessageBox.Show(this, result.Error, "Reports");
                    return;
                }

                string path = Path.Combine(ExportFolder(), FileNameFor(h.Kind, from, to));
                await SaveAndOfferAsync(Scoped(result.Data), h.Kind, from, to, h.BranchId, path);
            }
            finally
            {
                if (!IsDisposed) SetBusy(false);
            }
        }
    }
}