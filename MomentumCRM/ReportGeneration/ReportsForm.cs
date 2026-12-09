using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Threading.Tasks;
using System.Windows.Forms;
using MomentumCRM.Helpers;
using MomentumCRM.Models;
using MomentumCRM.Services;
using MomentumCRM.UIComponents;

namespace MomentumCRM.Forms
{
    // Pick a report and a period, see it in a table, and save it as a PDF (Admin and Manager, from the Dashboard)
    public partial class ReportsForm : Form
    {
        private static readonly string[] Titles = { "Payments received", "Customer interactions", "Production output", "Contracts expiring", "Content requests" };
        private static readonly string[] Kinds = { "payments", "interactions", "production", "contracts", "requests" };

        private ReportClient _client;
        private ReportDto _report;

        public ReportsForm()
        {
            InitializeComponent();

            // Colors from the theme (the Designer only places things)
            lblReport.ForeColor = lblFrom.ForeColor = lblTo.ForeColor = Theme.StormBlue;
            lblReport.Font = lblFrom.Font = lblTo.Font = F.M(9f);
            grid.ColumnHeadersDefaultCellStyle.BackColor = Theme.Navy;
            grid.ColumnHeadersDefaultCellStyle.ForeColor = Theme.LightPeriwinkle;
            grid.ColumnHeadersDefaultCellStyle.SelectionBackColor = Theme.Navy;
            grid.ColumnHeadersDefaultCellStyle.Font = F.M(8.5f);
            grid.DefaultCellStyle.ForeColor = Theme.InkBlue;
            grid.DefaultCellStyle.SelectionBackColor = Theme.Frost;
            grid.DefaultCellStyle.SelectionForeColor = Theme.InkBlue;
            grid.GridColor = Theme.Frost;
            grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;

            if (DesignMode || LicenseManager.UsageMode == LicenseUsageMode.Designtime) return;

            _client = new ReportClient(App.Api);

            cboReport.Items.AddRange(Titles);
            cboReport.SelectedIndex = 0;
            SetDefaultDates();
            cboReport.SelectedIndexChanged += (s, e) => SetDefaultDates();

            btnRun.Click += async (s, e) => await RunAsync();
            btnExport.Click += (s, e) => Export();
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

            btnRun.Enabled = false;
            btnExport.Enabled = false;
            ApiResponse<ReportDto> result;
            try
            {
                result = await _client.GetAsync(Kinds[cboReport.SelectedIndex], dtpFrom.Value.Date, dtpTo.Value.Date, App.BranchId);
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

            _report = result.Data;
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

        // Saves the report on screen as a PDF, then offers to open it
        private void Export()
        {
            if (_report == null) return;

            using (var dialog = new SaveFileDialog())
            {
                dialog.Filter = "PDF files (*.pdf)|*.pdf";
                dialog.FileName = Kinds[cboReport.SelectedIndex] + "-" + dtpFrom.Value.ToString("yyyy-MM-dd") + "-to-" + dtpTo.Value.ToString("yyyy-MM-dd") + ".pdf";
                if (dialog.ShowDialog(this) != DialogResult.OK) return;

                try
                {
                    ReportPdf.Save(_report, App.Session.CompanyName, App.Session.FullName, dialog.FileName);
                }
                catch (Exception ex)
                {
                    MessageBox.Show(this, "Could not save the file. Is it open in a PDF viewer?\n\n" + ex.Message, "Reports");
                    return;
                }

                if (MessageBox.Show(this, "Saved " + _report.Rows.Count + " rows. Open the PDF now?", "Reports", MessageBoxButtons.YesNo) == DialogResult.Yes)
                    Process.Start(new ProcessStartInfo(dialog.FileName) { UseShellExecute = true });
            }
        }
    }
}