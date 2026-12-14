using MomentumCRM.domain.session;
using MomentumCRM.domain.entities;
using MomentumCRM.domain.enums;
using MomentumCRM.infrastructure.repositories;

namespace MomentumCRM.api.services
{
    // Branch and customer checks shared by the Tiers, Retainers and Contracts controllers.
    // Admin sees every branch. Managers only work with customers of their own branch.
    public class AgreementScope
    {
        private readonly UserSession _session;
        private readonly AgreementRepository _repo;

        public AgreementScope(UserSession session, AgreementRepository repo)
        {
            _session = session;
            _repo = repo;
        }

        public int? Branch(int? requestedBranchId)
        {
            return _session.Role == Role.Admin ? requestedBranchId : _session.BranchId;
        }

        public bool InScope(Customer? c)
        {
            return c != null && (_session.Role == Role.Admin || c.BranchId == _session.BranchId);
        }

        // The customer must be in the user's branch and not a Prospect
        public void CheckCustomer(int customerId, List<string> errors)
        {
            var customer = _repo.FindCustomer(customerId);
            if (!InScope(customer))
                errors.Add("Select a valid customer.");
            else if (customer!.Status == CustomerStatus.Prospect)
                errors.Add("A Prospect can't have a retainer or contract. Make the customer Active first.");
        }
    }
}