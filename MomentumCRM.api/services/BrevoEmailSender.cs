using System.Net.Http;
using System.Text;
using System.Text.Json;

namespace MomentumCRM.api.services
{
    // Sends one email through Brevo's transactional API (POST /v3/smtp/email).
    // Settings (user-secrets or appsettings, never in source): Brevo:ApiKey, Brevo:SenderEmail (a sender verified in Brevo), Brevo:SenderName
    public class BrevoEmailSender
    {
        private static readonly HttpClient Http = new HttpClient { Timeout = TimeSpan.FromSeconds(15) };

        private readonly string _apiKey;
        private readonly string _senderEmail;
        private readonly string _senderName;

        public BrevoEmailSender(IConfiguration config)
        {
            _apiKey = config["Brevo:ApiKey"] ?? "";
            _senderEmail = config["Brevo:SenderEmail"] ?? "";
            _senderName = config["Brevo:SenderName"] ?? "Momentum";
        }

        public bool IsConfigured => _apiKey.Length > 0 && _senderEmail.Length > 0;

        // Null when Brevo accepted the email, otherwise why not
        public async Task<string?> SendAsync(string toEmail, string toName, string subject, string html)
        {
            if (!IsConfigured) return "Email isn't set up on the server yet (Brevo:ApiKey and Brevo:SenderEmail).";

            var body = JsonSerializer.Serialize(new
            {
                sender = new { name = _senderName, email = _senderEmail },
                to = new[] { new { email = toEmail, name = toName } },
                subject,
                htmlContent = html
            });

            using var request = new HttpRequestMessage(HttpMethod.Post, "https://api.brevo.com/v3/smtp/email");
            request.Headers.Add("api-key", _apiKey);
            request.Headers.Add("accept", "application/json");
            request.Content = new StringContent(body, Encoding.UTF8, "application/json");

            try
            {
                using var response = await Http.SendAsync(request);
                if (response.IsSuccessStatusCode) return null;

                string detail = await response.Content.ReadAsStringAsync();
                if (detail.Length > 200) detail = detail.Substring(0, 200);
                return "Brevo did not accept the email (" + (int)response.StatusCode + "). " + detail;
            }
            catch (Exception ex)
            {
                return "The email could not be sent: " + ex.Message;
            }
        }
    }
}