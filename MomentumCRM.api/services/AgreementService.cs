using MomentumCRM.domain.dtos;
using MomentumCRM.domain.entities;
using MomentumCRM.domain.enums;
using MomentumCRM.domain.rules;
using MomentumCRM.infrastructure.data;
using MomentumCRM.infrastructure.repositories;

namespace MomentumCRM.api.services
{
    // Rules for retainer tiers, retainers and contracts in the logged-in user's tenant.
    // Admin sees every branch. Managers only work with customers of their own branch.
    public class AgreementService
    {
        private readonly UserSession _session;
        private readonly AgreementRepository _repo;

        public AgreementService(TenantCrmDbContext ctx, UserSession session)
        {
            _session = session;
            _repo = new AgreementRepository(ctx);
        }

        private int? EffectiveBranch(int? requestedBranchId)
        {
            return _session.Role == Role.Admin ? requestedBranchId : _session.BranchId;
        }

        private bool InScope(Customer? c)
        {
            return c != null && (_session.Role == Role.Admin || c.BranchId == _session.BranchId);
        }

        // The customer must be in the user's branch and not a Prospect
        private void CheckCustomer(int customerId, List<string> errors)
        {
            var customer = _repo.FindCustomer(customerId);
            if (!InScope(customer))
                errors.Add("Select a valid customer.");
            else if (customer!.Status == CustomerStatus.Prospect)
                errors.Add("A Prospect can't have a retainer or contract. Make the customer Active first.");
        }

        // =============== tiers ===============
        public List<TierDto> Tiers(bool activeOnly, bool archived = false)
        {
            return _repo.GetTiers(activeOnly, archived).Select(ToDto).ToList();
        }

        public int? AddTier(TierDto dto, List<string> errors)
        {
            CheckTier(dto, 0, errors);
            if (errors.Count > 0) return null;

            return _repo.AddTier(new RetainerTier
            {
                Name = dto.Name.Trim(),
                MonthlyFee = dto.MonthlyFee,
                VideosPerMonth = dto.VideosPerMonth,
                IsActive = dto.IsActive
            });
        }

        // false = not found. Validation problems go to errors.
        public bool UpdateTier(int tierId, TierDto dto, List<string> errors)
        {
            var tier = _repo.FindTier(tierId);
            if (tier == null) return false;

            CheckTier(dto, tierId, errors);
            if (errors.Count > 0) return true;

            tier.Name = dto.Name.Trim();
            tier.MonthlyFee = dto.MonthlyFee;
            tier.VideosPerMonth = dto.VideosPerMonth;
            tier.IsActive = dto.IsActive;
            _repo.Save();
            return true;
        }

        // Tiers are never removed: archiving hides them, restoring brings them back. false = not found.
        public bool SetTierArchived(int tierId, bool archived)
        {
            var tier = _repo.FindTier(tierId);
            if (tier == null) return false;

            tier.IsArchived = archived;
            _repo.Save();
            return true;
        }

        private void CheckTier(TierDto dto, int tierId, List<string> errors)
        {
            errors.AddRange(AgreementRules.ValidateTier(dto));
            if (errors.Count == 0 && _repo.TierNameExists(dto.Name.Trim(), tierId))
                errors.Add("A tier with this name already exists.");
        }

        // =============== retainers ===============
        public List<RetainerDto> Retainers(int? branchId, bool archived = false)
        {
            return _repo.GetRetainers(EffectiveBranch(branchId), archived).Select(ToDto).ToList();
        }

        public int? AddRetainer(RetainerDto dto, List<string> errors)
        {
            CheckRetainer(dto, 0, null, null, errors);
            if (errors.Count > 0) return null;

            return _repo.AddRetainer(new Retainer
            {
                CustomerId = dto.CustomerId,
                RetainerTierId = dto.RetainerTierId,
                PromotionId = dto.PromotionId,
                StartDate = dto.StartDate.Date,
                EndDate = dto.EndDate?.Date,
                Status = dto.Status
            });
        }

