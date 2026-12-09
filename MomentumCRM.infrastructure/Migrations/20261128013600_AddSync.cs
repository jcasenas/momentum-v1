using System;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using MomentumCRM.infrastructure.data;

#nullable disable

namespace MomentumCRM.infrastructure.Migrations
{
    [DbContext(typeof(MasterCrmDbContext))]
    [Migration("20261128013600_AddSync")]
    public partial class AddSync : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "IsSynced",
                table: "UserCompanies",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<Guid>(
                name: "SyncId",
                table: "UserCompanies",
                type: "uniqueidentifier",
                nullable: false,
                defaultValueSql: "NEWID()");

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedAt",
                table: "UserCompanies",
                type: "datetime2",
                nullable: false,
                defaultValueSql: "SYSUTCDATETIME()");

            migrationBuilder.AddColumn<bool>(
                name: "IsSynced",
                table: "TermsVersions",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<Guid>(
                name: "SyncId",
                table: "TermsVersions",
                type: "uniqueidentifier",
                nullable: false,
                defaultValueSql: "NEWID()");

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedAt",
                table: "TermsVersions",
                type: "datetime2",
                nullable: false,
                defaultValueSql: "SYSUTCDATETIME()");

            migrationBuilder.AddColumn<bool>(
                name: "IsSynced",
                table: "TermsAcceptances",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<Guid>(
                name: "SyncId",
                table: "TermsAcceptances",
                type: "uniqueidentifier",
                nullable: false,
                defaultValueSql: "NEWID()");

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedAt",
                table: "TermsAcceptances",
                type: "datetime2",
                nullable: false,
                defaultValueSql: "SYSUTCDATETIME()");

            migrationBuilder.AddColumn<bool>(
                name: "IsSynced",
                table: "SubscriptionPlans",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<Guid>(
                name: "SyncId",
                table: "SubscriptionPlans",
                type: "uniqueidentifier",
                nullable: false,
                defaultValueSql: "NEWID()");

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedAt",
                table: "SubscriptionPlans",
                type: "datetime2",
                nullable: false,
                defaultValueSql: "SYSUTCDATETIME()");

            migrationBuilder.AddColumn<bool>(
                name: "IsSynced",
                table: "CompanySubscriptions",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<Guid>(
                name: "SyncId",
                table: "CompanySubscriptions",
                type: "uniqueidentifier",
                nullable: false,
                defaultValueSql: "NEWID()");

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedAt",
                table: "CompanySubscriptions",
                type: "datetime2",
                nullable: false,
                defaultValueSql: "SYSUTCDATETIME()");

            migrationBuilder.AddColumn<bool>(
                name: "IsSynced",
                table: "CompanyDatabases",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<Guid>(
                name: "SyncId",
                table: "CompanyDatabases",
                type: "uniqueidentifier",
                nullable: false,
                defaultValueSql: "NEWID()");

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedAt",
                table: "CompanyDatabases",
                type: "datetime2",
                nullable: false,
                defaultValueSql: "SYSUTCDATETIME()");

            migrationBuilder.AddColumn<bool>(
                name: "IsSynced",
                table: "Companies",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<Guid>(
                name: "SyncId",
                table: "Companies",
                type: "uniqueidentifier",
                nullable: false,
                defaultValueSql: "NEWID()");

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedAt",
                table: "Companies",
                type: "datetime2",
                nullable: false,
                defaultValueSql: "SYSUTCDATETIME()");

            migrationBuilder.AddColumn<bool>(
                name: "IsSynced",
                table: "AspNetUsers",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<Guid>(
                name: "SyncId",
                table: "AspNetUsers",
                type: "uniqueidentifier",
                nullable: false,
                defaultValueSql: "NEWID()");

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedAt",
                table: "AspNetUsers",
                type: "datetime2",
                nullable: false,
                defaultValueSql: "SYSUTCDATETIME()");

            migrationBuilder.CreateTable(
                name: "SyncTombstones",
                columns: table => new
                {
                    TombstoneId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TableName = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: false),
                    RowSyncId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    DeletedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    IsSynced = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SyncTombstones", x => x.TombstoneId);
                });

            migrationBuilder.CreateIndex(
                name: "IX_UserCompanies_SyncId",
                table: "UserCompanies",
                column: "SyncId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_TermsVersions_SyncId",
                table: "TermsVersions",
                column: "SyncId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_TermsAcceptances_SyncId",
                table: "TermsAcceptances",
                column: "SyncId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_SubscriptionPlans_SyncId",
                table: "SubscriptionPlans",
                column: "SyncId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_CompanySubscriptions_SyncId",
                table: "CompanySubscriptions",
                column: "SyncId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_CompanyDatabases_SyncId",
                table: "CompanyDatabases",
                column: "SyncId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Companies_SyncId",
                table: "Companies",
                column: "SyncId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUsers_SyncId",
                table: "AspNetUsers",
                column: "SyncId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_SyncTombstones_TableName_RowSyncId",
                table: "SyncTombstones",
                columns: new[] { "TableName", "RowSyncId" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "SyncTombstones");

            migrationBuilder.DropIndex(
                name: "IX_UserCompanies_SyncId",
                table: "UserCompanies");

            migrationBuilder.DropIndex(
                name: "IX_TermsVersions_SyncId",
                table: "TermsVersions");

            migrationBuilder.DropIndex(
                name: "IX_TermsAcceptances_SyncId",
                table: "TermsAcceptances");

            migrationBuilder.DropIndex(
                name: "IX_SubscriptionPlans_SyncId",
                table: "SubscriptionPlans");

            migrationBuilder.DropIndex(
                name: "IX_CompanySubscriptions_SyncId",
                table: "CompanySubscriptions");

            migrationBuilder.DropIndex(
                name: "IX_CompanyDatabases_SyncId",
                table: "CompanyDatabases");

            migrationBuilder.DropIndex(
                name: "IX_Companies_SyncId",
                table: "Companies");

            migrationBuilder.DropIndex(
                name: "IX_AspNetUsers_SyncId",
                table: "AspNetUsers");

            migrationBuilder.DropColumn(
                name: "IsSynced",
                table: "UserCompanies");

            migrationBuilder.DropColumn(
                name: "SyncId",
                table: "UserCompanies");

            migrationBuilder.DropColumn(
                name: "UpdatedAt",
                table: "UserCompanies");

            migrationBuilder.DropColumn(
                name: "IsSynced",
                table: "TermsVersions");

            migrationBuilder.DropColumn(
                name: "SyncId",
                table: "TermsVersions");

            migrationBuilder.DropColumn(
                name: "UpdatedAt",
                table: "TermsVersions");

            migrationBuilder.DropColumn(
                name: "IsSynced",
                table: "TermsAcceptances");

            migrationBuilder.DropColumn(
                name: "SyncId",
                table: "TermsAcceptances");

            migrationBuilder.DropColumn(
                name: "UpdatedAt",
                table: "TermsAcceptances");

            migrationBuilder.DropColumn(
                name: "IsSynced",
                table: "SubscriptionPlans");

            migrationBuilder.DropColumn(
                name: "SyncId",
                table: "SubscriptionPlans");

            migrationBuilder.DropColumn(
                name: "UpdatedAt",
                table: "SubscriptionPlans");

            migrationBuilder.DropColumn(
                name: "IsSynced",
                table: "CompanySubscriptions");

            migrationBuilder.DropColumn(
                name: "SyncId",
                table: "CompanySubscriptions");

            migrationBuilder.DropColumn(
                name: "UpdatedAt",
                table: "CompanySubscriptions");

            migrationBuilder.DropColumn(
                name: "IsSynced",
                table: "CompanyDatabases");

            migrationBuilder.DropColumn(
                name: "SyncId",
                table: "CompanyDatabases");

            migrationBuilder.DropColumn(
                name: "UpdatedAt",
                table: "CompanyDatabases");

            migrationBuilder.DropColumn(
                name: "IsSynced",
                table: "Companies");

            migrationBuilder.DropColumn(
                name: "SyncId",
                table: "Companies");

            migrationBuilder.DropColumn(
                name: "UpdatedAt",
                table: "Companies");

            migrationBuilder.DropColumn(
                name: "IsSynced",
                table: "AspNetUsers");

            migrationBuilder.DropColumn(
                name: "SyncId",
                table: "AspNetUsers");

            migrationBuilder.DropColumn(
                name: "UpdatedAt",
                table: "AspNetUsers");
        }
    }
}