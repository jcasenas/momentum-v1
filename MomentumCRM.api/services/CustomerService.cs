using MomentumCRM.domain.dtos;
using MomentumCRM.domain.entities;
using MomentumCRM.domain.enums;
using MomentumCRM.domain.rules;
using MomentumCRM.infrastructure.data;
using MomentumCRM.infrastructure.repositories;

namespace MomentumCRM.api.services
{
    public enum DeleteResult
    {
        Deleted,
        NotFound,
        InUse      // the customer still has inquiries, complaints or feedback
    }

    // Customer rules for the logged-in user's tenant.
    // Admin sees every branch. Managers only see and change customers of their own branch.
    public class CustomerService
    {
        private readonly UserSession _session;
        private readonly CustomerRepository _customers;

        public CustomerService(TenantCrmDbContext ctx, UserSession session)
        {
            _session = session;
            _customers = new CustomerRepository(ctx);
        }

        private int? EffectiveBranch(int? requestedBranchId)
        {
            return _session.Role == Role.Admin ? requestedBranchId : _session.BranchId;
        }

        private bool InScope(Customer c)
        {
            return _session.Role == Role.Admin || c.BranchId == _session.BranchId;
        }

        public List<CustomerDto> List(int? branchId, bool archived = false)
        {
            var tiers = _customers.GetActiveTierNames();
            var expiries = _customers.GetContractExpiries();

            var list = _customers.GetAll(EffectiveBranch(branchId), archived).Select(ToDto).ToList();

            // Managers don't see customers that have no manager assigned yet
            if (_session.Role == Role.Manager)
                list = list.Where(c => c.ManagerId != null).ToList();

            foreach (var dto in list)
            {
                dto.TierName = tiers.TryGetValue(dto.CustomerId, out var tier) ? tier : null;
                dto.ContractExpiry = expiries.TryGetValue(dto.CustomerId, out var expiry) ? expiry : null;
            }
            return list;
        }

        // For the customer dropdowns on other screens (retainers and contracts leave Prospects out)
        public List<CustomerOptionDto> Options(bool includeProspects)
        {
            return _customers.GetOptions(includeProspects, EffectiveBranch(null));
        }

        public List<ManagerDto> Managers()
        {
            return _customers.GetManagers(EffectiveBranch(null))
                .Select(m => new ManagerDto { Id = m.EmployeeId, Name = m.FullName, BranchId = m.BranchId })
                .ToList();
        }

        // Returns the new id, or null with the problems in errors
        public int? Add(CustomerDto dto, List<string> errors)
        {
            Check(dto, errors);
            if (errors.Count > 0) return null;

            var c = new Customer
            {
                Name = dto.Name.Trim(),
                Email = string.IsNullOrWhiteSpace(dto.Email) ? null : dto.Email.Trim(),
                MobileNumber = Phone(dto.MobileNumber),
                InternalNotes = Clean(dto.InternalNotes),
                ContentType = dto.ContentType,
                Status = dto.Status,
                BranchId = dto.BranchId,
                ManagerId = dto.ManagerId,
                DateAdded = DateTime.UtcNow.Date
            };
            return _customers.Add(c);
        }

        // Returns false when the customer does not exist (or is in another branch). Validation problems go to errors.
        public bool Update(int customerId, CustomerDto dto, List<string> errors)
        {
            var c = _customers.Find(customerId);
            if (c == null || !InScope(c)) return false;

            Check(dto, errors);
            if (errors.Count > 0) return true;

            c.Name = dto.Name.Trim();
            c.Email = string.IsNullOrWhiteSpace(dto.Email) ? null : dto.Email.Trim();
            c.MobileNumber = Phone(dto.MobileNumber);
            c.InternalNotes = Clean(dto.InternalNotes);
            c.ContentType = dto.ContentType;
            c.Status = dto.Status;
            c.BranchId = dto.BranchId;
            c.ManagerId = dto.ManagerId;
            c.UpdatedAt = DateTime.UtcNow;
            c.IsSynced = false;
            _customers.Save();
            return true;
        }

        // Customers are never removed: archiving hides them, restoring brings them back. false = not found.
        public bool SetArchived(int customerId, bool archived)
        {
            var c = _customers.Find(customerId);
            if (c == null || !InScope(c)) return false;

            c.IsArchived = archived;
            c.UpdatedAt = DateTime.UtcNow;
            c.IsSynced = false;
            _customers.Save();
            return true;
        }

        private void Check(CustomerDto dto, List<string> errors)
        {
            // A Manager can only create customers in their own branch
            if (_session.Role != Role.Admin && _session.BranchId != null)
                dto.BranchId = _session.BranchId;

            errors.AddRange(CustomerRules.Validate(dto, _session.BranchingEnabled, _session.CountryCode));
            if (errors.Count > 0 || dto.ManagerId == null) return;

            var manager = _customers.FindEmployee(dto.ManagerId.Value);
            if (manager == null || manager.Role != Role.Manager)
                errors.Add("Select a valid manager.");
            else if (_session.BranchingEnabled && manager.BranchId != dto.BranchId)
                errors.Add("The manager belongs to a different branch.");
        }

        // Saved the way the agency's country writes it ("+63 932 342 1028"). CustomerRules has already checked it.
        private string? Phone(string? raw)
        {
            return PhoneFormats.TryNormalize(_session.CountryCode, raw ?? "", out var formatted, out _) && formatted.Length > 0
                ? formatted
                : null;
        }

        private static string? Clean(string? s)
        {
            return string.IsNullOrWhiteSpace(s) ? null : s.Trim();
        }

        private static CustomerDto ToDto(Customer c)
        {
            return new CustomerDto
            {
                CustomerId = c.CustomerId,
                Name = c.Name,
                Email = c.Email,
                MobileNumber = c.MobileNumber,
                InternalNotes = c.InternalNotes,
                ContentType = c.ContentType,
                Status = c.Status,
                BranchId = c.BranchId,
                BranchName = c.Branch?.Name,
                ManagerId = c.ManagerId,
                ManagerName = c.Manager?.FullName,
                DateAdded = c.DateAdded,
                IsArchived = c.IsArchived
            };
        }
    }
}