using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using MomentumCRM.Helpers;
using MomentumCRM.Models;
using MomentumCRM.Services;
using MomentumCRM.UIComponents;

namespace MomentumCRM.Forms
{
    // Opens when a Business Intelligence card is clicked. It shows, together: the chart, what the data means, the numbers
    // behind it, the records that support it as a table, and an Open button that goes to the page (closes with OK).
    public partial class ChartDetailDialog : Form
    {
        private readonly ChartInsight _insight;

        // The records as they came from the API, and what the filters work on
        private List<string> _columns = new List<string>();
        private List<List<string>> _allRows = new List<List<string>>();
        private ComboBox[] _boxes;
        private readonly int[] _filterColumn = { -1, -1, -1 };
        private int _amountColumn = -1;
        private int _statusColumn = -1;
        private bool _settingUp;

        // True once Open Retention made at least one offer, so the Dashboard reloads its numbers
        public bool ChangedData { get; private set; }

        public ChartDetailDialog()   // Designer-only
        {
            InitializeComponent();

            // Colors from the theme (the Designer only places things)
            lblTitle.ForeColor = Theme.InkBlue;
            lblTitle.Font = F.B(16f);
            lblSubtitle.ForeColor = Theme.StormBlue;
            lblSubtitle.Font = F.R(9.5f);
            lblInsightHeading.ForeColor = lblNumbersHeading.ForeColor = lblTableTitle.ForeColor = Theme.InkBlue;
            lblInsightHeading.Font = lblNumbersHeading.Font = lblTableTitle.Font = F.M(10.5f);
            lblInsights.ForeColor = Theme.InkBlue;
            lblInsights.Font = F.R(9.5f);
            lblSummary.ForeColor = Theme.StormBlue;
            lblSummary.Font = F.R(9f);

            grid.ColumnHeadersDefaultCellStyle.BackColor = Theme.Navy;
            grid.ColumnHeadersDefaultCellStyle.ForeColor = Theme.LightPeriwinkle;
            grid.ColumnHeadersDefaultCellStyle.SelectionBackColor = Theme.Navy;
            grid.ColumnHeadersDefaultCellStyle.Font = F.M(8.5f);
            grid.DefaultCellStyle.ForeColor = Theme.InkBlue;
            grid.DefaultCellStyle.SelectionBackColor = Theme.Frost;
            grid.DefaultCellStyle.SelectionForeColor = Theme.InkBlue;
            grid.GridColor = Theme.Frost;
            grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;

            list.Font = F.R(9.5f);

            // The filters above the table
            lblSearch.ForeColor = Theme.StormBlue;
            lblSearch.Font = F.M(9f);
            txtSearch.Font = F.R(9.5f);
            _boxes = new[] { cboFilter1, cboFilter2, cboFilter3 };
            foreach (ComboBox box in _boxes)
            {
                box.Font = F.R(9.5f);
                box.SelectedIndexChanged += (s, e) => { if (!_settingUp) ApplyFilter(); };
            }
            txtSearch.TextChanged += (s, e) => { if (!_settingUp) ApplyFilter(); };
            btnClearFilters.Click += (s, e) => ClearFilters();
        }

        public ChartDetailDialog(ChartCard source, ChartInsight insight) : this()
        {
            _insight = insight;
            Text = insight.Title;
            lblTitle.Text = insight.Title;
            lblSubtitle.Text = string.IsNullOrEmpty(insight.OpenPage) ? "The chart, what it means and the records behind it." : "The chart, what it means and the records behind it. Open goes to " + insight.OpenPage + ".";

            CopyChart(source, chart);

            // What it means
            var paragraphs = new List<string>();
            if (!string.IsNullOrEmpty(insight.Short)) paragraphs.Add(insight.Short);
            paragraphs.AddRange(insight.Detail.Where(p => p != insight.Short));
            lblInsights.Text = string.Join("\n\n", paragraphs);

            // The numbers behind it
            list.Columns.Add("Item", 220);
            list.Columns.Add(insight.ValueHeader, 150, HorizontalAlignment.Right);
            foreach (string[] row in insight.Rows) list.Items.Add(new ListViewItem(row));

            lblTableTitle.Text = insight.TableTitle;
            btnOpen.Visible = !string.IsNullOrEmpty(insight.OpenPage);
            btnOpen.Click += (s, e) => DialogResult = DialogResult.OK;
            btnClose.Click += (s, e) => DialogResult = DialogResult.Cancel;

            // Open Retention: only the charts that know which customers are at risk offer it
            btnRetention.Visible = insight.AtRisk != null && insight.AtRisk.Count > 0;
            btnRetention.Click += (s, e) =>
            {
                using (var retention = new RetentionDialog(insight))
                {
                    retention.ShowDialog(this);
                    if (retention.Offered) ChangedData = true;
                }
            };
        }

        // The same chart, drawn again here, without the insight line (the text is beside it) and without the click
        private static void CopyChart(ChartCard from, ChartCard to)
        {
            to.Kind = from.Kind;
            to.Eyebrow = from.Eyebrow;
            to.Title = from.Title;
            to.BigText = from.BigText;
            to.SubText = from.SubText;
            to.Labels = from.Labels;
            to.Values = from.Values;
            to.RightTexts = from.RightTexts;
            to.Colors = from.Colors;
            to.Target = from.Target;
            to.TargetLabel = from.TargetLabel;
            to.CenterText = from.CenterText;
            to.CenterCaption = from.CenterCaption;
            to.BarsInRows = from.BarsInRows;
            to.BarMax = from.BarMax;
            to.Insight = "";
            to.Clickable = false;
            to.Invalidate();
        }

