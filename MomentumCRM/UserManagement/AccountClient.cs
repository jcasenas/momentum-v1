using System.Threading.Tasks;
using MomentumCRM.domain.entities;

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
            return _api.PutAsync("api/account/password", new Employee { CurrentPassword = currentPassword, Password = newPassword });
        }
    }
}