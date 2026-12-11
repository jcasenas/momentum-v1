using System.Collections.Generic;
using System.Threading.Tasks;
using MomentumCRM.domain.entities;
using MomentumCRM.Models;

namespace MomentumCRM.Services
{
    // Retainer tiers, retainers and contracts through the API
    public class AgreementClient
    {
        private readonly ApiClient _api;

        public AgreementClient(ApiClient api)
        {
            _api = api;
        }

        private static string Branch(int? branchId, bool archived)
        {
            return "?archived=" + (archived ? "true" : "false") + (branchId.HasValue ? "&branchId=" + branchId.Value : "");
        }

        // ---------- tiers ----------
        public Task<ApiResponse<List<RetainerTier>>> TiersAsync(bool activeOnly, bool archived = false)
        {
            return _api.GetAsync<List<RetainerTier>>("api/tiers?activeOnly=" + (activeOnly ? "true" : "false") + "&archived=" + (archived ? "true" : "false"));
        }

        public Task<ApiResponse<int>> AddTierAsync(RetainerTier x)
        {
            return _api.PostAsync<int>("api/tiers", x);
        }

        public Task<ApiResponse<object>> UpdateTierAsync(RetainerTier x)
        {
            return _api.PutAsync("api/tiers/" + x.RetainerTierId, x);
        }

        // archive true = archive, false = restore
        public Task<ApiResponse<object>> ArchiveTierAsync(int id, bool archive)
        {
            return _api.PutAsync("api/tiers/" + id + "/archive?archived=" + (archive ? "true" : "false"), new object());
        }

        // ---------- retainers ----------
        public Task<ApiResponse<List<Retainer>>> RetainersAsync(int? branchId, bool archived = false)
        {
            return _api.GetAsync<List<Retainer>>("api/retainers" + Branch(branchId, archived));
        }

        public Task<ApiResponse<int>> AddRetainerAsync(Retainer x)
        {
            return _api.PostAsync<int>("api/retainers", x);
        }

        public Task<ApiResponse<object>> UpdateRetainerAsync(Retainer x)
        {
            return _api.PutAsync("api/retainers/" + x.RetainerId, x);
        }

        public Task<ApiResponse<object>> ArchiveRetainerAsync(int id, bool archive)
        {
            return _api.PutAsync("api/retainers/" + id + "/archive?archived=" + (archive ? "true" : "false"), new object());
        }

        // ---------- contracts ----------
        public Task<ApiResponse<List<Contract>>> ContractsAsync(int? branchId, bool archived = false)
        {
            return _api.GetAsync<List<Contract>>("api/contracts" + Branch(branchId, archived));
        }

        public Task<ApiResponse<int>> AddContractAsync(Contract x)
        {
            return _api.PostAsync<int>("api/contracts", x);
        }

        public Task<ApiResponse<object>> UpdateContractAsync(Contract x)
        {
            return _api.PutAsync("api/contracts/" + x.ContractId, x);
        }

        public Task<ApiResponse<object>> ArchiveContractAsync(int id, bool archive)
        {
            return _api.PutAsync("api/contracts/" + id + "/archive?archived=" + (archive ? "true" : "false"), new object());
        }
    }
}