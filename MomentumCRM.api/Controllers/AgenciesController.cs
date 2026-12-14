using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using MomentumCRM.api.services;
using MomentumCRM.domain.session;
using MomentumCRM.domain.entities;
using MomentumCRM.domain.enums;
using MomentumCRM.domain.rules;
using MomentumCRM.infrastructure.data;
using System.Text.RegularExpressions;

namespace MomentumCRM.api.Controllers
{
    // Super Admin only: every agency on the platform, creating one, and how each one's database is reached
    [ApiController]
    [Authorize(Roles = "SuperAdmin")]
    [Route("api/agencies")]
    public class AgenciesController : ControllerBase
    {
        private readonly MasterCrmDbContext _master;
        private readonly TenantDbContextFactory _tenants;
        private readonly UserManager<IdentityUser> _users;
        private readonly IConfiguration _config;
        private readonly StoredTenantConnections _stored;

        public AgenciesController(MasterCrmDbContext master, TenantDbContextFactory tenants, UserManager<IdentityUser> users,
                                  IConfiguration config, StoredTenantConnections stored)
        {
            _master = master;
            _tenants = tenants;
            _users = users;
            _config = config;
            _stored = stored;
        }

        // GET api/agencies
        [HttpGet]
        public async Task<ActionResult<List<Company>>> List()
        {
            var companies = await _master.Companies.AsNoTracking().OrderBy(c => c.CompanyName).ToListAsync();
            var databases = await _master.CompanyDatabases.AsNoTracking().Where(d => d.IsActive).ToListAsync();
            var subscriptions = await _master.CompanySubscriptions.AsNoTracking().Include(s => s.Plan).ToListAsync();

            var list = new List<Company>();
            foreach (var c in companies)
            {
                var db = databases.FirstOrDefault(d => d.CompanyId == c.CompanyId);
                var sub = subscriptions.Where(s => s.CompanyId == c.CompanyId).OrderByDescending(s => s.StartDate).FirstOrDefault();

                var row = new Company
                {
                    CompanyId = c.CompanyId,
                    CompanyCode = c.CompanyCode,
                    CompanyName = c.CompanyName,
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
                        row.UsersUsed = ctx.Employees.Count(e => e.IsActive);
                        row.BranchesUsed = ctx.Branches.Count(b => b.IsActive);
                    }
                    catch (Exception) { }
                }

                list.Add(row);
            }
            return list;
        }

        // GET api/agencies/plans   (active plans, for the plan dropdown)
        [HttpGet("plans")]
        public async Task<ActionResult<List<SubscriptionPlan>>> Plans()
        {
            var plans = await _master.SubscriptionPlans.AsNoTracking()
                .Where(p => p.IsActive && !p.IsArchived).OrderBy(p => p.MonthlyFee).ToListAsync();

            return plans.Select(p => new SubscriptionPlan
            {
                SubscriptionPlanId = p.SubscriptionPlanId,
                Name = p.Name,
                MonthlyFee = p.MonthlyFee,
                MaxUsers = p.MaxUsers,
                MaxBranches = p.MaxBranches,
                HasBusinessIntelligence = p.HasBusinessIntelligence
            }).ToList();
        }