        public bool UpdateRetainer(int retainerId, RetainerDto dto, List<string> errors)
        {
            var r = _repo.FindRetainer(retainerId);
            if (r == null || !InScope(r.Customer)) return false;

            CheckRetainer(dto, retainerId, r.RetainerTierId, r.PromotionId, errors);
            if (errors.Count > 0) return true;

            r.CustomerId = dto.CustomerId;
            r.RetainerTierId = dto.RetainerTierId;
            r.PromotionId = dto.PromotionId;
            r.StartDate = dto.StartDate.Date;
            r.EndDate = dto.EndDate?.Date;
            r.Status = dto.Status;
            r.UpdatedAt = DateTime.UtcNow;
            r.IsSynced = false;
            _repo.Save();
            return true;
        }

        // Retainers are never removed: archiving hides them (and their pending payments), restoring brings them back.
        // false = not found. Problems go to errors.
        public bool SetRetainerArchived(int retainerId, bool archived, List<string> errors)
        {
            var r = _repo.FindRetainer(retainerId);
            if (r == null || !InScope(r.Customer)) return false;

            if (!archived && r.Status == RetainerStatus.Active && _repo.HasActiveRetainer(r.CustomerId, retainerId))
            {
                errors.Add("This customer already has an active retainer. Pause or cancel it first.");
                return true;
            }

            r.IsArchived = archived;
            r.UpdatedAt = DateTime.UtcNow;
            r.IsSynced = false;
            _repo.Save();
            return true;
        }

        // An Active retainer must sit inside the customer's active contract: its end date can't be later than the contract expiry
        private void CheckContractCover(RetainerDto dto, List<string> errors)
        {
            if (dto.Status != RetainerStatus.Active) return;

            var contract = _repo.GetContracts(null)
                .Where(c => c.CustomerId == dto.CustomerId && c.Status == ContractStatus.Active)
                .OrderByDescending(c => c.ExpiryDate)
                .FirstOrDefault();
            if (contract == null)
            {
                errors.Add("This customer has no active contract. An Admin must add one before a retainer can be created.");
                return;
            }

            DateTime limit = contract.ExpiryDate.Date;
            if (dto.EndDate == null)
                errors.Add("Set an end date. It can't be later than the contract expiry (" + limit.ToString("MMM d, yyyy") + ").");
            else if (dto.EndDate.Value.Date > limit)
                errors.Add("The end date can't be later than the contract expiry (" + limit.ToString("MMM d, yyyy") + ").");
        }

        // currentTierId and currentPromotionId: what the retainer already has when editing
        // (they may have been switched off since, which is fine as long as they are not changed)
        private void CheckRetainer(RetainerDto dto, int retainerId, int? currentTierId, int? currentPromotionId, List<string> errors)
        {
            errors.AddRange(AgreementRules.ValidateRetainer(dto));
            if (errors.Count > 0) return;

            CheckCustomer(dto.CustomerId, errors);
            if (errors.Count == 0) CheckContractCover(dto, errors);

            var tier = _repo.FindTier(dto.RetainerTierId);
            if (tier == null || ((!tier.IsActive || tier.IsArchived) && tier.RetainerTierId != currentTierId))
                errors.Add("Select an active tier.");

            if (dto.PromotionId != null)
                CheckPromotion(dto, tier, currentPromotionId, errors);

            if (dto.Status == RetainerStatus.Active && _repo.HasActiveRetainer(dto.CustomerId, retainerId))
                errors.Add("This customer already has an active retainer. Pause or cancel it first.");
        }

        // The promotion must be for this tier (or all tiers). A newly chosen one must also be switched on
        // and cover the retainer's start date.
        private void CheckPromotion(RetainerDto dto, RetainerTier? tier, int? currentPromotionId, List<string> errors)
        {
            var promotion = _repo.FindPromotion(dto.PromotionId!.Value);
            if (promotion == null)
            {
                errors.Add("Select a valid promotion.");
                return;
            }

            if (promotion.RetainerTierId != null && promotion.RetainerTierId != dto.RetainerTierId)
                errors.Add("This promotion is only for the " + (promotion.Tier?.Name ?? "another") + " tier.");

            if (promotion.PromotionId == currentPromotionId) return;

            if (!promotion.IsActive)
                errors.Add("The promotion is switched off.");
            else if (dto.StartDate.Date < promotion.StartDate.Date || dto.StartDate.Date > promotion.EndDate.Date)
                errors.Add("The retainer start date is outside the promotion dates.");
        }

