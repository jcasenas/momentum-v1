using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using MomentumCRM.api.filters;
using MomentumCRM.api.seeding;
using MomentumCRM.api.services;
using MomentumCRM.infrastructure.data;
using System.Text;
using System.Text.Json.Serialization;

var builder = WebApplication.CreateBuilder(args);

// Enums travel as text ("Complaint", "InProgress") so the screens can read them easily
// The screens leave display-only fields empty (CustomerName, TierName...). Without this setting ASP.NET
// refuses the request with a 400 because those non-nullable strings are "required".
builder.Services.AddControllers(o =>
{
    o.SuppressImplicitRequiredAttributeForNonNullableReferenceTypes = true;
    o.Filters.Add<TenantScopeFilter>();      // keeps the Super Admin out of the agency endpoints
})
    .AddJsonOptions(o => o.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter()));

// Master database + Identity (usernames and passwords)
builder.Services.AddDbContext<MasterCrmDbContext>(o =>
    o.UseSqlServer(builder.Configuration.GetConnectionString("LocalMaster")));

builder.Services
    .AddIdentityCore<IdentityUser>(o =>
    {
        // Relaxed so the test password "password" is accepted. Tighten these for real use.
        o.Password.RequireDigit = false;
        o.Password.RequireLowercase = false;
        o.Password.RequireUppercase = false;
        o.Password.RequireNonAlphanumeric = false;
        o.Password.RequiredLength = 6;
    })
    .AddEntityFrameworkStores<MasterCrmDbContext>();

// Tenant databases are opened per request through the factory
// Connection strings the Super Admin saves for agencies are encrypted with Data Protection
builder.Services.AddDataProtection();
builder.Services.AddSingleton<StoredTenantConnections>();
builder.Services.AddSingleton<ITenantConnectionResolver>(sp => sp.GetRequiredService<StoredTenantConnections>());
builder.Services.AddSingleton<TenantDbContextFactory>();
builder.Services.AddSingleton<TokenService>();
builder.Services.AddSingleton<SyncService>();
builder.Services.AddHostedService<SyncBackgroundService>();
builder.Services.AddHostedService<LapseBackgroundService>();   // daily look for overdue payments (notices only)

// Every request except login must carry the token
builder.Services
    .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.MapInboundClaims = false;
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            RoleClaimType = "userrole",              // so [Authorize(Roles = "SuperAdmin")] reads our role claim
            ValidIssuer = builder.Configuration["Jwt:Issuer"],
            ValidAudience = builder.Configuration["Jwt:Audience"],
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(builder.Configuration["Jwt:Key"]!))
        };
    });
builder.Services.AddAuthorization();

// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

// ---------- one-time startup jobs ----------
// Each one is switched on in appsettings.json. Turn it back to false after the run that needed it.
//   Seed:RunOnStartup      creates the databases and adds the test accounts
//   MigrateOnStartup       applies new migrations to the Master and every tenant database
//   Seed:SampleData        adds Tenant C sample customers, production data and payments
//   Seed:ResetProduction   with Seed:SampleData: first deletes the earlier sample production data, then seeds it again
bool seedOnStartup = app.Configuration.GetValue<bool>("Seed:RunOnStartup", false);
bool migrateOnStartup = app.Configuration.GetValue<bool>("MigrateOnStartup", false);
bool seedSampleData = app.Configuration.GetValue<bool>("Seed:SampleData", false);
bool resetProduction = app.Configuration.GetValue<bool>("Seed:ResetProduction", false);
bool seedTenantB = app.Configuration.GetValue<bool>("Seed:TenantB", false);
bool seedTenantBBulk = app.Configuration.GetValue<bool>("Seed:TenantBBulk", false);

if (seedOnStartup)
    await DatabaseSeeder.SeedAsync(app.Services, app.Configuration);

// Skipped while developing: the WinForms app calls the plain http address, and a redirect to https
// would make it lose its login token on the way
if (!app.Environment.IsDevelopment())
{
    app.UseHttpsRedirection();
}

if (migrateOnStartup)
{
    // The local Master database may not exist yet (first run, seeding off): create it first so the tenant migrator has something to read.
    // The sync then fills it from the cloud.
    using (var scope = app.Services.CreateScope())
        await scope.ServiceProvider.GetRequiredService<MasterCrmDbContext>().Database.MigrateAsync();

    await TenantMigrator.MigrateAllAsync(app.Services, app.Logger);
}

// Runs after the migrations so the tables exist. The order matters: each seeder needs the one before it.
if (seedSampleData)
{
    await TenantCSampleDataSeeder.SeedTenantCAsync(app.Services, app.Logger);
    await TenantCProductionSampleSeeder.SeedTenantCProductionAsync(app.Services, app.Logger, resetProduction);
    await TenantCLapseDemoSeeder.SeedTenantCLapseDemoAsync(app.Services, app.Logger);   // makes the payments realistic for the lapse policy
}

if (seedTenantB)
    await TenantBSampleDataSeeder.SeedTenantBAsync(app.Services, app.Logger);

if (seedTenantBBulk)
    await TenantBBulkSeeder.SeedAsync(app.Services, app.Logger);

app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();

app.Run();