        // POST api/agencies   (returns the new company id)
        // Creates the agency, its database tables, a one-year subscription and its first Admin ("<code>.admin").
        // Body: a Company with CompanyCode, CompanyName, Country, PlanId, AdminFullName, AdminPassword
        // and either ConnectionString or ServerName + DatabaseName.
        [HttpPost]
        public async Task<ActionResult<int>> Create(Company request)
        {
            var errors = new List<string>();
            string code = (request.CompanyCode ?? "").Trim().ToUpper();

            if (!Regex.IsMatch(code, "^[A-Z0-9]{1,20}$")) errors.Add("Code must be 1 to 20 letters or numbers.");
            if (string.IsNullOrWhiteSpace(request.CompanyName) || request.CompanyName.Trim().Length > 200) errors.Add("Agency name is required (200 characters or less).");
            if (!PhoneFormats.IsKnown(request.Country)) errors.Add("Select the agency's country.");

            // A pasted connection string gives the server and database name. Without one they must be typed.
            string? connection = string.IsNullOrWhiteSpace(request.ConnectionString) ? null : request.ConnectionString.Trim();
            string server = (request.ServerName ?? "").Trim();
            string database = (request.DatabaseName ?? "").Trim();
            if (connection != null) ReadConnection(connection, out server, out database, errors);
            else if (server.Length == 0 || database.Length == 0) errors.Add("Paste the connection string, or enter the server and database name.");
            if (string.IsNullOrWhiteSpace(request.AdminFullName) || request.AdminFullName.Trim().Length > 100) errors.Add("The first Admin's full name is required.");
            errors.AddRange(UserRules.ValidatePassword(request.AdminPassword));
            if (errors.Count > 0) return Problems(errors);

            string adminUsername = code.ToLower() + ".admin";
            var plan = await _master.SubscriptionPlans.FirstOrDefaultAsync(p => p.SubscriptionPlanId == request.PlanId && p.IsActive && !p.IsArchived);
            if (plan == null) errors.Add("Select a plan.");
            if (await _master.Companies.AnyAsync(c => c.CompanyCode == code)) errors.Add("An agency with this code already exists.");
            if (await _users.FindByNameAsync(adminUsername) != null) errors.Add("The username " + adminUsername + " is already taken.");
            if (errors.Count > 0) return Problems(errors);

            // Set up the agency's database first, so nothing is saved in Master if it can't be reached
            using var ctx = connection != null ? _tenants.CreateFromConnection(connection) : _tenants.Create(code, server, database);
            try
            {
                await ctx.Database.MigrateAsync();
            }
            catch (Exception ex)
            {
                errors.Add("Could not set up the agency database. Check the connection string, the server and that the database exists. " + ex.Message);
                return Problems(errors);
            }

            var company = new Company { CompanyCode = code, CompanyName = request.CompanyName.Trim(), Country = PhoneFormats.For(request.Country).Code };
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
            var created = await _users.CreateAsync(identity, request.AdminPassword!);
            if (!created.Succeeded)
            {
                // Undo the Master rows so the code can be used again
                _master.CompanySubscriptions.RemoveRange(_master.CompanySubscriptions.Where(s => s.CompanyId == company.CompanyId));
                _master.CompanyDatabases.RemoveRange(_master.CompanyDatabases.Where(d => d.CompanyId == company.CompanyId));
                _master.Companies.Remove(company);
                await _master.SaveChangesAsync();

                errors.AddRange(created.Errors.Select(e => e.Description));
                return Problems(errors);
            }

            _master.UserCompanies.Add(new UserCompany { IdentityUserId = identity.Id, CompanyId = company.CompanyId });
            await _master.SaveChangesAsync();

            ctx.Employees.Add(new Employee { IdentityUserId = identity.Id, FullName = request.AdminFullName!.Trim(), Role = Role.Admin });
            await ctx.SaveChangesAsync();

            return company.CompanyId;
        }

        // PUT api/agencies/5/active?isActive=false   (suspending an agency stops everyone in it from logging in)
        [HttpPut("{id}/active")]
        public async Task<IActionResult> SetActive(int id, bool isActive)
        {
            var company = await _master.Companies.FirstOrDefaultAsync(c => c.CompanyId == id);
            if (company == null) return NotFound();

            company.IsActive = isActive;
            await _master.SaveChangesAsync();
            return NoContent();
        }

