using System.Net;
using MomentumCRM.domain.entities;
using MomentumCRM.domain.enums;

namespace MomentumCRM.api.services
{
    // The wording of the emails about an overdue payment. Each one states only what is true when it is sent:
    // a reminder never says work is paused, and the paused and terminated emails are only sent once the Admin has approved them.
    public static class PaymentEmails
    {
        public class Mail
        {
            public string Subject = "";
            public string Html = "";
        }

        public static Mail Build(ReminderStage stage, string agency, string customer, DateTime forMonth, decimal amount,
                                 DateTime due, int daysOverdue, PaymentPolicy policy)
        {
            string month = forMonth.ToString("MMMM yyyy");
            string money = "PHP " + amount.ToString("N2");
            string name = WebUtility.HtmlEncode(customer);
            string agencyHtml = WebUtility.HtmlEncode(agency);
            string late = daysOverdue + (daysOverdue == 1 ? " day" : " days");
            string dueText = due.ToString("MMMM d, yyyy");

            string hello = "<p>Hi " + name + ",</p>";
            string closing = "<p>If you have any questions, just reply to your account manager.</p><p>" + agencyHtml + "</p>";
            var mail = new Mail();

            if (stage == ReminderStage.Paused)
            {
                mail.Subject = "Work on your account is paused: " + month + " payment";
                mail.Html = hello
                    + "<p>Your " + agencyHtml + " retainer payment of <b>" + money + "</b> for " + month + " was due on " + dueText
                    + " and is now <b>" + late + " overdue</b>.</p>"
                    + "<p>Because it has not been settled, <b>work on your account has been paused</b>. We will resume as soon as the payment is received.</p>"
                    + "<p>Please note that if the payment is still unpaid " + policy.TerminateAfterDays + " days after the due date ("
                    + due.AddDays(policy.TerminateAfterDays).ToString("MMMM d, yyyy") + "), the agreement may be ended.</p>"
                    + closing;
            }
            else if (stage == ReminderStage.Terminated)
            {
                mail.Subject = "Your agreement has ended: unpaid " + month + " payment";
                mail.Html = hello
                    + "<p>Your " + agencyHtml + " retainer payment of <b>" + money + "</b> for " + month + " was due on " + dueText
                    + " and stayed unpaid for <b>" + late + "</b>.</p>"
                    + "<p>As a result, <b>your agreement with " + agencyHtml + " has been ended</b> and work for your account has stopped.</p>"
                    + "<p>The unpaid amount remains owed. If you would like to settle it or discuss it with us, please reply to your account manager.</p>"
                    + "<p>" + agencyHtml + "</p>";
            }
            else
            {
                bool second = stage == ReminderStage.FollowUp;
                bool closeToPause = daysOverdue >= policy.PauseAfterDays;
                mail.Subject = (second ? "Second reminder: " : "Payment reminder: ") + month + " retainer";
                mail.Html = hello
                    + "<p>" + (second ? "We are following up on our earlier reminder. " : "This is a friendly reminder that ")
                    + "your " + agencyHtml + " retainer payment of <b>" + money + "</b> for " + month + " was due on " + dueText
                    + " and has not been received yet (" + late + " overdue).</p>"
                    + "<p>If you have already paid, thank you, and please disregard this message. Otherwise, please settle it at your earliest convenience.</p>"
                    + (closeToPause
                        ? "<p>Your payment is now well overdue. Please settle it right away, as a longer delay may lead to work on your account being paused.</p>"
                        : "<p>To keep your content on schedule, please make the payment by <b>" + due.AddDays(policy.PauseAfterDays).ToString("MMMM d, yyyy")
                          + "</b>. After that date, work on your account is paused until the payment is settled.</p>")
                    + closing;
            }
            return mail;
        }
    }
}