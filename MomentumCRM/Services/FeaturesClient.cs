using System.Threading.Tasks;
using MomentumCRM.Models;

namespace MomentumCRM.Services
{
    public class FeaturesClient
    {
        private readonly ApiClient _api;

        public FeaturesClient(ApiClient api)
        {
            _api = api;
        }

        public Task<ApiResponse<FeaturesDto>> GetAsync()
        {
            return _api.GetAsync<FeaturesDto>("api/features");
        }
    }
}