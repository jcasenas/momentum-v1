using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using MomentumCRM.domain.entities;
using MomentumCRM.Helpers;
using MomentumCRM.Models;

namespace MomentumCRM.Services
{
    public class ReportResult
    {
        public bool Success { get; set; }
        public string Error { get; set; }
        public ReportTable Data { get; set; }
    }

    public class ReportClient
    {
        private readonly ApiClient _api;

        public ReportClient(ApiClient api)
        {
            _api = api;
        }

        // kind: payments, interactions, production, contracts, requests or customers
        public async Task<ReportResult> GetAsync(string kind, DateTime from, DateTime to, int? branchId)
        {
            string query = "?from=" + from.ToString("yyyy-MM-dd") + "&to=" + to.ToString("yyyy-MM-dd");
            if (branchId.HasValue) query += "&branchId=" + branchId.Value;

            ReportResult result;
            switch ((kind ?? "").ToLower())
            {
                case "payments": result = await Run<Payment>("payments", query, ReportBuilder.Payments); break;
                case "interactions": result = await Run<CustomerInteraction>("interactions", query, ReportBuilder.Interactions); break;
                case "production": result = await Run<Deliverable>("production", query, ReportBuilder.Production); break;
                case "contracts": result = await RunContracts(query, branchId); break;
                case "requests": result = await Run<ContentRequest>("requests", query, ReportBuilder.Requests); break;
                case "customers": result = await Run<Customer>("customers", query, ReportBuilder.Customers); break;
                case "retention": result = await Run<RetentionAction>("retention", query, ReportBuilder.Retention); break;
                default: return new ReportResult { Success = false, Error = "Unknown report." };
            }

            if (result.Success)
                result.Data.Subtitle = from.ToString("MMM d, yyyy") + " to " + to.ToString("MMM d, yyyy");
            return result;
        }

        private async Task<ReportResult> Run<T>(string path, string query, Func<List<T>, ReportTable> build)
        {
            var response = await _api.GetAsync<List<T>>("api/reports/" + path + query);
            if (!response.Success || response.Data == null)
                return new ReportResult { Success = false, Error = response.Error ?? "The report could not be loaded." };
            return new ReportResult { Success = true, Data = build(response.Data) };
        }

        // The contracts ending in the period, with the retainer each customer is on
        private async Task<ReportResult> RunContracts(string query, int? branchId)
        {
            var contracts = await _api.GetAsync<List<Contract>>("api/reports/contracts" + query);
            if (!contracts.Success || contracts.Data == null)
                return new ReportResult { Success = false, Error = contracts.Error ?? "The report could not be loaded." };

            var retainers = await _api.GetAsync<List<Retainer>>("api/reports/retainers" + (branchId.HasValue ? "?branchId=" + branchId.Value : ""));
            if (!retainers.Success || retainers.Data == null)
                return new ReportResult { Success = false, Error = retainers.Error ?? "The retainers could not be loaded." };

            return new ReportResult { Success = true, Data = ReportBuilder.Contracts(contracts.Data, retainers.Data) };
        }

        // ---------- the export history ----------
        // Adds a line to the history after a PDF was saved (returns the new id)
        public Task<ApiResponse<int>> LogExportAsync(ReportExport export)
        {
            return _api.PostAsync<int>("api/reports/exports", export);
        }

        // The recent exports, newest first (an Admin sees everyone's, a Manager only their own)
        public Task<ApiResponse<List<ReportExport>>> ExportsAsync(int take = 100)
        {
            return _api.GetAsync<List<ReportExport>>("api/reports/exports?take=" + take);
        }
    }
}