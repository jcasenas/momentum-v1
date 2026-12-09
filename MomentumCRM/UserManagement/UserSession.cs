namespace MomentumCRM.Models
{
    public class UserSession
    {
        public int EmployeeId { get; set; }
        public string FullName { get; set; }
        public string Username { get; set; }
        public string Role { get; set; }
        public string StaffType { get; set; }
        public int? BranchId { get; set; }
        public int CompanyId { get; set; }
        public string CompanyCode { get; set; }
        public string CompanyName { get; set; }
        public string CountryCode { get; set; }
        public bool IsSuperAdmin { get; set; }
        public bool BranchingEnabled { get; set; }
    }
}