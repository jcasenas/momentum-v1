using System;
using System.Drawing;
using System.Threading.Tasks;
using System.Windows.Forms;
using MomentumCRM.domain.entities;
using MomentumCRM.Helpers;
using MomentumCRM.Models;
using MomentumCRM.Services;
using MomentumCRM.UIComponents;

namespace MomentumCRM.UserControls
{
    // The agency's lapse policy (shown as a tab in Settings): how many days overdue a payment is before the Admin is
    // reminded, asked to pause the customer's work, and asked to end the contract. 7 / 30 / 60 are the common defaults.
    public partial class PaymentPolicyScreen : ScreenBase, IRefreshable
    {
        private PaymentPolicyClient _client;

        public PaymentPolicyScreen()
        {
            InitializeComponent();

            // Fonts and colors that come from the theme (the Designer only places things)
            lblTitle.Font = F.B(21f);
            lblTitle.ForeColor = Theme.InkBlue;
            foreach (Label title in new[] { lblReminderTitle, lblPauseTitle, lblTerminateTitle }) { title.Font = F.B(11f); title.ForeColor = Theme.InkBlue; }
            foreach (Label help in new[] { lblReminderHelp, lblPauseHelp, lblTerminateHelp, lblIntro }) { help.Font = F.R(9.5f); help.ForeColor = Theme.StormBlue; }

            if (IsDesignTime) return;

            _client = new PaymentPolicyClient(App.Api);

            // only the Admin can change the policy
            bool admin = App.Session.Role == "Admin";
            foreach (NumericUpDown n in new[] { numReminder, numPause, numTerminate }) { n.Enabled = admin; n.ValueChanged += (s, e) => ShowExample(); }
            btnSave.Visible = admin;
            btnDefaults.Visible = admin;

            btnSave.Click += async (s, e) => await RunAsync(SaveAsync, "Payment Policy");
            btnDefaults.Click += (s, e) => Fill(7, 30, 60);

            ShowExample();
            Load += async (s, e) => await RunAsync(LoadAsync, "Payment Policy");
        }

        // Inside the Settings tabs the page title comes from the tab screen
        public void EmbedInTabs()
        {
            headerPanel.Visible = false;
        }

        public Task RefreshAsync()
        {
            return RunAsync(LoadAsync, "Payment Policy");
        }

        private async Task LoadAsync()
        {
            int id = BeginLoad();
            var result = await _client.GetAsync();
            if (!IsLatest(id)) return;

            if (!result.Success) { ShowError(result.Error, "Payment Policy"); return; }
            if (result.Data != null) Fill(result.Data.ReminderAfterDays, result.Data.PauseAfterDays, result.Data.TerminateAfterDays);
        }

        private void Fill(int reminder, int pause, int terminate)
        {
            numReminder.Value = reminder;
            numPause.Value = pause;
            numTerminate.Value = terminate;
            ShowExample();
        }

        private async Task SaveAsync()
        {
            var dto = new PaymentPolicy
            {
                ReminderAfterDays = (int)numReminder.Value,
                PauseAfterDays = (int)numPause.Value,
                TerminateAfterDays = (int)numTerminate.Value
            };

            // the same rules the server applies, so the message appears straight away
            if (dto.ReminderAfterDays >= dto.PauseAfterDays) { MessageBox.Show(FindForm(), "The reminder must come before the pause.", "Payment Policy"); return; }
            if (dto.PauseAfterDays >= dto.TerminateAfterDays) { MessageBox.Show(FindForm(), "The pause must come before the termination.", "Payment Policy"); return; }

            var result = await _client.SaveAsync(dto);
            if (!IsAlive) return;

            if (!result.Success) { ShowError(result.Error, "Payment Policy"); return; }
            MessageBox.Show(FindForm(), "The payment policy was saved. The new days apply from the next check.", "Payment Policy");
        }

        // A worked example, so the numbers mean something
        private void ShowExample()
        {
            DateTime due = new DateTime(2027, 1, 1);
            Func<decimal, string> day = n => due.AddDays((double)n).ToString("MMM d");
            lblExample.Text = "Example: a payment due on " + due.ToString("MMM d") + ". You get a reminder on " + day(numReminder.Value)
                            + ", a request to pause their work on " + day(numPause.Value)
                            + ", and a request to end their contract on " + day(numTerminate.Value) + ", if it is still unpaid.";
            lblExample.Font = F.R(9.5f);
            lblExample.ForeColor = Theme.InkBlue;
        }
    }
}