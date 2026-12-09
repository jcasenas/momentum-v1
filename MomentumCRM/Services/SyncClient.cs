using System.Threading.Tasks;
using MomentumCRM.Models;

namespace MomentumCRM.Services
{
    public class SyncClient
    {
        private readonly ApiClient _api;

        public SyncClient(ApiClient api)
        {
            _api = api;
        }

        public Task<ApiResponse<SyncStatusDto>> StatusAsync()
        {
            return _api.GetAsync<SyncStatusDto>("api/sync/status");
        }

        public Task<ApiResponse<SyncStatusDto>> RunAsync()
        {
            return _api.PostAsync<SyncStatusDto>("api/sync/run", new object());
        }
    }
}