        // PUT api/agencies/5   (name and country only; the code is the username prefix and the database key, so it never changes)
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, Company request)
        {
            var company = await _master.Companies.FirstOrDefaultAsync(c => c.CompanyId == id);
            if (company == null) return NotFound();

            var errors = new List<string>();
            if (string.IsNullOrWhiteSpace(request.CompanyName) || request.CompanyName.Trim().Length > 200) errors.Add("Agency name is required (200 characters or less).");
            if (!PhoneFormats.IsKnown(request.Country)) errors.Add("Select the agency's country.");
            if (errors.Count > 0) return Problems(errors);

            company.CompanyName = request.CompanyName.Trim();
            company.Country = PhoneFormats.For(request.Country).Code;
            await _master.SaveChangesAsync();
            return NoContent();
        }

        // =============== database connections ===============

        // GET api/agencies/connections
        [HttpGet("connections")]
        public async Task<ActionResult<List<CompanyDatabase>>> Connections()
        {
            var rows = await _master.CompanyDatabases.AsNoTracking().Include(d => d.Company).Where(d => d.IsActive).ToListAsync();

            return rows.Where(d => d.Company != null).OrderBy(d => d.Company!.CompanyName).Select(d =>
            {
                string code = d.Company!.CompanyCode;
                string source = !string.IsNullOrWhiteSpace(_config["ConnectionStrings:LocalTenant" + code]) ? "Settings file"
                              : !string.IsNullOrEmpty(d.ConnectionStringProtected) ? "Saved in Master"
                              : !string.IsNullOrWhiteSpace(_config["ConnectionStrings:TenantTemplate"]) ? "Shared template"
                              : "Missing";

                // a fresh copy: the encrypted connection string is never sent to the screen
                return new CompanyDatabase
                {
                    CompanyId = d.CompanyId,
                    AgencyCode = code,
                    AgencyName = d.Company.CompanyName,
                    ServerName = d.ServerName,
                    DatabaseName = d.DatabaseName,
                    Source = source
                };
            }).ToList();
        }

        // POST api/agencies/5/test
        [HttpPost("{id}/test")]
        public async Task<ActionResult<CompanyDatabase>> Test(int id)
        {
            var db = await _master.CompanyDatabases.AsNoTracking().Include(d => d.Company)
                .FirstOrDefaultAsync(d => d.CompanyId == id && d.IsActive);
            if (db?.Company == null) return new CompanyDatabase { CompanyId = id, IsConnected = false, Message = "Agency not found." };

            try
            {
                using var ctx = _tenants.Create(db.Company.CompanyCode, db.ServerName, db.DatabaseName);
                bool ok = await ctx.Database.CanConnectAsync();
                return new CompanyDatabase { CompanyId = id, IsConnected = ok, Message = ok ? "Connected to " + db.DatabaseName : "Could not connect to " + db.DatabaseName + "." };
            }
            catch (Exception ex)
            {
                return new CompanyDatabase { CompanyId = id, IsConnected = false, Message = ex.Message };
            }
        }

        // PUT api/agencies/5/connection   (saved encrypted, after checking that it works)
        [HttpPut("{id}/connection")]
        public async Task<IActionResult> UpdateConnection(int id, CompanyDatabase request)
        {
            var db = await _master.CompanyDatabases.Include(d => d.Company)
                .FirstOrDefaultAsync(d => d.CompanyId == id && d.IsActive);
            if (db?.Company == null) return NotFound();

            var errors = new List<string>();
            string connection = (request.ConnectionString ?? "").Trim();
            ReadConnection(connection, out var server, out var database, errors);
            if (errors.Count > 0) return Problems(errors);

            try
            {
                using var ctx = _tenants.CreateFromConnection(connection);
                if (!await ctx.Database.CanConnectAsync())
                {
                    errors.Add("Could not connect with that connection string.");
                    return Problems(errors);
                }
            }
            catch (Exception ex)
            {
                errors.Add("Could not connect with that connection string. " + ex.Message);
                return Problems(errors);
            }

            db.ConnectionStringProtected = _stored.Protect(connection);
            db.ServerName = server;
            db.DatabaseName = database;
            await _master.SaveChangesAsync();
            _stored.Forget(db.Company.CompanyCode);
            return NoContent();
        }

        private BadRequestObjectResult Problems(List<string> errors)
        {
            return BadRequest(new { Errors = errors });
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