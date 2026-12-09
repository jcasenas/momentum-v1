using Microsoft.AspNetCore.Identity;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using MomentumCRM.domain.dtos;
using MomentumCRM.domain.entities;
using MomentumCRM.domain.enums;
using MomentumCRM.domain.rules;
using MomentumCRM.infrastructure.data;
using System.Text.RegularExpressions;

namespace MomentumCRM.api.services
{
    // The Super Admin's view of every agency, and creating a new one
    public class AgencyService
    {
        private readonly MasterCrmDbContext _master;
        private readonly TenantDbContextFactory _tenants;
        private readonly UserManager<IdentityUser> _users;
        private readonly IConfiguration _config;
        private readonly StoredTenantConnections _stored;

        public AgencyService(MasterCrmDbContext master, TenantDbContextFactory tenants, UserManager<IdentityUser> users,
                             IConfiguration config, StoredTenantConnections stored)
        {
            _master = master;
            _tenants = tenants;
            _users = users;
            _config = config;
            _stored = stored;
        }

        public async Task<List<AgencyDto>> ListAsync()
        {
            var companies = await _master.Companies.AsNoTracking().OrderBy(c => c.CompanyName).ToListAsync();
            var databases = await _master.CompanyDatabases.AsNoTracking().Where(d => d.IsActive).ToListAsync();
            var subscriptions = await _master.CompanySubscriptions.AsNoTracking().Include(s => s.Plan).ToListAsync();

            var list = new List<AgencyDto>();
            foreach (var c in companies)
            {
                var db = databases.FirstOrDefault(d => d.CompanyId == c.CompanyId);
                var sub = subscriptions.Where(s => s.CompanyId == c.CompanyId).OrderByDescending(s => s.StartDate).FirstOrDefault();

                var dto = new AgencyDto
                {
                    CompanyId = c.CompanyId,
                    Code = c.CompanyCode,
                    Name = c.CompanyName,
                    Country = c.Country,
                    IsActive = c.IsActive,
                    CreatedAt = c.CreatedAt,
                    ServerName = db?.ServerName ?? "",
                    DatabaseName = db?.DatabaseName ?? "",
                    PlanName = sub?.Plan?.Name ?? "",
                    MaxUsers = sub?.Plan?.MaxUsers ?? 0,
                    MaxBranches = sub?.Plan?.MaxBranches ?? 0,
                    SubscriptionStatus = sub?.Status.ToString() ?? "",
                    SubscriptionEnd = sub?.EndDate
                };

                // Usage comes from the agency's own database. One that can't be reached just shows no numbers.
                if (db != null)
                {
                    try
                    {
                        using var ctx = _tenants.Create(c.CompanyCode, db.ServerName, db.DatabaseName);
                        dto.UsersUsed = ctx.Employees.Count(e => e.IsActive);
                        dto.BranchesUsed = ctx.Branches.Count(b => b.IsActive);
                    }
                    catch (Exception) { }
                }

                list.Add(dto);
            }
            return list;
        }

        public async Task<List<PlanDto>> PlansAsync()
        {
            var plans = await _master.SubscriptionPlans.AsNoTracking().Where(p => p.IsActive && !p.IsArchived).OrderBy(p => p.MonthlyFee).ToListAsync();
            return plans.Select(p => new PlanDto
            {
                Id = p.SubscriptionPlanId,
                Name = p.Name,
                MonthlyFee = p.MonthlyFee,
                MaxUsers = p.MaxUsers,
                MaxBranches = p.MaxBranches,
                HasBusinessIntelligence = p.HasBusinessIntelligence
            }).ToList();
        }

