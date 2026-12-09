namespace MomentumCRM.Models
{
    public class LoginResponse
    {
        public bool Success { get; set; }
        public string Message { get; set; }
        public string Token { get; set; }
        public UserSession Session { get; set; }
        public bool NeedsTerms { get; set; }
    }
}