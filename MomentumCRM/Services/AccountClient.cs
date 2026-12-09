using System.Threading.Tasks;

namespace MomentumCRM.Services
{
    public class AccountClient
    {
        private readonly ApiClient _api;

        public AccountClient(ApiClient api)
        {
            _api = api;
        }

        // Changes the logged-in person's own password
        public Task<ApiResponse<object>> ChangePasswordAsync(string currentPassword, string newPassword)
        {
            return _api.PutAsync("api/account/password", new { CurrentPassword = currentPassword, NewPassword = newPassword });
        }
    }
}