using MomentumCRM.domain.entities;
using MomentumCRM.Helpers;
using MomentumCRM.Models;
using MomentumCRM.Services;
using MomentumCRM.UIComponents;
using MomentumCRM.UserControls;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Runtime.Remoting.Contexts;
using System.Windows.Forms;

namespace MomentumCRM.Forms
{
    // A mock of what an agency Admin sees, for the Super Admin to explain the plans.
    // Everything here is sample data. No agency database is opened.
    public partial class AgencyPreviewForm : Form
    {
        private static readonly string[] Pages =
        {
            "Dashboard", "Customers", "Retainers & Contracts", "Payments", "Promotions",
            "Content Requests", "Production", "Feedback & Inquiries", "Users", "Settings"
        };

        private static readonly string[] SampleBranches = { "All branches", "Davao Branch", "Cebu Branch", "Manila Branch" };

        private readonly List<NavButton> _navButtons = new List<NavButton>();
        private string _page = "Dashboard";

        public AgencyPreviewForm()
        {
            InitializeComponent();

            BackColor = Theme.PageBackground;
            Font = F.R(10.5f);
            lblTenant.ForeColor = Theme.Navy;
            lblBanner.Font = F.M(9.5f);
            lblPlan.Font = F.M(9.5f);
            lblBranch.Font = F.M(9.5f);
            btnClose.Font = F.B(10f);
            btnClose.ForeColor = Theme.Base;
            btnClose.FlatAppearance.BorderColor = Theme.Base;

            BuildSidebar();

            btnClose.Click += (s, e) => Close();
            cboPlan.SelectedIndexChanged += (s, e) => PlanChanged();
            cboBranch.SelectedIndexChanged += (s, e) => ShowPage(_page);
            Shown += async (s, e) => await LoadPlansAsync();
        }

        private void BuildSidebar()
        {
            sidebar.Controls.Add(new LogoMark { Location = new Point(20, 20) });
            sidebar.Controls.Add(new Label
            {
                Text = "Momentum",
                AutoSize = true,
                BackColor = Color.Transparent,
                ForeColor = Color.White,
                Font = F.B(13f),
                Location = new Point(64, 26)
            });
            sidebar.Controls.Add(new Label
            {
                Text = "ADMIN",
                AutoSize = true,
                BackColor = Color.Transparent,
                ForeColor = Theme.StormBlue,
                Font = F.M(8f),
                Location = new Point(24, 92)
            });

            int y = 118;
            foreach (string page in Pages)
            {
                var button = new NavButton { Text = page, Location = new Point(12, y), Tag = page };
                button.Click += (s, e) => ShowPage((string)((Control)s).Tag);
                sidebar.Controls.Add(button);
                _navButtons.Add(button);
                y += 44;
            }
        }

        private async System.Threading.Tasks.Task LoadPlansAsync()
        {
            var result = await new PlatformClient(App.Api).PlansAsync();
            if (IsDisposed) return;
            if (!result.Success || result.Data == null)
            {
                MessageBox.Show(this, result.Error ?? "The plans could not be loaded.", "Agency preview");
                return;
            }

            var plans = result.Data
                .Where(p => p.IsActive && !p.IsArchived)
                .OrderBy(p => p.MonthlyFee)
                .ToList();
            cboPlan.DisplayMember = "Name";
            cboPlan.DataSource = plans;
        }

        private SubscriptionPlan CurrentPlan { get { return cboPlan.SelectedItem as SubscriptionPlan; } }

        private void PlanChanged()
        {
            SubscriptionPlan plan = CurrentPlan;
            if (plan == null) return;

            bool branching = plan.MaxBranches > 0;
            lblBranch.Visible = branching;
            cboBranch.Visible = branching;
            if (branching)
            {
                cboBranch.DataSource = SampleBranches.Take(Math.Min(plan.MaxBranches, 3) + 1).ToList();
            }

            lblBanner.Text = "Sample data only. This is what an agency Admin on the " + plan.Name
                + " plan sees. No real agency data is shown.";
            ShowPage(_page);
        }

        private void ShowPage(string page)
        {
            SubscriptionPlan plan = CurrentPlan;
            if (plan == null) return;
            _page = page;

            foreach (NavButton button in _navButtons)
                button.Active = (string)button.Tag == page;

            Control view = page == "Dashboard"
                ? (Control)DashboardScreen.CreateSample(plan.HasBusinessIntelligence)
                : BuildSamplePage(page, plan);
            view.Dock = DockStyle.Fill;

            content.SuspendLayout();
            foreach (Control old in content.Controls.Cast<Control>().ToList())
            {
                content.Controls.Remove(old);
                old.Dispose();
            }
            content.Controls.Add(view);
            content.ResumeLayout();
        }

        private Control BuildSamplePage(string page, SubscriptionPlan plan)
        {
            var notes = new List<string>();
            switch (page)
            {
                case "Customers":
                    notes.Add("Customers with their status, content type and manager.");
                    if (plan.MaxBranches > 0) notes.Add("Each customer belongs to a branch, and the Admin can filter by branch.");
                    break;
                case "Retainers & Contracts":
                    notes.Add("Monthly retainers and signed contracts, with the expiry dates.");
                    break;
                case "Payments":
                    notes.Add("Payments recorded against retainers, the payment policy and overdue accounts.");
                    break;
                case "Promotions":
                    notes.Add("Promotions that can be applied to retainers.");
                    if (plan.HasBusinessIntelligence) notes.Add("Open Retention: offers a promotion to a customer at risk, with the reason, and keeps a history of every offer.");
                    break;
                case "Content Requests":
                    notes.Add("Requests from customers, approved by the Admin or the Manager.");
                    break;
                case "Production":
                    notes.Add("Deliverables moving from Assigned to Scheduled across the videographer, editor and social media manager.");
                    break;
                case "Feedback & Inquiries":
                    notes.Add("Inquiries and feedback, with complaints as negative feedback.");
                    break;
                case "Users":
                    notes.Add("Up to " + plan.MaxUsers + " active users (Admin, Manager and Staff together).");
                    break;
                case "Settings":
                    notes.Add("Agency settings and subscription.");
                    if (plan.MaxBranches > 0) notes.Add("A Branches tab, for up to " + plan.MaxBranches + " branches.");
                    break;
            }

            var panel = new Panel { BackColor = Theme.PageBackground, Padding = new Padding(32) };
            int y = 32;
            panel.Controls.Add(new Label { Text = "SAMPLE PAGE", AutoSize = true, Font = F.M(8f), ForeColor = Theme.StormBlue, Location = new Point(32, y) });
            y += 24;
            panel.Controls.Add(new Label { Text = page, AutoSize = true, Font = F.B(20f), ForeColor = Theme.Navy, Location = new Point(32, y) });
            y += 56;
            panel.Controls.Add(new Label
            {
                Text = "This page works as it does for a real agency Admin. Its rows are not shown here because the Super Admin never sees agency data.",
                AutoSize = false,
                Size = new Size(640, 48),
                Font = F.R(10.5f),
                ForeColor = Theme.InkBlue,
                Location = new Point(32, y)
            });
            y += 64;
            foreach (string note in notes)
            {
                panel.Controls.Add(new Label
                {
                    Text = "•  " + note,
                    AutoSize = false,
                    Size = new Size(640, 44),
                    Font = F.M(10.5f),
                    ForeColor = Theme.Navy,
                    Location = new Point(32, y)
                });
                y += 46;
            }
            return panel;
        }
    }
}