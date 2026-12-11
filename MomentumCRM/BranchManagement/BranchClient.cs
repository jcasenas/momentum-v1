using System.Collections.Generic;
using System.Threading.Tasks;
using MomentumCRM.domain.entities;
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
        public Task<ApiResponse<List<Branch>>> ListAllAsync()
        {
            return _api.GetAsync<List<Branch>>("api/branches?all=true");
        }

        public Task<ApiResponse<int>> AddAsync(Branch x)
        {
            return _api.PostAsync<int>("api/branches", x);
        }

        public Task<ApiResponse<object>> UpdateAsync(Branch x)
        {
            return _api.PutAsync("api/branches/" + x.BranchId, x);
        }

        public Task<ApiResponse<object>> DeleteAsync(int id)
        {
            return _api.DeleteAsync("api/branches/" + id);
        }

        // Admin gets every branch, everyone else only their own (BranchId and Name only)
        public Task<ApiResponse<List<Branch>>> ListAsync()
        {
            return _api.GetAsync<List<Branch>>("api/branches");
        }
    }
}