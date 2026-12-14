using Microsoft.IdentityModel.Tokens;
using MomentumCRM.domain.session;
using MomentumCRM.domain.enums;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace MomentumCRM.api.services
{
    // Writes the login token and reads the user back out of it on later requests.
    // The token carries the tenant's server and database name, so every request knows which database to use.
    public class TokenService
    {
        private readonly IConfiguration _config;

        public TokenService(IConfiguration config)
        {
            _config = config;
        }

        public string Create(UserSession s)
        {
            var claims = new List<Claim>
            {
                new Claim("eid", s.EmployeeId.ToString()),
                new Claim("identity", s.IdentityUserId),
                new Claim("fullname", s.FullName),
                new Claim("username", s.Username),
                new Claim("userrole", s.Role.ToString()),
                new Claim("company", s.CompanyId.ToString()),
                new Claim("companycode", s.CompanyCode),
                new Claim("companyname", s.CompanyName),
                new Claim("country", s.CountryCode ?? "PH"),
                new Claim("server", s.ServerName),
                new Claim("db", s.DatabaseName),
                new Claim("branching", s.BranchingEnabled.ToString())
            };
            if (s.BranchId != null) claims.Add(new Claim("branch", s.BranchId.Value.ToString()));
            if (s.StaffType != null) claims.Add(new Claim("stafftype", s.StaffType.Value.ToString()));

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_config["Jwt:Key"]!));
            var token = new JwtSecurityToken(
                issuer: _config["Jwt:Issuer"],
                audience: _config["Jwt:Audience"],
                claims: claims,
                expires: DateTime.UtcNow.AddMinutes(int.Parse(_config["Jwt:ExpiresMinutes"] ?? "480")),
                signingCredentials: new SigningCredentials(key, SecurityAlgorithms.HmacSha256));

            return new JwtSecurityTokenHandler().WriteToken(token);
        }

        // Controllers call this: TokenService.ReadSession(User)
        public static UserSession ReadSession(ClaimsPrincipal p)
        {
            string? Get(string type) => p.FindFirst(type)?.Value;

            return new UserSession
            {
                EmployeeId = int.Parse(Get("eid")!),
                IdentityUserId = Get("identity") ?? "",
                FullName = Get("fullname") ?? "",
                Username = Get("username") ?? "",
                Role = Enum.Parse<Role>(Get("userrole")!),
                StaffType = Get("stafftype") is string st ? Enum.Parse<StaffType>(st) : null,
                BranchId = int.TryParse(Get("branch"), out var branch) ? branch : null,
                CompanyId = int.Parse(Get("company")!),
                CompanyCode = Get("companycode") ?? "",
                CompanyName = Get("companyname") ?? "",
                CountryCode = string.IsNullOrEmpty(Get("country")) ? "PH" : Get("country")!,
                ServerName = Get("server") ?? "",
                DatabaseName = Get("db") ?? "",
                BranchingEnabled = Get("branching") == "True"
            };
        }
    }
}