        // Creates the agency, its database tables, a one-year subscription and its first Admin ("<code>.admin").
        // Returns the new company id, or null with the problems in errors.
        public async Task<int?> CreateAsync(AgencyCreateRequest req, List<string> errors)
        {
            string code = (req.Code ?? "").Trim().ToUpper();

            if (!Regex.IsMatch(code, "^[A-Z0-9]{1,20}$")) errors.Add("Code must be 1 to 20 letters or numbers.");
            if (string.IsNullOrWhiteSpace(req.Name) || req.Name.Trim().Length > 200) errors.Add("Agency name is required (200 characters or less).");
            if (!PhoneFormats.IsKnown(req.Country)) errors.Add("Select the agency's country.");

            // A pasted connection string gives the server and database name. Without one they must be typed.
            string? connection = string.IsNullOrWhiteSpace(req.ConnectionString) ? null : req.ConnectionString.Trim();
            string server = (req.ServerName ?? "").Trim();
            string database = (req.DatabaseName ?? "").Trim();
            if (connection != null) ReadConnection(connection, out server, out database, errors);
            else if (server.Length == 0 || database.Length == 0) errors.Add("Paste the connection string, or enter the server and database name.");
            if (string.IsNullOrWhiteSpace(req.AdminFullName) || req.AdminFullName.Trim().Length > 100) errors.Add("The first Admin's full name is required.");
            errors.AddRange(UserRules.ValidatePassword(req.AdminPassword));
            if (errors.Count > 0) return null;

            string adminUsername = code.ToLower() + ".admin";
            var plan = await _master.SubscriptionPlans.FirstOrDefaultAsync(p => p.SubscriptionPlanId == req.PlanId && p.IsActive && !p.IsArchived);
            if (plan == null) errors.Add("Select a plan.");
            if (await _master.Companies.AnyAsync(c => c.CompanyCode == code)) errors.Add("An agency with this code already exists.");
            if (await _users.FindByNameAsync(adminUsername) != null) errors.Add("The username " + adminUsername + " is already taken.");
            if (errors.Count > 0) return null;

            // Set up the agency's database first, so nothing is saved in Master if it can't be reached
            using var ctx = connection != null ? _tenants.CreateFromConnection(connection) : _tenants.Create(code, server, database);
            try
            {
                await ctx.Database.MigrateAsync();
            }
            catch (Exception ex)
            {
                errors.Add("Could not set up the agency database. Check the connection string, the server and that the database exists. " + ex.Message);
                return null;
            }

            var company = new Company { CompanyCode = code, CompanyName = req.Name.Trim(), Country = PhoneFormats.For(req.Country).Code };
            _master.Companies.Add(company);
            await _master.SaveChangesAsync();

            _master.CompanyDatabases.Add(new CompanyDatabase
            {
                CompanyId = company.CompanyId,
                ServerName = server,
                DatabaseName = database,
                ConnectionStringProtected = connection != null ? _stored.Protect(connection) : null
            });
            _master.CompanySubscriptions.Add(new CompanySubscription
            {
                CompanyId = company.CompanyId,
                SubscriptionPlanId = plan!.SubscriptionPlanId,
                StartDate = DateTime.Today,
                EndDate = DateTime.Today.AddYears(1),
                Status = SubscriptionStatus.Active
            });
            await _master.SaveChangesAsync();
            _stored.Forget(code);

            var identity = new IdentityUser { UserName = adminUsername };
            var created = await _users.CreateAsync(identity, req.AdminPassword);
            if (!created.Succeeded)
            {
                // Undo the Master rows so the code can be used again
                _master.CompanySubscriptions.RemoveRange(_master.CompanySubscriptions.Where(s => s.CompanyId == company.CompanyId));
                _master.CompanyDatabases.RemoveRange(_master.CompanyDatabases.Where(d => d.CompanyId == company.CompanyId));
                _master.Companies.Remove(company);
                await _master.SaveChangesAsync();

                errors.AddRange(created.Errors.Select(e => e.Description));
                return null;
            }

            _master.UserCompanies.Add(new UserCompany { IdentityUserId = identity.Id, CompanyId = company.CompanyId });
            await _master.SaveChangesAsync();

            ctx.Employees.Add(new Employee { IdentityUserId = identity.Id, FullName = req.AdminFullName.Trim(), Role = Role.Admin });
            await ctx.SaveChangesAsync();

            return company.CompanyId;
        }

        // Changes the agency's name and country. The code never changes (it is the username prefix and the database key).
        // false = not found. Validation problems go to errors.
        public async Task<bool> UpdateAsync(int companyId, AgencyUpdateRequest req, List<string> errors)
        {
            var company = await _master.Companies.FirstOrDefaultAsync(c => c.CompanyId == companyId);
            if (company == null) return false;

            if (string.IsNullOrWhiteSpace(req.Name) || req.Name.Trim().Length > 200) errors.Add("Agency name is required (200 characters or less).");
            if (!PhoneFormats.IsKnown(req.Country)) errors.Add("Select the agency's country.");
            if (errors.Count > 0) return true;

            company.CompanyName = req.Name.Trim();
            company.Country = PhoneFormats.For(req.Country).Code;
            await _master.SaveChangesAsync();
            return true;
        }

