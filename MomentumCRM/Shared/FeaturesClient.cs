using System.Threading.Tasks;
using MomentumCRM.domain.entities;

namespace MomentumCRM.Services
{
    public class FeaturesClient
    {
        private readonly ApiClient _api;

        public FeaturesClient(ApiClient api)
        {
            _api = api;
        }

        // The agency's current plan. Ask it: BusinessIntelligence, Branching.
        public Task<ApiResponse<SubscriptionPlan>> GetAsync()
        {
            return _api.GetAsync<SubscriptionPlan>("api/features");
        }
    }
}