        protected override async void OnShown(EventArgs e)
        {
            base.OnShown(e);
            if (_insight != null) await LoadTableAsync();
        }

        private async Task LoadTableAsync()
        {
            // Some charts already have their rows (Payment Lapse)
            if (_insight.TableColumns != null)
            {
                FillGrid(_insight.TableColumns, _insight.TableRows ?? new List<List<string>>());
                return;
            }

            if (string.IsNullOrEmpty(_insight.ReportKind))
            {
                lblSummary.Text = "There are no records to show for this chart.";
                return;
            }

            lblSummary.Text = "Loading the records...";
            var result = await new ReportClient(App.Api).GetAsync(_insight.ReportKind, _insight.From.Date, _insight.To.Date, App.BranchId);
            if (IsDisposed) return;

            if (!result.Success || result.Data == null)
            {
                lblSummary.Text = "The records could not be loaded. " + result.Error;
                return;
            }

            FillGrid(result.Data.Columns, result.Data.Rows);
        }

        private void FillGrid(List<string> columns, List<List<string>> rows)
        {
            _columns = columns;
            _allRows = rows;

            grid.SuspendLayout();
            grid.Rows.Clear();
            grid.Columns.Clear();
            foreach (string column in columns)
                grid.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = column.ToUpper(), SortMode = DataGridViewColumnSortMode.Automatic });
            grid.ResumeLayout();

            SetupFilters();
            ApplyFilter();
        }

        private int ColumnIndex(string name)
        {
            return _columns.FindIndex(c => string.Equals(c, name, StringComparison.OrdinalIgnoreCase));
        }

        private static string Cell(List<string> row, int column)
        {
            return column >= 0 && column < row.Count ? row[column] ?? "" : "";
        }

        // Each chart names the columns worth filtering by (ChartInsight.FilterColumns). A drop-down appears for the ones
        // that exist in the records and have more than one value.
        private void SetupFilters()
        {
            _settingUp = true;
            txtSearch.Text = "";
            _amountColumn = ColumnIndex("Amount (PHP)");
            _statusColumn = ColumnIndex("Status");

            string[] wanted = _insight != null && _insight.FilterColumns != null ? _insight.FilterColumns : new string[0];
            for (int i = 0; i < _boxes.Length; i++)
            {
                ComboBox box = _boxes[i];
                box.Items.Clear();
                box.Visible = false;
                _filterColumn[i] = -1;
                if (i >= wanted.Length) continue;

                int column = ColumnIndex(wanted[i]);
                if (column < 0) continue;

                var values = _allRows.Select(r => Cell(r, column)).Where(v => v.Length > 0).Distinct().ToList();
                if (values.Count < 2) continue;

                values.Sort(StringComparer.CurrentCultureIgnoreCase);
                if (string.Equals(wanted[i], "Month", StringComparison.OrdinalIgnoreCase)) values.Reverse();   // newest month first

                box.Items.Add("Any " + wanted[i].ToLower());
                box.Items.AddRange(values.ToArray());
                box.SelectedIndex = 0;
                box.Visible = true;
                _filterColumn[i] = column;
            }

            filterBar.Visible = _allRows.Count > 0;
            btnClearFilters.Visible = false;
            _settingUp = false;
        }

        private void ClearFilters()
        {
            _settingUp = true;
            txtSearch.Text = "";
            foreach (ComboBox box in _boxes)
                if (box.Items.Count > 0) box.SelectedIndex = 0;
            _settingUp = false;
            ApplyFilter();
        }

        private void ApplyFilter()
        {
            string term = txtSearch.Text.Trim();
            bool filtering = term.Length > 0;
            var shown = new List<List<string>>();

            foreach (var row in _allRows)
            {
                bool match = true;
                for (int i = 0; i < _boxes.Length && match; i++)
                {
                    if (_filterColumn[i] < 0 || _boxes[i].SelectedIndex <= 0) continue;
                    filtering = true;
                    match = Cell(row, _filterColumn[i]) == (string)_boxes[i].SelectedItem;
                }
                if (match && term.Length > 0)
                    match = row.Any(v => v != null && v.IndexOf(term, StringComparison.OrdinalIgnoreCase) >= 0);
                if (match) shown.Add(row);
            }

            grid.SuspendLayout();
            grid.Rows.Clear();
            foreach (var row in shown) grid.Rows.Add(row.ToArray());
            grid.ResumeLayout();

            btnClearFilters.Visible = filtering;
            lblSummary.Text = SummaryFor(shown);
        }

        // "Showing 23 of 160 records  -  PHP 345,000.00 (2 voided not counted)": the total follows the filters
        private string SummaryFor(List<List<string>> shown)
        {
            if (_allRows.Count == 0) return "Nothing to show for this chart right now.";

            string text = shown.Count == _allRows.Count
                ? _allRows.Count + (_allRows.Count == 1 ? " record" : " records")
                : "Showing " + shown.Count + " of " + _allRows.Count + " records";

            if (_amountColumn >= 0 && shown.Count > 0)
            {
                decimal total = 0;
                int voided = 0;
                foreach (var row in shown)
                {
                    if (_statusColumn >= 0 && Cell(row, _statusColumn) == "Voided") { voided++; continue; }
                    decimal amount;
                    if (decimal.TryParse(Cell(row, _amountColumn), NumberStyles.Number, CultureInfo.InvariantCulture, out amount)) total += amount;
                }
                text += "  -  PHP " + total.ToString("N2") + (voided > 0 ? " (" + voided + " voided not counted)" : "");
            }
            return text;
        }
    }
}