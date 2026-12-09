using System.Collections.Generic;
using System.Threading.Tasks;
using MomentumCRM.Models;

namespace MomentumCRM.Services
{
    // Inquiries, Complaints and Feedback through the API
    public class InteractionClient
    {
        private readonly ApiClient _api;

        public InteractionClient(ApiClient api)
        {
            _api = api;
        }

        // branchId null = all branches (the API holds Managers and Staff to their own branch anyway)
        // archived true = archived records only
        public Task<ApiResponse<List<InteractionDto>>> ListAsync(InteractionKind kind, int? branchId, bool archived = false)
        {
            string url = "api/interactions/" + kind + "?archived=" + (archived ? "true" : "false");
            if (branchId.HasValue) url += "&branchId=" + branchId.Value;
            return _api.GetAsync<List<InteractionDto>>(url);
        }

        public Task<ApiResponse<List<CustomerOption>>> CustomerOptionsAsync(InteractionKind kind)
        {
            return _api.GetAsync<List<CustomerOption>>("api/interactions/" + kind + "/customers");
        }

        public Task<ApiResponse<int>> AddAsync(InteractionKind kind, InteractionDto x)
        {
            return _api.PostAsync<int>("api/interactions/" + kind, x);
        }

        public Task<ApiResponse<object>> UpdateAsync(InteractionKind kind, InteractionDto x)
        {
            return _api.PutAsync("api/interactions/" + kind + "/" + x.InteractionId, x);
        }

        // archive true = archive, false = restore
        public Task<ApiResponse<object>> ArchiveAsync(InteractionKind kind, int id, bool archive)
        {
            return _api.PutAsync("api/interactions/" + kind + "/" + id + "/archive?archived=" + (archive ? "true" : "false"), new object());
        }
    }
}