using System.Threading.Tasks;
using MomentumCRM.domain.entities;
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

        // On success the answer is the UserSession and its token is stored, so every later call is signed in.
        // On failure the error holds the reason (wrong password, suspended agency, subscription ended...).
        public async Task<ApiResponse<UserSession>> LoginAsync(string username, string password)
        {
            var r = await _api.PostAsync<UserSession>("api/auth/login", new Employee { Username = username, Password = password });

            if (r.Success && r.Data != null) _api.SetToken(r.Data.Token);
            return r;
        }

        public void Logout()
        {
            _api.SetToken(null);
        }
    }
}