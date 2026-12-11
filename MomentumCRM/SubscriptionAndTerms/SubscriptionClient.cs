using System.Collections.Generic;
using System.Threading.Tasks;
using MomentumCRM.domain.entities;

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

        // Admin only: the agency's periods, newest first. The first one is the current plan, with what it uses.
        public Task<ApiResponse<List<CompanySubscription>>> GetAsync()
        {
            return _api.GetAsync<List<CompanySubscription>>("api/subscription");
        }

        public Task<ApiResponse<TermsVersion>> LatestTermsAsync()
        {
            return _api.GetAsync<TermsVersion>("api/terms/latest");
        }

        public Task<ApiResponse<object>> AcceptTermsAsync()
        {
            return _api.PostAsync<object>("api/terms/accept", new object());
        }

        // Admin only: who in the agency has accepted which version
        public Task<ApiResponse<List<TermsAcceptance>>> TermsReportAsync()
        {
            return _api.GetAsync<List<TermsAcceptance>>("api/terms/report");
        }
    }
}