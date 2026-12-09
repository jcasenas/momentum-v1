using System;
using System.Collections.Generic;
using System.Text;

namespace MomentumCRM.domain.entities
{
    // Master database: which company (tenant) an Identity user belongs to.
    // This is how a username-only login finds the right tenant database.
    public class UserCompany
    {
        public int UserCompanyId { get; set; }

        public string IdentityUserId { get; set; } = string.Empty;   // AspNetUsers.Id

        public int CompanyId { get; set; }

        public Company? Company { get; set; }
    }
}