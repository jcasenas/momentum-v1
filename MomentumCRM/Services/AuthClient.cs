using System.Threading.Tasks;
using MomentumCRM.Models;

namespace MomentumCRM.Services
{
    public class AuthClient
    {
        private readonly ApiClient _api;

        public AuthClient(ApiClient api)
        {
            _api = api;
        }

        // On success the token is stored, so every later call is signed in
        public async Task<LoginResponse> LoginAsync(string username, string password)
        {
            var r = await _api.PostAsync<LoginResponse>("api/auth/login",
                new { Username = username, Password = password });

            if (!r.Success || r.Data == null)
                return new LoginResponse { Success = false, Message = r.Error };

            if (r.Data.Success) _api.SetToken(r.Data.Token);
            return r.Data;
        }

        public void Logout()
        {
            _api.SetToken(null);
        }
    }
}