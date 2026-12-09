using System.Collections.Generic;
using System.Threading.Tasks;
using MomentumCRM.Models;

namespace MomentumCRM.Services
{
    // The agency's team (Admin only)
    public class UserClient
    {
        private readonly ApiClient _api;

        public UserClient(ApiClient api)
        {
            _api = api;
        }

        public Task<ApiResponse<List<UserDto>>> ListAsync()
        {
            return _api.GetAsync<List<UserDto>>("api/users");
        }

        public Task<ApiResponse<int>> AddAsync(UserDto x)
        {
            return _api.PostAsync<int>("api/users", x);
        }

        public Task<ApiResponse<object>> UpdateAsync(UserDto x)
        {
            return _api.PutAsync("api/users/" + x.EmployeeId, x);
        }

        public Task<ApiResponse<object>> SetPasswordAsync(int id, string newPassword)
        {
            return _api.PutAsync("api/users/" + id + "/password", new { NewPassword = newPassword });
        }

        public Task<ApiResponse<object>> DeleteAsync(int id)
        {
            return _api.DeleteAsync("api/users/" + id);
        }
    }
}