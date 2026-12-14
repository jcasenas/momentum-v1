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

        public Task<ApiResponse<List<Employee>>> ListAsync(bool includeArchived = false)
        {
            return _api.GetAsync<List<Employee>>("api/users" + (includeArchived ? "?includeArchived=true" : ""));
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
            return _api.PutAsync("api/users/" + id + "/password", new Employee { Password = newPassword });
        }

        // Archive (soft delete) or restore a user
        public Task<ApiResponse<object>> ArchiveAsync(int id, bool archived)
        {
            return _api.PutAsync("api/users/" + id + "/archive?archived=" + (archived ? "true" : "false"), new object());
        }
    }
}