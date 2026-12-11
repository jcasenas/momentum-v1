using Microsoft.AspNetCore.Identity;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using MomentumCRM.domain.entities;
using MomentumCRM.domain.enums;
using MomentumCRM.infrastructure.data;

namespace MomentumCRM.api.seeding
{
    // Development only. On first run it:
    //  1. applies the Master migrations and creates the three tenants (Companies + CompanyDatabases)
    //  2. applies the tenant migrations to each tenant database
    //  3. creates the people: branches (Tenant C only), employees, and an Identity login for each (password "password")
    //  4. adds a few customers so the customer dropdown has something in it
    // There are no inquiries, complaints or feedback. Those are for you to enter.
    // It skips everything if companies already exist.
    public static class DatabaseSeeder
    {
        private const string TestPassword = "password";

        private record EmployeePlan(string Username, string FullName, Role Role, StaffType? StaffType, int? BranchIndex);

        private record TenantPlan(string Code, string Name, string DatabaseName, string[] Branches,
                                  EmployeePlan[] Employees, string[] Customers);

        private static readonly TenantPlan[] Plans =
        {
            new TenantPlan("C", "Momentum Creative Studio", "MomentumTenantC",
                new[] { "Main|Davao City", "North|Tagum City", "South|Digos City" },
                new[]
                {
                    new EmployeePlan("c.admin",         "Camille Rivera",   Role.Admin,   null, 0),
                    new EmployeePlan("c.manager1",      "Marco Dela Cruz",  Role.Manager, null, 0),
                    new EmployeePlan("c.manager2",      "Isabel Tan",       Role.Manager, null, 1),
                    new EmployeePlan("c.manager3",      "Rhea Gonzales",    Role.Manager, null, 2),
                    new EmployeePlan("c.videographer1", "Joshua Pineda",    Role.Staff,   StaffType.Videographer,       0),
                    new EmployeePlan("c.editor1",       "Gabriel Uy",       Role.Staff,   StaffType.Editor,             1),
                    new EmployeePlan("c.smm1",          "Alyssa Chua",      Role.Staff,   StaffType.SocialMediaManager, 2)
                },
                new[] { "Mika Santos", "Jarel Dizon", "Trixie Valdez", "Paolo Reyes", "Lia Fernandez", "Carlo Mendoza" }),

            new TenantPlan("A", "Brightside Media", "MomentumTenantA",
                new string[0],
                new[]
                {
                    new EmployeePlan("a.admin",         "Andrea Villanueva", Role.Admin,   null, null),
                    new EmployeePlan("a.manager1",      "Dennis Cortez",     Role.Manager, null, null),
                    new EmployeePlan("a.videographer1", "Kevin Mabini",      Role.Staff,   StaffType.Videographer,       null),
                    new EmployeePlan("a.editor1",       "Sofia Ilagan",      Role.Staff,   StaffType.Editor,             null),
                    new EmployeePlan("a.smm1",          "Tristan Roxas",     Role.Staff,   StaffType.SocialMediaManager, null)
                },
                new[] { "Lena Marquez", "Oscar Dimaculangan", "Faye Santiago", "Ramon Abad" }),

            new TenantPlan("B", "Northwind Creators", "MomentumTenantB",
                new string[0],
                new[]
                {
                    new EmployeePlan("b.admin",         "Benedict Alonzo",   Role.Admin,   null, null),
                    new EmployeePlan("b.manager1",      "Erika Manansala",   Role.Manager, null, null),
                    new EmployeePlan("b.videographer1", "Luis Padua",        Role.Staff,   StaffType.Videographer,       null),
                    new EmployeePlan("b.editor1",       "Charm Evangelista", Role.Staff,   StaffType.Editor,             null),
                    new EmployeePlan("b.smm1",          "Harold Dizon",      Role.Staff,   StaffType.SocialMediaManager, null)
                },
                new[] { "Nina Cabrera", "Ben Salvador", "Trina Lopez", "Harvey Tolentino" })
        };

        // Customers cycle through these, so every tenant gets Active ones plus a Prospect (for inquiries)
        private static readonly CustomerStatus[] StatusCycle =
        {
            CustomerStatus.Active, CustomerStatus.Active, CustomerStatus.Prospect,
            CustomerStatus.Active, CustomerStatus.Paused, CustomerStatus.Churned
        };

        // The platform owner: an Identity login only. No UserCompany row and no Employee in any agency database.
        public static async Task EnsureSuperAdminAsync(UserManager<IdentityUser> users)
        {
            if (await users.FindByNameAsync(MomentumCRM.api.Controllers.AuthController.SuperAdminUsername) != null) return;

            var result = await users.CreateAsync(
                new IdentityUser { UserName = MomentumCRM.api.Controllers.AuthController.SuperAdminUsername }, TestPassword);
            if (!result.Succeeded)
                throw new InvalidOperationException("Could not create the super admin: " + string.Join(", ", result.Errors.Select(x => x.Description)));
        }

