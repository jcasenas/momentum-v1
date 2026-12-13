using System.Collections.Generic;
using System.Threading.Tasks;
using MomentumCRM.domain.entities;
using MomentumCRM.Models;

namespace MomentumCRM.Services
{
    public class PromotionClient
    {
        private readonly ApiClient _api;

        public PromotionClient(ApiClient api)
        {
            _api = api;
        }

        // Archived promotions are left out unless includeArchived is true (the Promotions screen's "Archived" view)
        public Task<ApiResponse<List<Promotion>>> ListAsync(bool activeOnly, bool includeArchived = false)
        {
            return _api.GetAsync<List<Promotion>>("api/promotions?activeOnly=" + (activeOnly ? "true" : "false")
                                                  + "&includeArchived=" + (includeArchived ? "true" : "false"));
        }

        public Task<ApiResponse<int>> AddAsync(Promotion x)
        {
            return _api.PostAsync<int>("api/promotions", x);
        }

        public Task<ApiResponse<object>> UpdateAsync(Promotion x)
        {
            return _api.PutAsync("api/promotions/" + x.PromotionId, x);
        }

        // The on/off switch in the table
        public Task<ApiResponse<object>> SetActiveAsync(int id, bool isActive)
        {
            return _api.PutAsync("api/promotions/" + id + "/active?isActive=" + (isActive ? "true" : "false"), new object());
        }

        // Archive (soft delete) or restore. The API refuses while an Active retainer uses the promotion.
        public Task<ApiResponse<object>> ArchiveAsync(int id, bool archived)
        {
            return _api.PutAsync("api/promotions/" + id + "/archive?archived=" + (archived ? "true" : "false"), new object());
        }
    }
}