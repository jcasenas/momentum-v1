using System.Collections.Concurrent;
using System.Security.Cryptography;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.EntityFrameworkCore;
using MomentumCRM.infrastructure.data;

namespace MomentumCRM.api.services
{
    // Connection strings saved for agencies in the Master database, encrypted with ASP.NET Data Protection.
    // If the encryption keys are lost (a new machine), the saved strings can't be read: enter them again in Settings.
    public class StoredTenantConnections : ITenantConnectionResolver
    {
        private readonly IServiceScopeFactory _scopes;
        private readonly IDataProtector _protector;
        private readonly ConcurrentDictionary<string, string?> _cache = new ConcurrentDictionary<string, string?>();

        public StoredTenantConnections(IServiceScopeFactory scopes, IDataProtectionProvider provider)
        {
            _scopes = scopes;
            _protector = provider.CreateProtector("Momentum.TenantConnections.v1");
        }

        public string? GetStoredConnection(string companyCode)
        {
            if (_cache.TryGetValue(companyCode, out var cached)) return cached;

            using var scope = _scopes.CreateScope();
            var master = scope.ServiceProvider.GetRequiredService<MasterCrmDbContext>();
            string? protectedText = master.CompanyDatabases
                .AsNoTracking()
                .Where(d => d.IsActive && d.Company!.CompanyCode == companyCode)
                .Select(d => d.ConnectionStringProtected)
                .FirstOrDefault();

            string? plain = null;
            if (!string.IsNullOrEmpty(protectedText))
            {
                try { plain = _protector.Unprotect(protectedText); }
                catch (CryptographicException) { }
            }

            _cache[companyCode] = plain;
            return plain;
        }

        public string Protect(string plain)
        {
            return _protector.Protect(plain);
        }

        // Call after saving a new connection so it is read again
        public void Forget(string companyCode)
        {
            _cache.TryRemove(companyCode, out _);
        }
    }
}