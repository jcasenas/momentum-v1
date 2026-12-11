using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MomentumCRM.api.services;
using MomentumCRM.domain.dtos;
using MomentumCRM.domain.entities;
using MomentumCRM.domain.enums;
using MomentumCRM.domain.rules;
using MomentumCRM.infrastructure.data;
using MomentumCRM.infrastructure.repositories;

namespace MomentumCRM.api.Controllers
{
    // Everyone logged in, including the Super Admin, can read and accept the latest terms.
    // Only an agency Admin sees who in the agency has accepted them. The Super Admin publishes new versions.
    [ApiController]
    [Authorize]
    [Route("api/terms")]
    public class TermsController : ControllerBase
    {
        private readonly MasterCrmDbContext _master;
        private readonly TenantDbContextFactory _tenants;

        public TermsController(MasterCrmDbContext master, TenantDbContextFactory tenants)
        {
            _master = master;
            _tenants = tenants;
        }

        private TermsVersion? Latest()
        {
            return _master.TermsVersions.AsNoTracking().OrderByDescending(t => t.Version).FirstOrDefault();
        }

        // GET api/terms/latest   (the terms live in Master, so no agency database is needed)
        [HttpGet("latest")]
        public ActionResult<TermsVersion> LatestTerms()
        {
            var session = TokenService.ReadSession(User);
            var latest = Latest();
            if (latest == null) return NotFound();

            return new TermsVersion
            {
                TermsVersionId = latest.TermsVersionId,
                Version = latest.Version,
                Title = latest.Title,
                Body = latest.Body,
                PublishedAt = latest.PublishedAt,
                AcceptedByMe = _master.TermsAcceptances.Any(a => a.IdentityUserId == session.IdentityUserId
                                                              && a.TermsVersionId == latest.TermsVersionId)
            };
        }

        // POST api/terms/accept   (the logged-in user accepts the latest version, once)
        [HttpPost("accept")]
        public IActionResult Accept()
        {
            var session = TokenService.ReadSession(User);
            var latest = Latest();
            if (latest == null) return NoContent();

            bool already = _master.TermsAcceptances.Any(a => a.IdentityUserId == session.IdentityUserId
                                                          && a.TermsVersionId == latest.TermsVersionId);
            if (!already)
            {
                _master.TermsAcceptances.Add(new TermsAcceptance
                {
                    IdentityUserId = session.IdentityUserId,
                    TermsVersionId = latest.TermsVersionId
                });
                _master.SaveChanges();
            }
            return NoContent();
        }

        // GET api/terms/versions   (Super Admin: every published version, newest first)
        [HttpGet("versions")]
        [Authorize(Roles = "SuperAdmin")]
        public ActionResult<List<TermsVersion>> Versions()
        {
            var counts = _master.TermsAcceptances
                .GroupBy(a => a.TermsVersionId)
                .Select(g => new { VersionId = g.Key, Count = g.Count() })
                .ToList()
                .ToDictionary(x => x.VersionId, x => x.Count);

            return _master.TermsVersions
                .OrderByDescending(t => t.Version)
                .ToList()
                .Select(t => new TermsVersion
                {
                    TermsVersionId = t.TermsVersionId,
                    Version = t.Version,
                    Title = t.Title,
                    Body = t.Body,
                    PublishedAt = t.PublishedAt,
                    AcceptedCount = counts.TryGetValue(t.TermsVersionId, out var n) ? n : 0
                })
                .ToList();
        }

        // POST api/terms/versions   (Super Admin: publish a new version; everyone accepts it at their next login)
        // Returns the new version number. Published terms are a legal record, so they are never edited or deleted.
        [HttpPost("versions")]
        [Authorize(Roles = "SuperAdmin")]
        public ActionResult<int> Publish(TermsVersion request)
        {
            var errors = PlatformRules.ValidateTerms(request);
            if (errors.Count > 0) return BadRequest(new ErrorResponse { Errors = errors });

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

        // GET api/terms/report   (agency Admin: who in the agency accepted which version)
        [HttpGet("report")]
        public ActionResult<List<TermsAcceptance>> Report()
        {
            var session = TokenService.ReadSession(User);
            if (session.Role != Role.Admin) return Forbid();

            using var ctx = _tenants.Create(session.CompanyCode, session.ServerName, session.DatabaseName);
            var employees = new EmployeeRepository(ctx).GetAll();
            var ids = employees.Select(e => e.IdentityUserId).ToList();

            var names = _master.Users
                .AsNoTracking()
                .Where(u => ids.Contains(u.Id))
                .Select(u => new { u.Id, u.UserName })
                .ToList()
                .ToDictionary(u => u.Id, u => u.UserName ?? "");

            // The newest version each person accepted
            var accepted = _master.TermsAcceptances
                .AsNoTracking()
                .Include(a => a.TermsVersion)
                .Where(a => ids.Contains(a.IdentityUserId))
                .ToList()
                .GroupBy(a => a.IdentityUserId)
                .ToDictionary(g => g.Key, g => g.OrderByDescending(a => a.TermsVersion!.Version).First());

            return employees.Select(e =>
            {
                accepted.TryGetValue(e.IdentityUserId, out var a);
                return new TermsAcceptance
                {
                    EmployeeId = e.EmployeeId,
                    FullName = e.FullName,
                    Username = names.TryGetValue(e.IdentityUserId, out var name) ? name : "",
                    Role = e.Role.ToString(),
                    AcceptedVersion = a?.TermsVersion?.Version,
                    AcceptedAt = a != null ? a.AcceptedAt : default(DateTime)
                };
            }).ToList();
        }
    }
}