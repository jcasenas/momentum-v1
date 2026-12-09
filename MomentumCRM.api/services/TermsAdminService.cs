using MomentumCRM.domain.dtos;
using MomentumCRM.domain.entities;
using MomentumCRM.domain.rules;
using MomentumCRM.infrastructure.data;

namespace MomentumCRM.api.services
{
    // Publishing new versions of the terms and conditions, for the Super Admin.
    // Everyone is asked to accept the newest version at their next login.
    public class TermsAdminService
    {
        private readonly MasterCrmDbContext _master;

        public TermsAdminService(MasterCrmDbContext master)
        {
            _master = master;
        }

        public List<TermsVersionDto> Versions()
        {
            var counts = _master.TermsAcceptances
                .GroupBy(a => a.TermsVersionId)
                .Select(g => new { VersionId = g.Key, Count = g.Count() })
                .ToList()
                .ToDictionary(x => x.VersionId, x => x.Count);

            return _master.TermsVersions
                .OrderByDescending(t => t.Version)
                .ToList()
                .Select(t => new TermsVersionDto
                {
                    Version = t.Version,
                    Title = t.Title,
                    Body = t.Body,
                    PublishedAt = t.PublishedAt,
                    AcceptedCount = counts.TryGetValue(t.TermsVersionId, out var n) ? n : 0
                })
                .ToList();
        }

        // Returns the new version number, or null with the problems in errors
        public int? Publish(PublishTermsRequest request, List<string> errors)
        {
            errors.AddRange(PlatformRules.ValidateTerms(request));
            if (errors.Count > 0) return null;

            int? highest = _master.TermsVersions.Max(t => (int?)t.Version);
            var terms = new TermsVersion
            {
                Version = (highest ?? 0) + 1,
                Title = request.Title.Trim(),
                Body = request.Body.Trim()
            };
            _master.TermsVersions.Add(terms);
            _master.SaveChanges();
            return terms.Version;
        }
    }
}