        // Suspending an agency stops everyone in it from logging in. false = not found.
        public async Task<bool> SetActiveAsync(int companyId, bool isActive)
        {
            var company = await _master.Companies.FirstOrDefaultAsync(c => c.CompanyId == companyId);
            if (company == null) return false;

            company.IsActive = isActive;
            await _master.SaveChangesAsync();
            return true;
        }

        // =============== database connections ===============
        public async Task<List<ConnectionDto>> ConnectionsAsync()
        {
            var rows = await _master.CompanyDatabases.AsNoTracking().Include(d => d.Company).Where(d => d.IsActive).ToListAsync();

            return rows.Where(d => d.Company != null).OrderBy(d => d.Company!.CompanyName).Select(d =>
            {
                string code = d.Company!.CompanyCode;
                string source = !string.IsNullOrWhiteSpace(_config["ConnectionStrings:LocalTenant" + code]) ? "Settings file"
                              : !string.IsNullOrEmpty(d.ConnectionStringProtected) ? "Saved in Master"
                              : !string.IsNullOrWhiteSpace(_config["ConnectionStrings:TenantTemplate"]) ? "Shared template"
                              : "Missing";

                return new ConnectionDto
                {
                    CompanyId = d.CompanyId,
                    Code = code,
                    Name = d.Company.CompanyName,
                    ServerName = d.ServerName,
                    DatabaseName = d.DatabaseName,
                    Source = source
                };
            }).ToList();
        }

        public async Task<ConnectionTestDto> TestAsync(int companyId)
        {
            var db = await _master.CompanyDatabases.AsNoTracking().Include(d => d.Company)
                .FirstOrDefaultAsync(d => d.CompanyId == companyId && d.IsActive);
            if (db?.Company == null) return new ConnectionTestDto { Ok = false, Message = "Agency not found." };

            try
            {
                using var ctx = _tenants.Create(db.Company.CompanyCode, db.ServerName, db.DatabaseName);
                bool ok = await ctx.Database.CanConnectAsync();
                return new ConnectionTestDto { Ok = ok, Message = ok ? "Connected to " + db.DatabaseName : "Could not connect to " + db.DatabaseName + "." };
            }
            catch (Exception ex)
            {
                return new ConnectionTestDto { Ok = false, Message = ex.Message };
            }
        }

        // Saves a new connection string for an agency (encrypted), after checking that it works. false = not found.
        public async Task<bool> UpdateConnectionAsync(int companyId, string connection, List<string> errors)
        {
            var db = await _master.CompanyDatabases.Include(d => d.Company)
                .FirstOrDefaultAsync(d => d.CompanyId == companyId && d.IsActive);
            if (db?.Company == null) return false;

            connection = (connection ?? "").Trim();
            ReadConnection(connection, out var server, out var database, errors);
            if (errors.Count > 0) return true;

            try
            {
                using var ctx = _tenants.CreateFromConnection(connection);
                if (!await ctx.Database.CanConnectAsync())
                {
                    errors.Add("Could not connect with that connection string.");
                    return true;
                }
            }
            catch (Exception ex)
            {
                errors.Add("Could not connect with that connection string. " + ex.Message);
                return true;
            }

            db.ConnectionStringProtected = _stored.Protect(connection);
            db.ServerName = server;
            db.DatabaseName = database;
            await _master.SaveChangesAsync();
            _stored.Forget(db.Company.CompanyCode);
            return true;
        }

        // The server and database name inside a connection string
        private static void ReadConnection(string connection, out string server, out string database, List<string> errors)
        {
            server = "";
            database = "";
            try
            {
                var builder = new SqlConnectionStringBuilder(connection);
                server = builder.DataSource;
                database = builder.InitialCatalog;
            }
            catch (Exception)
            {
                errors.Add("The connection string is not valid.");
                return;
            }

            if (server.Length == 0 || database.Length == 0 || server.Length > 200 || database.Length > 200)
                errors.Add("The connection string must include the server and the database name.");
        }
    }
}