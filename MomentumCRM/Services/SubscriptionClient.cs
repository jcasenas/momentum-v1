using System.Threading.Tasks;
using MomentumCRM.Models;

namespace MomentumCRM.Services
{
    // The agency's plan and the terms and conditions
    public class SubscriptionClient
    {
        private readonly ApiClient _api;

        public SubscriptionClient(ApiClient api)
        {
            _api = api;
        }

        // Admin only
        public Task<ApiResponse<SubscriptionDto>> GetAsync()
        {
            return _api.GetAsync<SubscriptionDto>("api/subscription");
        }

        public Task<ApiResponse<TermsDto>> LatestTermsAsync()
        {
            return _api.GetAsync<TermsDto>("api/terms/latest");
        }

        public Task<ApiResponse<object>> AcceptTermsAsync()
        {
            return _api.PostAsync<object>("api/terms/accept", new object());
        }

        // Admin only: the latest terms and who has accepted them
        public Task<ApiResponse<TermsReportDto>> TermsReportAsync()
        {
            return _api.GetAsync<TermsReportDto>("api/terms/report");
        }
    }
}