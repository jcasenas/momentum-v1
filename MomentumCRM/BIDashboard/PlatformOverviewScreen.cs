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
    // The Super Admin's landing page: agencies, subscriptions, monthly recurring revenue and seat usage.
    // It is worked out from the Agencies and Subscriptions data, so it needs no API of its own.
    // Every card explains its numbers in a window and can open the page it belongs to.
    public partial class PlatformOverviewScreen : ScreenBase, IRefreshable, INavigatingScreen
    {
        private AgencyClient _agencies;
        private PlatformClient _platform;
        private List<CompanySubscription> _plansLive = new List<CompanySubscription>();
        private List<CompanySubscription> _endingSoon = new List<CompanySubscription>();
        private List<Company> _agencyList = new List<Company>();
        private bool _loaded;
        private readonly Dictionary<ChartCard, ChartInsight> _insights = new Dictionary<ChartCard, ChartInsight>();

        // The Shell listens and opens the menu item with this title
        public event Action<string> NavigateRequested;

        public PlatformOverviewScreen()
        {
            InitializeComponent();

            // The kind and titles of the charts (the Designer only places them)
            byPlan.Kind = ChartKind.HBar; byPlan.Eyebrow = "Subscriptions"; byPlan.Title = "Active agencies by plan";
            seats.Kind = ChartKind.Rows; seats.Eyebrow = "Capacity"; seats.Title = "Seats used by each agency"; seats.BarsInRows = true; seats.BarMax = 100;
            ending.Kind = ChartKind.Rows; ending.Eyebrow = "Renewals"; ending.Title = "Ending within 30 days";
            status.Kind = ChartKind.Rows; status.Eyebrow = "Agencies"; status.Title = "Active and suspended"; status.BarsInRows = true;

            // room for the insight line under each chart
            table.RowStyles[1].Height = 300;
            table.Height = 670;

            if (IsDesignTime) return;

            _agencies = new AgencyClient(App.Api);
            _platform = new PlatformClient(App.Api);

            // every card (KPI or chart) explains its numbers first, then can open the page it belongs to
            stats.ItemClicked += i => OpenKpi(i);
            Link(byPlan, "Subscriptions");
            Link(seats, "User Management");
            Link(ending, "Subscriptions");
            Link(status, "User Management");

            Load += async (s, e) => await RunAsync(LoadAsync, "Overview");
        }

        public Task RefreshAsync()
        {
            return RunAsync(LoadAsync, "Overview");
        }

        private void Link(ChartCard card, string menuTitle)
        {
            card.Clickable = true;
            card.Click += (s, e) =>
            {
                ChartInsight insight;
                if (_insights.TryGetValue(card, out insight))
                {
                    using (var dialog = new ChartDetailDialog(card, insight))
                    {
                        if (dialog.ShowDialog(FindForm()) == DialogResult.OK) GoTo(insight.OpenPage);
                    }
                }
                else GoTo(menuTitle);
            };
        }

        private void OpenKpi(int index)
        {
            string[] pages = { "User Management", "Subscriptions", "Subscriptions", "Subscriptions" };
            if (_loaded == false)
            {
                GoTo(pages[index]);
                return;
            }
            ChartCard card;
            ChartInsight insight = PlatformInsights.Kpi(index, _agencyList, _plansLive, _endingSoon, out card);
            using (var dialog = new ChartDetailDialog(card, insight))
            {
                if (dialog.ShowDialog(FindForm()) == DialogResult.OK) GoTo(insight.OpenPage);
            }
        }

        private void GoTo(string menuTitle)
        {
            if (NavigateRequested != null) NavigateRequested(menuTitle);
        }

        private static Color Hex(string hex)
        {
            return ColorTranslator.FromHtml(hex);
        }

        private static string Compact(decimal v)
        {
            if (v >= 1000000) return (v / 1000000).ToString("0.#") + "M";
            if (v >= 1000) return (v / 1000).ToString("0.#") + "K";
            return v.ToString("0");
        }

        private async Task LoadAsync()
        {
            int id = BeginLoad();
            var agencies = await _agencies.ListAsync();
            var subscriptions = await _platform.SubscriptionsAsync();
            if (!IsLatest(id)) return;

            string error = !agencies.Success ? agencies.Error : !subscriptions.Success ? subscriptions.Error : null;
            if (error != null) ShowError(error, "Overview");

            List<Company> list = agencies.Data ?? new List<Company>();

            // each agency's current subscription that is really in force
            List<CompanySubscription> live = (subscriptions.Data ?? new List<CompanySubscription>())
                .Where(s => s.IsCurrent && s.Status == SubscriptionStatus.Active && s.DaysLeft >= 0).ToList();
            List<CompanySubscription> endingSoon = live.Where(s => s.DaysLeft <= 30).OrderBy(s => s.EndDate).ToList();
            decimal mrr = live.Sum(s => s.MonthlyFee);
            int suspended = list.Count(a => !a.IsActive);

            stats.SetItems(
                new[] { "Agencies", "Active Subscriptions", "Ending in 30 Days", "Monthly Recurring Revenue" },
                new[] { list.Count.ToString(), live.Count.ToString(), endingSoon.Count.ToString(), "PHP " + Compact(mrr) },
                new[] { (list.Count - suspended) + " active, " + suspended + " suspended", "of " + list.Count + " agencies", "Renew them in Subscriptions", "from the active plans" },
                new[] { Theme.Base, Theme.GreenText, Hex("#F0A23C"), Hex("#8E5BD1") });

            _plansLive = live; _endingSoon = endingSoon; _agencyList = list; _loaded = true;

            // agencies by plan
            var plans = live.GroupBy(s => s.PlanName).OrderByDescending(g => g.Count()).ToList();
            byPlan.Labels = plans.Select(g => g.Key).ToArray();
            byPlan.Values = plans.Select(g => (double)g.Count()).ToArray();

            // seats used, as a share of what each plan allows
            var withUsage = list.Where(a => a.UsersUsed.HasValue && a.MaxUsers > 0).OrderByDescending(a => (double)a.UsersUsed.Value / a.MaxUsers).ToList();
            seats.Labels = withUsage.Select(a => a.CompanyName).ToArray();
            seats.Values = withUsage.Select(a => 100.0 * a.UsersUsed.Value / a.MaxUsers).ToArray();
            seats.RightTexts = withUsage.Select(a => a.UsersUsed.Value + " of " + a.MaxUsers + " users").ToArray();
            seats.Colors = new[] { Theme.Base };
            seats.BigText = withUsage.Sum(a => a.UsersUsed.Value).ToString();
            seats.SubText = "users in all agencies";

            // renewals coming up
            ending.Labels = endingSoon.Take(5).Select(s => s.AgencyName).ToArray();
            ending.RightTexts = endingSoon.Take(5).Select(s => s.EndDate.ToString("MMM d") + " (" + s.DaysLeft + (s.DaysLeft == 1 ? " day)" : " days)")).ToArray();
            ending.Values = new double[0];
            ending.BigText = endingSoon.Count.ToString();
            ending.SubText = endingSoon.Count == 1 ? "subscription" : "subscriptions";

            // active and suspended agencies
            status.Labels = new[] { "Active", "Suspended" };
            status.Values = new[] { (double)(list.Count - suspended), suspended };
            status.RightTexts = new[] { (list.Count - suspended).ToString(), suspended.ToString() };
            status.Colors = new[] { Theme.GreenText, Hex("#E0525E") };
            status.BigText = list.Count.ToString();
            status.SubText = "agencies";

            _insights[byPlan] = PlatformInsights.Plans(_plansLive);
            _insights[seats] = PlatformInsights.Seats(_agencyList);
            _insights[ending] = PlatformInsights.Renewals(_endingSoon);
            _insights[status] = PlatformInsights.Status(_agencyList);
            foreach (var pair in _insights) pair.Key.Insight = pair.Value.Short;

            foreach (ChartCard card in new[] { byPlan, seats, ending, status }) card.Invalidate();
        }
    }
}