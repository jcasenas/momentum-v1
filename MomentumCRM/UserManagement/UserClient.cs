using System.Collections.Generic;
using System.Threading.Tasks;
using MomentumCRM.domain.entities;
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

        public Task<ApiResponse<List<Employee>>> ListAsync()
        {
            return _api.GetAsync<List<Employee>>("api/users");
        }

        public Task<ApiResponse<int>> AddAsync(Employee x)
        {
            return _api.PostAsync<int>("api/users", x);
        }

        public Task<ApiResponse<object>> UpdateAsync(Employee x)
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