        public static async Task SeedAsync(IServiceProvider services, IConfiguration config)
        {
            using var scope = services.CreateScope();
            var master = scope.ServiceProvider.GetRequiredService<MasterCrmDbContext>();
            var users = scope.ServiceProvider.GetRequiredService<UserManager<IdentityUser>>();
            var tenants = scope.ServiceProvider.GetRequiredService<TenantDbContextFactory>();
            string defaultServer = config["Seed:ServerName"] ?? "localhost";

            await master.Database.MigrateAsync();
            await EnsureSuperAdminAsync(users);
            if (await master.Companies.AnyAsync()) return;

            foreach (var plan in Plans)
            {
                // Where this tenant's database lives. With ConnectionStrings:Tenant<code> set (MonsterASP) the server
                // and database name are read from that string. Otherwise the local defaults are used.
                string tenantServer = defaultServer;
                string tenantDatabase = plan.DatabaseName;
                string? connection = config["ConnectionStrings:Tenant" + plan.Code];
                if (!string.IsNullOrWhiteSpace(connection))
                {
                    var parsed = new SqlConnectionStringBuilder(connection);
                    tenantServer = parsed.DataSource;
                    tenantDatabase = parsed.InitialCatalog;
                }

                // Master: the company and where its database lives
                var company = new Company { CompanyCode = plan.Code, CompanyName = plan.Name };
                master.Companies.Add(company);
                await master.SaveChangesAsync();

                master.CompanyDatabases.Add(new CompanyDatabase
                {
                    CompanyId = company.CompanyId,
                    ServerName = tenantServer,
                    DatabaseName = tenantDatabase
                });
                await master.SaveChangesAsync();

                // Tenant: create the tables from the migrations
                using var tenant = tenants.Create(plan.Code, tenantServer, tenantDatabase);
                await tenant.Database.MigrateAsync();

                var branches = new List<Branch>();
                foreach (var text in plan.Branches)
                {
                    string[] parts = text.Split('|');
                    branches.Add(new Branch { Name = parts[0], Location = parts[1] });
                }
                tenant.Branches.AddRange(branches);
                await tenant.SaveChangesAsync();

                // Employees, each with an Identity login in Master
                var employees = new List<Employee>();
                foreach (var e in plan.Employees)
                {
                    var identity = new IdentityUser { UserName = e.Username };
                    var result = await users.CreateAsync(identity, TestPassword);
                    if (!result.Succeeded)
                        throw new InvalidOperationException(
                            "Could not create " + e.Username + ": " + string.Join(", ", result.Errors.Select(x => x.Description)));

                    master.UserCompanies.Add(new UserCompany { IdentityUserId = identity.Id, CompanyId = company.CompanyId });
                    employees.Add(new Employee
                    {
                        IdentityUserId = identity.Id,
                        BranchId = e.BranchIndex.HasValue ? branches[e.BranchIndex.Value].BranchId : (int?)null,
                        FullName = e.FullName,
                        Role = e.Role,
                        StaffType = e.StaffType
                    });
                }
                await master.SaveChangesAsync();
                tenant.Employees.AddRange(employees);
                await tenant.SaveChangesAsync();

                // A few customers (Prospects have no manager yet)
                var managers = employees.Where(e => e.Role == Role.Manager).ToList();
                var contentTypes = Enum.GetValues<ContentType>();
                var customers = new List<Customer>();
                for (int i = 0; i < plan.Customers.Length; i++)
                {
                    var status = StatusCycle[i % StatusCycle.Length];
                    int? branchId = branches.Count > 0 ? branches[i % branches.Count].BranchId : (int?)null;
                    var manager = managers.FirstOrDefault(m => branchId != null && m.BranchId == branchId)
                                  ?? managers[i % managers.Count];

                    customers.Add(new Customer
                    {
                        BranchId = branchId,
                        ManagerId = status == CustomerStatus.Prospect ? (int?)null : manager.EmployeeId,
                        Name = plan.Customers[i],
                        Email = plan.Customers[i].ToLower().Replace(' ', '.') + "@example.com",
                        ContentType = contentTypes[i % contentTypes.Length],
                        Status = status,
                        DateAdded = DateTime.UtcNow.Date.AddDays(-(30 + i * 5))
                    });
                }
                tenant.Customers.AddRange(customers);
                await tenant.SaveChangesAsync();
            }
        }
    }
}