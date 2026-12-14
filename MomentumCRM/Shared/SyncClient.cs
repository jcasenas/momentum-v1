using System.Threading.Tasks;
using MomentumCRM.domain.entities;

namespace MomentumCRM.Services
{
    public class SyncClient
    {
        private readonly ApiClient _api;

        public SyncClient(ApiClient api)
        {
            _api = api;
        }

        public Task<ApiResponse<SyncStatus>> StatusAsync()
        {
            return _api.GetAsync<SyncStatus>("api/sync/status");
        }

        public Task<ApiResponse<SyncStatus>> RunAsync()
        {
            return _api.PostAsync<SyncStatus>("api/sync/run", new object());
        }
    }
}