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
    // Admin and Manager only. A Manager only sees retainers of their own branch.
    [ApiController]
    [Authorize]
    [Route("api/retainers")]
    public class RetainersController : ControllerBase
    {
        private readonly TenantDbContextFactory _tenants;

        public RetainersController(TenantDbContextFactory tenants)
        {
            _tenants = tenants;
        }

        // GET api/retainers?branchId=2
        [HttpGet]
        public ActionResult<List<Retainer>> List(int? branchId, bool archived = false)
        {
            var session = TokenService.ReadSession(User);
            if (session.Role == Role.Staff) return Forbid();

            using var ctx = _tenants.Create(session.CompanyCode, session.ServerName, session.DatabaseName);
            var repo = new AgreementRepository(ctx);
            var scope = new AgreementScope(session, repo);
            return repo.GetRetainers(scope.Branch(branchId), archived).Select(ForScreen).ToList();
        }

        // POST api/retainers   (returns the new id)
        [HttpPost]
        public ActionResult<int> Add(Retainer x)
        {
            var session = TokenService.ReadSession(User);
            if (session.Role == Role.Staff) return Forbid();

            using var ctx = _tenants.Create(session.CompanyCode, session.ServerName, session.DatabaseName);
            var repo = new AgreementRepository(ctx);
            var scope = new AgreementScope(session, repo);

            var errors = Problems(repo, scope, x, 0, null, null);
            if (errors.Count > 0) return BadRequest(new ErrorResponse { Errors = errors });

            return repo.AddRetainer(new Retainer
            {
                CustomerId = x.CustomerId,
                RetainerTierId = x.RetainerTierId,
                PromotionId = x.PromotionId,
                StartDate = x.StartDate.Date,
                EndDate = x.EndDate?.Date,
                Status = x.Status
            });
        }

        // PUT api/retainers/5
        [HttpPut("{id}")]
        public IActionResult Update(int id, Retainer x)
        {
            var session = TokenService.ReadSession(User);
            if (session.Role == Role.Staff) return Forbid();

            using var ctx = _tenants.Create(session.CompanyCode, session.ServerName, session.DatabaseName);
            var repo = new AgreementRepository(ctx);
            var scope = new AgreementScope(session, repo);

            var r = repo.FindRetainer(id);
            if (r == null || !scope.InScope(r.Customer)) return NotFound();

            var errors = Problems(repo, scope, x, id, r.RetainerTierId, r.PromotionId);
            if (errors.Count > 0) return BadRequest(new ErrorResponse { Errors = errors });

            r.CustomerId = x.CustomerId;
            r.RetainerTierId = x.RetainerTierId;
            r.PromotionId = x.PromotionId;
            r.StartDate = x.StartDate.Date;
            r.EndDate = x.EndDate?.Date;
            r.Status = x.Status;
            r.UpdatedAt = DateTime.UtcNow;
            r.IsSynced = false;
            repo.Save();
            return NoContent();
        }

        // PUT api/retainers/5/archive?archived=true   (archived=false restores it)
        // Retainers are never removed: archiving hides them (and their pending payments), restoring brings them back.
        [HttpPut("{id}/archive")]
        public IActionResult Archive(int id, bool archived = true)
        {
            var session = TokenService.ReadSession(User);
            if (session.Role == Role.Staff) return Forbid();

            using var ctx = _tenants.Create(session.CompanyCode, session.ServerName, session.DatabaseName);
            var repo = new AgreementRepository(ctx);
            var scope = new AgreementScope(session, repo);

            var r = repo.FindRetainer(id);
            if (r == null || !scope.InScope(r.Customer)) return NotFound();

            if (!archived && r.Status == RetainerStatus.Active && repo.HasActiveRetainer(r.CustomerId, id))
                return BadRequest(new ErrorResponse { Errors = new List<string> { "This customer already has an active retainer. Pause or cancel it first." } });

            r.IsArchived = archived;
            r.UpdatedAt = DateTime.UtcNow;
            r.IsSynced = false;
            repo.Save();
            return NoContent();
        }

        // currentTierId and currentPromotionId: what the retainer already has when editing
        // (they may have been switched off since, which is fine as long as they are not changed)
        private static List<string> Problems(AgreementRepository repo, AgreementScope scope, Retainer x,
                                             int retainerId, int? currentTierId, int? currentPromotionId)
        {
            var errors = AgreementRules.ValidateRetainer(x);
            if (errors.Count > 0) return errors;

            scope.CheckCustomer(x.CustomerId, errors);
            if (errors.Count == 0) CheckContractCover(repo, x, errors);

            var tier = repo.FindTier(x.RetainerTierId);
            if (tier == null || ((!tier.IsActive || tier.IsArchived) && tier.RetainerTierId != currentTierId))
                errors.Add("Select an active tier.");

            if (x.PromotionId != null)
                CheckPromotion(repo, x, currentPromotionId, errors);

            if (x.Status == RetainerStatus.Active && repo.HasActiveRetainer(x.CustomerId, retainerId))
                errors.Add("This customer already has an active retainer. Pause or cancel it first.");

            return errors;
        }

        // An Active retainer must sit inside the customer's active contract: its end date can't be later than the contract expiry
        private static void CheckContractCover(AgreementRepository repo, Retainer x, List<string> errors)
        {
            if (x.Status != RetainerStatus.Active) return;

            var contract = repo.GetContracts(null)
                .Where(c => c.CustomerId == x.CustomerId && c.Status == ContractStatus.Active)
                .OrderByDescending(c => c.ExpiryDate)
                .FirstOrDefault();
            if (contract == null)
            {
                errors.Add("This customer has no active contract. An Admin must add one before a retainer can be created.");
                return;
            }

            DateTime limit = contract.ExpiryDate.Date;
            if (x.EndDate == null)
                errors.Add("Set an end date. It can't be later than the contract expiry (" + limit.ToString("MMM d, yyyy") + ").");
            else if (x.EndDate.Value.Date > limit)
                errors.Add("The end date can't be later than the contract expiry (" + limit.ToString("MMM d, yyyy") + ").");
        }

        // The promotion must be for this tier (or all tiers). A newly chosen one must also be switched on
        // and cover the retainer's start date.
        private static void CheckPromotion(AgreementRepository repo, Retainer x, int? currentPromotionId, List<string> errors)
        {
            var promotion = repo.FindPromotion(x.PromotionId!.Value);
            if (promotion == null)
            {
                errors.Add("Select a valid promotion.");
                return;
            }

            if (promotion.RetainerTierId != null && promotion.RetainerTierId != x.RetainerTierId)
                errors.Add("This promotion is only for the " + (promotion.Tier?.Name ?? "another") + " tier.");

            if (promotion.PromotionId == currentPromotionId) return;

            if (!promotion.IsActive)
                errors.Add("The promotion is switched off.");
            else if (x.StartDate.Date < promotion.StartDate.Date || x.StartDate.Date > promotion.EndDate.Date)
                errors.Add("The retainer start date is outside the promotion dates.");
        }

        // Names and fee for the screen; navigation properties are cleared so nothing else leaves the server
        private static Retainer ForScreen(Retainer r)
        {
            r.CustomerName = r.Customer?.Name ?? "";
            r.TierName = r.Tier?.Name ?? "";
            r.MonthlyFee = r.Tier?.MonthlyFee ?? 0;
            r.PromotionName = r.Promotion?.Name;
            r.PercentOff = r.Promotion?.PercentOff;
            r.Customer = null;
            r.Tier = null;
            r.Promotion = null;
            return r;
        }
    }
}