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

        public Task<ApiResponse<List<Promotion>>> ListAsync(bool activeOnly)
        {
            return _api.GetAsync<List<Promotion>>("api/promotions?activeOnly=" + (activeOnly ? "true" : "false"));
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

        public Task<ApiResponse<object>> DeleteAsync(int id)
        {
            return _api.DeleteAsync("api/promotions/" + id);
        }
    }
}