        // =============== contracts ===============
        public List<ContractDto> Contracts(int? branchId, bool archived = false)
        {
            return _repo.GetContracts(EffectiveBranch(branchId), archived).Select(ToDto).ToList();
        }

        public int? AddContract(ContractDto dto, List<string> errors)
        {
            errors.AddRange(AgreementRules.ValidateContract(dto));
            if (errors.Count == 0) CheckCustomer(dto.CustomerId, errors);
            if (errors.Count > 0) return null;

            // Adding an Active contract is a renewal: the previous Active version becomes Expired
            if (dto.Status == ContractStatus.Active)
                _repo.ExpireOtherActiveContracts(dto.CustomerId, 0);

            return _repo.AddContract(new Contract
            {
                CustomerId = dto.CustomerId,
                Version = _repo.NextVersion(dto.CustomerId),
                SignedDate = dto.SignedDate.Date,
                ExpiryDate = dto.ExpiryDate.Date,
                Status = dto.Status
            });
        }

        public bool UpdateContract(int contractId, ContractDto dto, List<string> errors)
        {
            var c = _repo.FindContract(contractId);
            if (c == null || !InScope(c.Customer)) return false;

            errors.AddRange(AgreementRules.ValidateContract(dto));
            if (errors.Count == 0) CheckCustomer(dto.CustomerId, errors);
            if (errors.Count > 0) return true;

            if (c.CustomerId != dto.CustomerId)
                c.Version = _repo.NextVersion(dto.CustomerId);   // moved to another customer: next free version there

            c.CustomerId = dto.CustomerId;
            c.SignedDate = dto.SignedDate.Date;
            c.ExpiryDate = dto.ExpiryDate.Date;
            c.Status = dto.Status;
            c.UpdatedAt = DateTime.UtcNow;
            c.IsSynced = false;

            if (dto.Status == ContractStatus.Active)
                _repo.ExpireOtherActiveContracts(dto.CustomerId, contractId);

            _repo.Save();
            return true;
        }

        // Contracts are never removed: archiving hides them, restoring brings them back.
        // false = not found. Problems go to errors.
        public bool SetContractArchived(int contractId, bool archived, List<string> errors)
        {
            var c = _repo.FindContract(contractId);
            if (c == null || !InScope(c.Customer)) return false;

            if (!archived && c.Status == ContractStatus.Active && _repo.HasActiveContract(c.CustomerId, contractId))
            {
                errors.Add("This customer already has an active contract. Expire or archive it first.");
                return true;
            }

            c.IsArchived = archived;
            c.UpdatedAt = DateTime.UtcNow;
            c.IsSynced = false;
            _repo.Save();
            return true;
        }

        // =============== mapping ===============
        private static TierDto ToDto(RetainerTier t)
        {
            return new TierDto
            {
                RetainerTierId = t.RetainerTierId,
                Name = t.Name,
                MonthlyFee = t.MonthlyFee,
                VideosPerMonth = t.VideosPerMonth,
                IsActive = t.IsActive,
                IsArchived = t.IsArchived
            };
        }

        private static RetainerDto ToDto(Retainer r)
        {
            return new RetainerDto
            {
                RetainerId = r.RetainerId,
                CustomerId = r.CustomerId,
                CustomerName = r.Customer?.Name ?? "",
                RetainerTierId = r.RetainerTierId,
                TierName = r.Tier?.Name ?? "",
                MonthlyFee = r.Tier?.MonthlyFee ?? 0,
                PromotionId = r.PromotionId,
                PromotionName = r.Promotion?.Name,
                PercentOff = r.Promotion?.PercentOff,
                StartDate = r.StartDate,
                EndDate = r.EndDate,
                Status = r.Status,
                IsArchived = r.IsArchived
            };
        }

        private static ContractDto ToDto(Contract c)
        {
            return new ContractDto
            {
                ContractId = c.ContractId,
                CustomerId = c.CustomerId,
                CustomerName = c.Customer?.Name ?? "",
                Version = c.Version,
                SignedDate = c.SignedDate,
                ExpiryDate = c.ExpiryDate,
                Status = c.Status,
                IsArchived = c.IsArchived
            };
        }
    }
}