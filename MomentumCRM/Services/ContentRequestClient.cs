using System.Collections.Generic;
using System.Threading.Tasks;
using MomentumCRM.Models;

namespace MomentumCRM.Services
{
    public class ContentRequestClient
    {
        private readonly ApiClient _api;

        public ContentRequestClient(ApiClient api)
        {
            _api = api;
        }

        private static string Branch(int? branchId)
        {
            return branchId.HasValue ? "?branchId=" + branchId.Value : "";
        }

        public Task<ApiResponse<List<ContentRequestDto>>> ListAsync(int? branchId)
        {
            return _api.GetAsync<List<ContentRequestDto>>("api/content-requests" + Branch(branchId));
        }

        // Active customers for the dropdown
        public Task<ApiResponse<List<CustomerOption>>> CustomersAsync()
        {
            return _api.GetAsync<List<CustomerOption>>("api/content-requests/customers");
        }

        // The number shown on the menu
        public Task<ApiResponse<int>> PendingCountAsync(int? branchId)
        {
            return _api.GetAsync<int>("api/content-requests/pending-count" + Branch(branchId));
        }

        public Task<ApiResponse<int>> CreateAsync(ContentRequestDto x)
        {
            return _api.PostAsync<int>("api/content-requests", x);
        }

        public Task<ApiResponse<object>> UpdateAsync(ContentRequestDto x)
        {
            return _api.PutAsync("api/content-requests/" + x.ContentRequestId, x);
        }

        public Task<ApiResponse<object>> CancelAsync(int id)
        {
            return _api.PutAsync("api/content-requests/" + id + "/cancel", new object());
        }

        // Admin only: approve or reject (a note is required when rejecting)
        public Task<ApiResponse<object>> ReviewAsync(int id, bool approve, string note)
        {
            return _api.PutAsync("api/content-requests/" + id + "/review", new { Approve = approve, Note = note });
        }
    }
}