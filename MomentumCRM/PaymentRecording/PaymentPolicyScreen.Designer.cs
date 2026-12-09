namespace MomentumCRM.UserControls
{
    partial class PaymentPolicyScreen
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.Panel headerPanel;
        private System.Windows.Forms.Label lblEyebrow;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblSubtitle;

        private System.Windows.Forms.Panel scrollPanel;
        private System.Windows.Forms.Panel cardPanel;
        private System.Windows.Forms.Label lblIntro;
        private System.Windows.Forms.Label lblReminderTitle;
        private System.Windows.Forms.Label lblReminderHelp;
        private System.Windows.Forms.NumericUpDown numReminder;
        private System.Windows.Forms.Label lblReminderUnit;
        private System.Windows.Forms.Panel rule1;
        private System.Windows.Forms.Label lblPauseTitle;
        private System.Windows.Forms.Label lblPauseHelp;
        private System.Windows.Forms.NumericUpDown numPause;
        private System.Windows.Forms.Label lblPauseUnit;
        private System.Windows.Forms.Panel rule2;
        private System.Windows.Forms.Label lblTerminateTitle;
        private System.Windows.Forms.Label lblTerminateHelp;
        private System.Windows.Forms.NumericUpDown numTerminate;
        private System.Windows.Forms.Label lblTerminateUnit;
        private System.Windows.Forms.Panel rule3;
        private System.Windows.Forms.Label lblExample;
        private MomentumCRM.UIComponents.StyledButton btnSave;
        private MomentumCRM.UIComponents.StyledButton btnDefaults;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.headerPanel = new System.Windows.Forms.Panel();
            this.lblEyebrow = new System.Windows.Forms.Label();
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblSubtitle = new System.Windows.Forms.Label();
            this.scrollPanel = new System.Windows.Forms.Panel();
            this.cardPanel = new System.Windows.Forms.Panel();
            this.lblIntro = new System.Windows.Forms.Label();
            this.lblReminderTitle = new System.Windows.Forms.Label();
            this.lblReminderHelp = new System.Windows.Forms.Label();
            this.numReminder = new System.Windows.Forms.NumericUpDown();
            this.lblReminderUnit = new System.Windows.Forms.Label();
            this.rule1 = new System.Windows.Forms.Panel();
            this.lblPauseTitle = new System.Windows.Forms.Label();
            this.lblPauseHelp = new System.Windows.Forms.Label();
            this.numPause = new System.Windows.Forms.NumericUpDown();
            this.lblPauseUnit = new System.Windows.Forms.Label();
            this.rule2 = new System.Windows.Forms.Panel();
            this.lblTerminateTitle = new System.Windows.Forms.Label();
            this.lblTerminateHelp = new System.Windows.Forms.Label();
            this.numTerminate = new System.Windows.Forms.NumericUpDown();
            this.lblTerminateUnit = new System.Windows.Forms.Label();
            this.rule3 = new System.Windows.Forms.Panel();
            this.lblExample = new System.Windows.Forms.Label();
            this.btnSave = new MomentumCRM.UIComponents.StyledButton();
            this.btnDefaults = new MomentumCRM.UIComponents.StyledButton();
            this.headerPanel.SuspendLayout();
            this.scrollPanel.SuspendLayout();
            this.cardPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numReminder)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numPause)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numTerminate)).BeginInit();
            this.SuspendLayout();

            // headerPanel
            this.headerPanel.BackColor = System.Drawing.Color.FromArgb(244, 245, 248);
            this.headerPanel.Controls.Add(this.lblEyebrow);
            this.headerPanel.Controls.Add(this.lblTitle);
            this.headerPanel.Controls.Add(this.lblSubtitle);
            this.headerPanel.Dock = System.Windows.Forms.DockStyle.Top;
            this.headerPanel.Size = new System.Drawing.Size(1000, 110);

            // lblEyebrow
            this.lblEyebrow.AutoSize = true;
            this.lblEyebrow.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblEyebrow.ForeColor = System.Drawing.Color.FromArgb(48, 92, 222);
            this.lblEyebrow.Location = new System.Drawing.Point(24, 20);
            this.lblEyebrow.Text = "AGENCY";

            // lblTitle
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 21F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(10, 18, 44);
            this.lblTitle.Location = new System.Drawing.Point(20, 38);
            this.lblTitle.Text = "Payment Policy";
            this.lblTitle.UseMnemonic = false;

            // lblSubtitle
            this.lblSubtitle.AutoSize = true;
            this.lblSubtitle.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.lblSubtitle.ForeColor = System.Drawing.Color.FromArgb(104, 117, 156);
            this.lblSubtitle.Location = new System.Drawing.Point(24, 82);
            this.lblSubtitle.Text = "When an overdue payment becomes a reminder, a pause and a termination.";

            // scrollPanel
            this.scrollPanel.AutoScroll = true;
            this.scrollPanel.BackColor = System.Drawing.Color.FromArgb(244, 245, 248);
            this.scrollPanel.Controls.Add(this.cardPanel);
            this.scrollPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.scrollPanel.Padding = new System.Windows.Forms.Padding(0, 0, 0, 16);

            // cardPanel
            this.cardPanel.BackColor = System.Drawing.Color.White;
            this.cardPanel.Controls.Add(this.lblIntro);
            this.cardPanel.Controls.Add(this.lblReminderTitle);
            this.cardPanel.Controls.Add(this.lblReminderHelp);
            this.cardPanel.Controls.Add(this.numReminder);
            this.cardPanel.Controls.Add(this.lblReminderUnit);
            this.cardPanel.Controls.Add(this.rule1);
            this.cardPanel.Controls.Add(this.lblPauseTitle);
            this.cardPanel.Controls.Add(this.lblPauseHelp);
            this.cardPanel.Controls.Add(this.numPause);
            this.cardPanel.Controls.Add(this.lblPauseUnit);
            this.cardPanel.Controls.Add(this.rule2);
            this.cardPanel.Controls.Add(this.lblTerminateTitle);
            this.cardPanel.Controls.Add(this.lblTerminateHelp);
            this.cardPanel.Controls.Add(this.numTerminate);
            this.cardPanel.Controls.Add(this.lblTerminateUnit);
            this.cardPanel.Controls.Add(this.rule3);
            this.cardPanel.Controls.Add(this.lblExample);
            this.cardPanel.Controls.Add(this.btnSave);
            this.cardPanel.Controls.Add(this.btnDefaults);
            this.cardPanel.Dock = System.Windows.Forms.DockStyle.Top;
            this.cardPanel.Size = new System.Drawing.Size(1000, 560);

            // lblIntro
            this.lblIntro.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblIntro.ForeColor = System.Drawing.Color.FromArgb(104, 117, 156);
            this.lblIntro.Location = new System.Drawing.Point(32, 28);
            this.lblIntro.Size = new System.Drawing.Size(900, 44);
            this.lblIntro.Text = "Momentum counts how many days a payment is overdue. At each step below it sends you a notice. Nothing is paused or ended until you approve it.";

            // ---- reminder ----
            this.lblReminderTitle.AutoSize = true;
            this.lblReminderTitle.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblReminderTitle.ForeColor = System.Drawing.Color.FromArgb(10, 18, 44);
            this.lblReminderTitle.Location = new System.Drawing.Point(32, 96);
            this.lblReminderTitle.Text = "Payment reminder";

            this.lblReminderHelp.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblReminderHelp.ForeColor = System.Drawing.Color.FromArgb(104, 117, 156);
            this.lblReminderHelp.Location = new System.Drawing.Point(32, 124);
            this.lblReminderHelp.Size = new System.Drawing.Size(640, 40);
            this.lblReminderHelp.Text = "You get a notice that the payment is late, so you can follow up with the customer. Work carries on.";

            this.numReminder.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.numReminder.Location = new System.Drawing.Point(720, 100);
            this.numReminder.Maximum = new decimal(new int[] { 365, 0, 0, 0 });
            this.numReminder.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            this.numReminder.Size = new System.Drawing.Size(90, 32);
            this.numReminder.Value = new decimal(new int[] { 7, 0, 0, 0 });

            this.lblReminderUnit.AutoSize = true;
            this.lblReminderUnit.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblReminderUnit.ForeColor = System.Drawing.Color.FromArgb(104, 117, 156);
            this.lblReminderUnit.Location = new System.Drawing.Point(820, 105);
            this.lblReminderUnit.Text = "days overdue";

            this.rule1.BackColor = System.Drawing.Color.FromArgb(238, 242, 252);
            this.rule1.Location = new System.Drawing.Point(32, 180);
            this.rule1.Size = new System.Drawing.Size(900, 1);

            // ---- pause ----
            this.lblPauseTitle.AutoSize = true;
            this.lblPauseTitle.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblPauseTitle.ForeColor = System.Drawing.Color.FromArgb(10, 18, 44);
            this.lblPauseTitle.Location = new System.Drawing.Point(32, 200);
            this.lblPauseTitle.Text = "Pause the customer's work";

            this.lblPauseHelp.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblPauseHelp.ForeColor = System.Drawing.Color.FromArgb(104, 117, 156);
            this.lblPauseHelp.Location = new System.Drawing.Point(32, 228);
            this.lblPauseHelp.Size = new System.Drawing.Size(640, 40);
            this.lblPauseHelp.Text = "You are asked to pause the retainer. If you approve, new requests and production steps stop until the payment is recorded, which resumes the work.";

            this.numPause.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.numPause.Location = new System.Drawing.Point(720, 204);
            this.numPause.Maximum = new decimal(new int[] { 365, 0, 0, 0 });
            this.numPause.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            this.numPause.Size = new System.Drawing.Size(90, 32);
            this.numPause.Value = new decimal(new int[] { 30, 0, 0, 0 });

            this.lblPauseUnit.AutoSize = true;
            this.lblPauseUnit.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblPauseUnit.ForeColor = System.Drawing.Color.FromArgb(104, 117, 156);
            this.lblPauseUnit.Location = new System.Drawing.Point(820, 209);
            this.lblPauseUnit.Text = "days overdue";

            this.rule2.BackColor = System.Drawing.Color.FromArgb(238, 242, 252);
            this.rule2.Location = new System.Drawing.Point(32, 284);
            this.rule2.Size = new System.Drawing.Size(900, 1);

            // ---- terminate ----
            this.lblTerminateTitle.AutoSize = true;
            this.lblTerminateTitle.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblTerminateTitle.ForeColor = System.Drawing.Color.FromArgb(10, 18, 44);
            this.lblTerminateTitle.Location = new System.Drawing.Point(32, 304);
            this.lblTerminateTitle.Text = "End the contract";

            this.lblTerminateHelp.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblTerminateHelp.ForeColor = System.Drawing.Color.FromArgb(104, 117, 156);
            this.lblTerminateHelp.Location = new System.Drawing.Point(32, 332);
            this.lblTerminateHelp.Size = new System.Drawing.Size(640, 40);
            this.lblTerminateHelp.Text = "You are asked to end the agreement. If you approve, the contract is Terminated, the retainer Cancelled and the customer Churned. What they owe stays on record.";

            this.numTerminate.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.numTerminate.Location = new System.Drawing.Point(720, 308);
            this.numTerminate.Maximum = new decimal(new int[] { 365, 0, 0, 0 });
            this.numTerminate.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            this.numTerminate.Size = new System.Drawing.Size(90, 32);
            this.numTerminate.Value = new decimal(new int[] { 60, 0, 0, 0 });

            this.lblTerminateUnit.AutoSize = true;
            this.lblTerminateUnit.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblTerminateUnit.ForeColor = System.Drawing.Color.FromArgb(104, 117, 156);
            this.lblTerminateUnit.Location = new System.Drawing.Point(820, 313);
            this.lblTerminateUnit.Text = "days overdue";

            this.rule3.BackColor = System.Drawing.Color.FromArgb(238, 242, 252);
            this.rule3.Location = new System.Drawing.Point(32, 388);
            this.rule3.Size = new System.Drawing.Size(900, 1);

            // lblExample
            this.lblExample.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblExample.ForeColor = System.Drawing.Color.FromArgb(10, 18, 44);
            this.lblExample.Location = new System.Drawing.Point(32, 408);
            this.lblExample.Size = new System.Drawing.Size(900, 44);
            this.lblExample.Text = "Example";

            // btnSave
            this.btnSave.Kind = MomentumCRM.UIComponents.ButtonKind.Primary;
            this.btnSave.Location = new System.Drawing.Point(32, 476);
            this.btnSave.Size = new System.Drawing.Size(160, 42);
            this.btnSave.Text = "Save policy";

            // btnDefaults
            this.btnDefaults.Kind = MomentumCRM.UIComponents.ButtonKind.Outline;
            this.btnDefaults.Location = new System.Drawing.Point(208, 476);
            this.btnDefaults.Size = new System.Drawing.Size(260, 42);
            this.btnDefaults.Text = "Use common defaults (7 / 30 / 60)";

            // PaymentPolicyScreen
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(244, 245, 248);
            this.Controls.Add(this.scrollPanel);
            this.Controls.Add(this.headerPanel);
            this.Size = new System.Drawing.Size(1000, 600);

            this.headerPanel.ResumeLayout(false);
            this.headerPanel.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numReminder)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numPause)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numTerminate)).EndInit();
            this.cardPanel.ResumeLayout(false);
            this.cardPanel.PerformLayout();
            this.scrollPanel.ResumeLayout(false);
            this.ResumeLayout(false);
        }
    }
}
