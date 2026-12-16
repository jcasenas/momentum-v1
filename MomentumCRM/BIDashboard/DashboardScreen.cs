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
    // The Dashboard (Admin and Manager): number cards, content output, platforms, workflow bottlenecks,
    // revenue against target, expiring contracts and customer health. The Branch in the top bar filters it.
    public partial class DashboardScreen : ScreenBase, IRefreshable, INavigatingScreen, INavigatingWithPreset
    {
        private DashboardClient _client;
        private bool _featuresKnown;
        private bool _bi = true;   // the plan includes Business Intelligence (charts and Reports)
        private readonly Dictionary<ChartCard, ChartInsight> _insights = new Dictionary<ChartCard, ChartInsight>();
        private DashboardView _view;                                  // what the charts were last built from
        private List<Payment> _overdue = new List<Payment>();         // the Payment Lapse list
        private DateTime _lastFrom, _lastTo;                          // the last valid range, put back when a pick is refused
        private bool _settingRange;

        // The number cards, in order: the page each one counts and the filter it opens with
        private static readonly string[] KpiPages = { "Customers", "Content Requests", "Feedback & Inquiries", "Retainers & Contracts" };
        private static readonly string[] KpiPresets = { "Active", null, "Open", "ExpiringSoon" };

        // The Shell listens and opens the menu item with this title
        public event Action<string> NavigateRequested;
        // Open a page already filtered: (menu title, preset)
        public event Action<string, string> NavigatePresetRequested;

        // The Super Admin's agency preview shows this screen with made-up numbers and no API calls
        [ThreadStatic] private static bool _sampleMode;
        [ThreadStatic] private static bool _sampleBi;

        public static DashboardScreen CreateSample(bool businessIntelligence)
        {
            _sampleMode = true;
            _sampleBi = businessIntelligence;
            try { return new DashboardScreen(); }
            finally { _sampleMode = false; }
        }

        public DashboardScreen()
        {
            InitializeComponent();

            // The kind and titles of the charts (the Designer only places them)
            output.Kind = ChartKind.Line; output.Eyebrow = "Production"; output.Title = "Content Output Volume";
            lapse.Kind = ChartKind.HBar; lapse.Eyebrow = "Collections"; lapse.Title = "Payment Lapse";
            pipeline.Kind = ChartKind.HBar; pipeline.Eyebrow = "Operations"; pipeline.Title = "Workflow Bottlenecks";
            revenue.Kind = ChartKind.Bars; revenue.Eyebrow = "Financial"; revenue.Title = "Monthly Retainer Revenue vs Target";
            contracts.Kind = ChartKind.Rows; contracts.Eyebrow = "Contracts"; contracts.Title = "Expiring within 30 days";
            portfolio.Kind = ChartKind.Rows; portfolio.Eyebrow = "Portfolio health"; portfolio.Title = "Customers by status"; portfolio.BarsInRows = true;

            if (IsDesignTime || _sampleMode)
            {
                _bi = !_sampleMode || _sampleBi;
                ShowDesignPreview();   // sample numbers so the Designer (and the agency preview) shows a real-looking page
                if (!_bi) ApplyPlan();
                return;
            }

            _client = new DashboardClient(App.Api);
            lblEyebrow.Text = App.Session.Role == "Admin" ? "ADMIN WORKSPACE" : "MANAGER WORKSPACE";

            // The date range for the output, revenue and new-customer figures (the rest shows how things stand today)
            dtpFrom.MaxDate = dtpTo.MaxDate = DateTime.Today;
            _lastTo = DateTime.Today;
            _lastFrom = DateTime.Today.AddDays(-41);   // six weeks, as before
            SetRange(_lastFrom, _lastTo);
            dtpFrom.ValueChanged += async (s, e) => await RangeChangedAsync();
            dtpTo.ValueChanged += async (s, e) => await RangeChangedAsync();

            // A KPI card first shows a preview of its records and what they mean; Open there goes to the page it counts.
            // With Business Intelligence, a chart card does the same for its chart.
            stats.ItemClicked += i => OpenKpi(i);
            Link(output, "Production");
            Link(lapse, "Payments");
            Link(pipeline, "Production");
            Link(revenue, "Payments");
            Link(contracts, "Retainers & Contracts", "ExpiringSoon");
            Link(portfolio, "Customers");

            btnReports.Click += (s, e) =>
            {
                using (var reports = new ReportsForm())
                    reports.ShowDialog(FindForm());
            };

            // The customer actions history (promotions offered or removed through Open Retention)
            btnActions.Click += (s, e) =>
            {
                using (var history = new RetentionHistoryDialog())
                    history.ShowDialog(FindForm());
            };

            Load += async (s, e) => await RunAsync(LoadAsync, "Dashboard");
        }

        private void Link(ChartCard card, string menuTitle, string preset = null)
        {
            card.Clickable = true;
            card.Click += async (s, e) =>
            {
                ChartInsight insight;
                if (_bi && _insights.TryGetValue(card, out insight))
                {
                    bool open;
                    bool changed;
                    using (var dialog = new ChartDetailDialog(card, insight))
                    {
                        open = dialog.ShowDialog(FindForm()) == DialogResult.OK;
                        changed = dialog.ChangedData;
                    }
                    if (open) GoTo(insight.OpenPage, preset);
                    else if (changed) await RunAsync(LoadAsync, "Dashboard");   // an offer changes the monthly target
                }
                else GoTo(menuTitle, preset);
            };
        }

        private void GoTo(string menuTitle, string preset = null)
        {
            if (preset != null && NavigatePresetRequested != null) NavigatePresetRequested(menuTitle, preset);
            else if (NavigateRequested != null) NavigateRequested(menuTitle);
        }

        // A number card: the detail window (breakdown, what it means, preview of the records), then the page if Open is pressed
        private void OpenKpi(int index)
        {
            if (_view == null)
            {
                GoTo(KpiPages[index], KpiPresets[index]);   // still loading: nothing to preview yet
                return;
            }

            ChartCard card;
            ChartInsight insight = DashboardInsights.Kpi(index, _view, out card);
            bool open;
            using (card)
            using (var dialog = new ChartDetailDialog(card, insight))
                open = dialog.ShowDialog(FindForm()) == DialogResult.OK;

            if (open) GoTo(KpiPages[index], KpiPresets[index]);
        }

        // Without Business Intelligence the Dashboard keeps the number cards and the two lists. No charts, no Reports.
        private void ApplyPlan()
        {
            if (_bi) return;

            btnReports.Visible = false;
            btnActions.Visible = false;
            dtpFrom.Visible = false;
            dtpTo.Visible = false;
            lblTo.Visible = false;
            lblOverviewSub.Text = "Charts and Reports (Business Intelligence) are not part of your plan.";

            foreach (ChartCard card in new[] { output, lapse, pipeline, revenue })
            {
                table.Controls.Remove(card);
                card.Visible = false;
            }

            table.SetCellPosition(contracts, new TableLayoutPanelCellPosition(0, 0));
            table.SetCellPosition(portfolio, new TableLayoutPanelCellPosition(3, 0));   // the two cards that stay, side by side on top
            table.RowStyles[0].Height = 300;
            table.RowStyles[1].Height = 0;
            table.RowStyles[2].Height = 0;
            table.Height = 316;
        }

        public Task RefreshAsync()
        {
            return RunAsync(LoadAsync, "Dashboard");
        }

        private void SetRange(DateTime from, DateTime to)
        {
            _settingRange = true;
            dtpFrom.Value = from;
            dtpTo.Value = to;
            _settingRange = false;
        }

        // A new From or To: check it, then reload
        private async Task RangeChangedAsync()
        {
            if (_settingRange) return;

            DateTime from = dtpFrom.Value.Date, to = dtpTo.Value.Date;
            string problem = null;
            if (from > to) problem = "The From date must be on or before the To date.";
            else if ((to - from).TotalDays > DashboardClient.MaxDays) problem = "Pick a range of up to 6 months.";

            if (problem != null)
            {
                MessageBox.Show(FindForm(), problem, "Dashboard");
                SetRange(_lastFrom, _lastTo);
                return;
            }

            _lastFrom = from;
            _lastTo = to;
            await RunAsync(LoadAsync, "Dashboard");
        }

        private async Task LoadAsync()
        {
            if (!_featuresKnown)
            {
                var features = await new FeaturesClient(App.Api).GetAsync();
                if (!IsAlive) return;
                _bi = !(features.Success && features.Data != null && !features.Data.BusinessIntelligence);
                _featuresKnown = true;
                ApplyPlan();
            }

            int id = BeginLoad();
            var result = await _client.GetAsync(dtpFrom.Value.Date, dtpTo.Value.Date, App.BranchId);
            if (!IsLatest(id)) return;

            if (!result.Success || result.Data == null)
            {
                ShowError(result.Error, "Dashboard");
                return;
            }
            Show(result.Data);
            if (_bi) await LoadLapseAsync();
        }

        // Payment Lapse: how many overdue retainers sit at each stage of the agency's payment policy
        private async Task LoadLapseAsync()
        {
            var result = await new PaymentPolicyClient(App.Api).OverdueAsync(App.BranchId);
            if (!IsAlive) return;

            List<Payment> list = result.Success && result.Data != null ? result.Data : new List<Payment>();
            _overdue = list;
            lapse.Labels = new[] { "Within grace", "Reminder stage", "Pause stage", "Terminate stage" };
            lapse.Values = new[]
            {
                (double)list.Count(x => x.Stage != "Reminder" && x.Stage != "Pause" && x.Stage != "Terminate"),
                list.Count(x => x.Stage == "Reminder"),
                list.Count(x => x.Stage == "Pause"),
                list.Count(x => x.Stage == "Terminate")
            };
            lapse.Colors = new[] { Hex("#F0A23C"), Theme.Base, Hex("#8E5BD1"), Hex("#E0525E") };
            ChartInsight insight = DashboardInsights.Lapse(list);
            lapse.Insight = insight.Short;
            _insights[lapse] = insight;
            lapse.Invalidate();
            ApplyRetention();
        }

        // Open Retention (Admin and Manager; the dialog only lists the Manager's own customers).
        // The charts find the customers at risk; the reason for each is written from that customer's own data.
        private void ApplyRetention()
        {
            if ((App.Session.Role != "Admin" && App.Session.Role != "Manager") || _view == null) return;

            // Payment Lapse: customers with an overdue payment
            ChartInsight lapseInsight;
            if (_insights.TryGetValue(lapse, out lapseInsight))
                lapseInsight.AtRisk = RetentionReasons.Build(_view, _overdue, false, null);

            // Monthly Revenue vs Target: overdue customers, contracts about to end and Paused customers, with a closing line about the chart
            ChartInsight revenueInsight;
            if (_insights.TryGetValue(revenue, out revenueInsight))
            {
                string context = null;
                if (_view.Revenue.Count > 0 && _view.RevenueTarget > 0)
                    context = "Monthly revenue is averaging " + (int)Math.Round((double)(_view.RevenueTotal / _view.Revenue.Count * 100 / _view.RevenueTarget))
                              + "% of its PHP " + Compact(_view.RevenueTarget) + " target.";
                revenueInsight.AtRisk = RetentionReasons.Build(_view, _overdue, true, context);
            }
        }

        // Only used inside Visual Studio's Designer: made-up numbers, never shown to a user and never sent anywhere
        private void ShowDesignPreview()
        {
            stats.SetItems(
                new[] { "Active Customers", "Pending Approvals", "Open Interactions", "Contracts Expiring" },
                new[] { "42", "6", "11", "4" },
                new[] { "+5 in this range", "2 due within 7 days", "3 need a response", "Within 30 days" },
                new[] { Theme.Base, Hex("#F0A23C"), Hex("#8E5BD1"), Hex("#E0525E") });

            output.Labels = new[] { "Oct 27", "Nov 3", "Nov 10", "Nov 17", "Nov 24", "Dec 1" };
            output.Values = new double[] { 6, 9, 7, 12, 10, 14 };
            output.BigText = "58";
            output.SubText = "videos in 6 weeks";

            lapse.Labels = new[] { "Within grace", "Reminder stage", "Pause stage", "Terminate stage" };
            lapse.Values = new double[] { 3, 2, 3, 1 };
            lapse.Colors = new[] { Hex("#F0A23C"), Theme.Base, Hex("#8E5BD1"), Hex("#E0525E") };

            pipeline.Labels = new[] { "Assigned", "Filmed", "In Editing", "For Approval", "Approved", "Caption Review" };
            pipeline.Values = new double[] { 8, 6, 9, 4, 3, 2 };

            revenue.Labels = new[] { "Jul", "Aug", "Sep", "Oct", "Nov", "Dec" };
            revenue.Values = new double[] { 520000, 560000, 610000, 640000, 700000, 480000 };
            revenue.Target = 650000;
            revenue.TargetLabel = "Target PHP 650K a month";
            revenue.BigText = "PHP 3.5M";
            revenue.SubText = "collected in 6 months";

            contracts.Kind = _bi ? ChartKind.Countdown : ChartKind.Rows;
            contracts.Labels = new[] { "Sample Customer A", "Sample Customer B", "Sample Customer C" };
            contracts.RightTexts = new[] { "Dec 9 (4 days)", "Dec 18 (13 days)", "Dec 27 (22 days)" };
            contracts.Values = new double[] { 4, 13, 22 };
            contracts.BarMax = 30;
            contracts.Colors = new[] { Hex("#E0525E"), Hex("#F0A23C"), Theme.Base };
            contracts.BigText = "3";
            contracts.SubText = "contracts";

            portfolio.Kind = _bi ? ChartKind.Pie : ChartKind.Rows;
            portfolio.Labels = new[] { "Active", "Prospect", "Paused", "Churned" };
            portfolio.Values = new double[] { 42, 9, 4, 3 };
            portfolio.RightTexts = new[] { "42", "9", "4", "3" };
            portfolio.Colors = new[] { Theme.GreenText, Theme.Base, Hex("#F0A23C"), Hex("#E0525E") };
            portfolio.BigText = "58";
            portfolio.SubText = "customers";
        }

        private static Color Hex(string hex)
        {
            return ColorTranslator.FromHtml(hex);
        }

        private void Show(DashboardView d)
        {
            _view = d;

            stats.SetItems(
                new[] { "Active Customers", "Pending Approvals", "Open Interactions", "Contracts Expiring" },
                new[] { d.ActiveCustomers.ToString(), d.PendingApprovals.ToString(), d.OpenInteractions.ToString(), d.ContractsExpiring.ToString() },
                new[] { "+" + d.NewCustomers + " in this range", d.PendingDueSoon + " due within 7 days", d.NeedResponse + " need a response", "Within 30 days" },
                new[] { Theme.Base, Hex("#F0A23C"), Hex("#8E5BD1"), Hex("#E0525E") });

            if (_bi) ShowCharts(d);

            // contracts about to end
            contracts.Labels = d.ExpiringContracts.Select(c => c.CustomerName).ToArray();
            contracts.RightTexts = d.ExpiringContracts.Select(c => c.ExpiryDate.ToString("MMM d") + " (" + c.DaysLeft + (c.DaysLeft == 1 ? " day)" : " days)")).ToArray();
            if (_bi)
            {
                // a chart: one bar per contract, as long as the days it has left, red inside the last week and amber inside two
                contracts.Kind = ChartKind.Countdown;
                contracts.Values = d.ExpiringContracts.Select(c => (double)Math.Max(c.DaysLeft, 0)).ToArray();
                contracts.BarMax = 30;
                contracts.Colors = d.ExpiringContracts.Select(c => c.DaysLeft <= 7 ? Hex("#E0525E") : c.DaysLeft <= 14 ? Hex("#F0A23C") : Theme.Base).ToArray();
            }
            else
            {
                // without Business Intelligence it stays a plain list
                contracts.Kind = ChartKind.Rows;
                contracts.Values = new double[0];
            }
            contracts.BigText = d.ContractsExpiring.ToString();
            contracts.SubText = d.ContractsExpiring == 1 ? "contract" : "contracts";

            // customers by status: a pie (without Business Intelligence it stays a plain list)
            portfolio.Kind = _bi ? ChartKind.Pie : ChartKind.Rows;
            portfolio.Labels = d.CustomerStatuses.Select(s => s.Label).ToArray();
            portfolio.Values = d.CustomerStatuses.Select(s => (double)s.Count).ToArray();
            portfolio.RightTexts = d.CustomerStatuses.Select(s => s.Count.ToString()).ToArray();
            portfolio.Colors = new[] { Theme.GreenText, Theme.Base, Hex("#F0A23C"), Hex("#E0525E") };
            portfolio.BigText = d.CustomerStatuses.Sum(s => s.Count).ToString();
            portfolio.SubText = "customers";

            if (_bi)
            {
                output.Insight = DashboardInsights.Output(d).Short;
                pipeline.Insight = DashboardInsights.Pipeline(d).Short;
                revenue.Insight = DashboardInsights.Revenue(d).Short;
                contracts.Insight = DashboardInsights.Contracts(d).Short;
                portfolio.Insight = DashboardInsights.Portfolio(d).Short;

                _insights[output] = DashboardInsights.Output(d);
                _insights[pipeline] = DashboardInsights.Pipeline(d);
                _insights[revenue] = DashboardInsights.Revenue(d);
                _insights[contracts] = DashboardInsights.Contracts(d);
                _insights[portfolio] = DashboardInsights.Portfolio(d);
            }

            foreach (ChartCard card in new[] { output, pipeline, revenue, contracts, portfolio }) card.Invalidate();
        }

        private void ShowCharts(DashboardView d)
        {
            // content output per week
            output.Labels = d.OutputByWeek.Select(w => w.WeekStart.ToString("MMM d")).ToArray();
            output.Values = d.OutputByWeek.Select(w => (double)w.Count).ToArray();
            output.BigText = d.OutputTotal.ToString();
            output.SubText = "videos in " + d.OutputByWeek.Count + " weeks";

            // workflow
            pipeline.Labels = d.Pipeline.Select(p => TextUtil.Humanize(p.Label)).ToArray();
            pipeline.Values = d.Pipeline.Select(p => (double)p.Count).ToArray();

            // revenue vs target
            revenue.Labels = d.Revenue.Select(r => r.Month.ToString("MMM")).ToArray();
            revenue.Values = d.Revenue.Select(r => (double)r.Amount).ToArray();
            revenue.Target = (double)d.RevenueTarget;
            revenue.TargetLabel = "Target PHP " + Compact(d.RevenueTarget) + " a month";
            revenue.BigText = "PHP " + Compact(d.RevenueTotal);
            revenue.SubText = "collected in " + d.Revenue.Count + (d.Revenue.Count == 1 ? " month" : " months");
        }

        private static string Compact(decimal v)
        {
            if (v >= 1000000) return (v / 1000000).ToString("0.#") + "M";
            if (v >= 1000) return (v / 1000).ToString("0.#") + "K";
            return v.ToString("0");
        }
    }
}