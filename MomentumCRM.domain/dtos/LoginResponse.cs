namespace MomentumCRM.domain.dtos
{
    public class LoginResponse
    {
        public bool Success { get; set; }

        public string Message { get; set; } = string.Empty;

        public string Token { get; set; } = string.Empty;   // sent back on every later request

        public UserSession? Session { get; set; }

        public bool NeedsTerms { get; set; }          // the user has not accepted the latest terms yet
    }
}