using System.Collections.Generic;
using MomentumCRM.domain.entities;

namespace MomentumCRM.domain.rules
{
    public static class BranchRules
    {
        public static List<string> Validate(Branch x)
        {
            var errors = new List<string>();

            if (string.IsNullOrWhiteSpace(x.Name))
                errors.Add("Branch name is required.");
            else if (x.Name.Trim().Length > 100)
                errors.Add("Branch name must be 100 characters or less.");

            if (x.Location != null && x.Location.Trim().Length > 200)
                errors.Add("Location must be 200 characters or less.");

            return errors;
        }
    }
}