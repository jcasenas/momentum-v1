using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MomentumCRM.api.services;
using MomentumCRM.domain.dtos;
using MomentumCRM.domain.entities;
using MomentumCRM.domain.enums;
using MomentumCRM.domain.rules;
using MomentumCRM.infrastructure.data;
using MomentumCRM.infrastructure.repositories;

namespace MomentumCRM.api.Controllers
{
    // Admin and Manager can read promotions (for the retainer dropdown). Only Admin can change them.
    // Promotions are never deleted: they are archived, and not while an Active retainer uses them.
    [ApiController]
    [Authorize]
    [Route("api/promotions")]
    public class PromotionsController : ControllerBase
    {
        private readonly TenantDbContextFactory _tenants;

        public PromotionsController(TenantDbContextFactory tenants)
        {
            _tenants = tenants;
        }

        // GET api/promotions?activeOnly=true&includeArchived=false
        [HttpGet]
        public ActionResult<List<Promotion>> List(bool activeOnly, bool includeArchived = false)
        {
            var session = TokenService.ReadSession(User);
            if (session.Role == Role.Staff) return Forbid();

            using var ctx = _tenants.Create(session.CompanyCode, session.ServerName, session.DatabaseName);
            return new PromotionRepository(ctx).GetAll(activeOnly)
                .Where(p => includeArchived || !p.IsArchived)
                .Select(ForScreen)
                .ToList();
        }

        // POST api/promotions   (returns the new id)
        [HttpPost]
        public ActionResult<int> Add(Promotion x)
        {
            var session = TokenService.ReadSession(User);
            if (session.Role != Role.Admin) return Forbid();

            using var ctx = _tenants.Create(session.CompanyCode, session.ServerName, session.DatabaseName);
            var repo = new PromotionRepository(ctx);

            var errors = Problems(repo, x);
            if (errors.Count > 0) return BadRequest(new ErrorResponse { Errors = errors });

            return repo.Add(new Promotion
            {
                Name = x.Name.Trim(),
                PercentOff = x.PercentOff,
                StartDate = x.StartDate.Date,
                EndDate = x.EndDate.Date,
                RetainerTierId = x.RetainerTierId,
                IsActive = x.IsActive,
                IsArchived = false
            });
        }

        // PUT api/promotions/4
        [HttpPut("{id}")]
        public IActionResult Update(int id, Promotion x)
        {
            var session = TokenService.ReadSession(User);
            if (session.Role != Role.Admin) return Forbid();

            using var ctx = _tenants.Create(session.CompanyCode, session.ServerName, session.DatabaseName);
            var repo = new PromotionRepository(ctx);

            var p = repo.Find(id);
            if (p == null) return NotFound();
            if (p.IsArchived) return Conflict(new ErrorResponse { Errors = new List<string> { "This promotion is archived. Restore it before editing." } });

            var errors = Problems(repo, x);
            if (errors.Count > 0) return BadRequest(new ErrorResponse { Errors = errors });

            p.Name = x.Name.Trim();
            p.PercentOff = x.PercentOff;
            p.StartDate = x.StartDate.Date;
            p.EndDate = x.EndDate.Date;
            p.RetainerTierId = x.RetainerTierId;
            p.IsActive = x.IsActive;
            repo.Save();
            return NoContent();
        }

        // PUT api/promotions/4/active?isActive=false   (the on/off switch in the table)
        [HttpPut("{id}/active")]
        public IActionResult SetActive(int id, bool isActive)
        {
            var session = TokenService.ReadSession(User);
            if (session.Role != Role.Admin) return Forbid();

            using var ctx = _tenants.Create(session.CompanyCode, session.ServerName, session.DatabaseName);
            var repo = new PromotionRepository(ctx);

            var p = repo.Find(id);
            if (p == null) return NotFound();
            if (p.IsArchived) return Conflict(new ErrorResponse { Errors = new List<string> { "This promotion is archived. Restore it first." } });

            p.IsActive = isActive;
            repo.Save();
            return NoContent();
        }

        // PUT api/promotions/4/archive?archived=true   (archived=false restores it)
        // Archiving also switches the promotion off, so anything that only looks at IsActive stops offering it.
        // Restoring leaves it switched off; the Admin switches it on again.
        [HttpPut("{id}/archive")]
        public IActionResult Archive(int id, bool archived)
        {
            var session = TokenService.ReadSession(User);
            if (session.Role != Role.Admin) return Forbid();

            using var ctx = _tenants.Create(session.CompanyCode, session.ServerName, session.DatabaseName);
            var repo = new PromotionRepository(ctx);

            var p = repo.Find(id);
            if (p == null) return NotFound();

            if (archived)
            {
                // A promotion that an Active retainer still uses can't be archived
                var users = ctx.Retainers
                    .Where(r => r.PromotionId == id && r.Status == RetainerStatus.Active && !r.IsArchived)
                    .Select(r => r.Customer != null ? r.Customer.Name : "")
                    .ToList();

                if (users.Count > 0)
                {
                    string names = string.Join(", ", users.Where(n => n != "").Take(5));
                    string message = users.Count + (users.Count == 1 ? " active retainer uses" : " active retainers use") + " this promotion"
                                     + (names == "" ? "" : " (" + names + (users.Count > 5 ? ", ..." : "") + ")")
                                     + ". Move them to another promotion or end their retainers first.";
                    return Conflict(new ErrorResponse { Errors = new List<string> { message } });
                }

                p.IsArchived = true;
                p.IsActive = false;
            }
            else
            {
                p.IsArchived = false;
            }

            repo.Save();
            return NoContent();
        }

        private static List<string> Problems(PromotionRepository repo, Promotion x)
        {
            var errors = PromotionRules.Validate(x);
            if (errors.Count == 0 && x.RetainerTierId != null && repo.FindTier(x.RetainerTierId.Value) == null)
                errors.Add("Select a valid tier, or choose all tiers.");
            return errors;
        }

        // Tier name for the screen; the navigation property is cleared
        private static Promotion ForScreen(Promotion p)
        {
            p.TierName = p.Tier?.Name;
            p.Tier = null;
            return p;
        }
    }
}