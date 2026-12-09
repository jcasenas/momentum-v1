using System.Collections.Generic;
using System.Threading.Tasks;
using MomentumCRM.Models;

namespace MomentumCRM.Services
{
    public class BranchClient
    {
        private readonly ApiClient _api;

        public BranchClient(ApiClient api)
        {
            _api = api;
        }

        // Settings screen (Admin): every branch, active or not, with how many users and customers it has
        public Task<ApiResponse<List<BranchDto>>> ListAllAsync()
        {
            return _api.GetAsync<List<BranchDto>>("api/branches?all=true");
        }

        public Task<ApiResponse<int>> AddAsync(BranchDto x)
        {
            return _api.PostAsync<int>("api/branches", x);
        }

        public Task<ApiResponse<object>> UpdateAsync(BranchDto x)
        {
            return _api.PutAsync("api/branches/" + x.Id, x);
        }

        public Task<ApiResponse<object>> DeleteAsync(int id)
        {
            return _api.DeleteAsync("api/branches/" + id);
        }

        // Admin gets every branch, everyone else only their own
        public Task<ApiResponse<List<BranchDto>>> ListAsync()
        {
            return _api.GetAsync<List<BranchDto>>("api/branches");
        }
    }
}