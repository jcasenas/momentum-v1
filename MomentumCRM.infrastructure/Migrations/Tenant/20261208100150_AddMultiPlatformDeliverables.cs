using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MomentumCRM.infrastructure.Migrations.Tenant
{
    /// <inheritdoc />
    public partial class AddMultiPlatformDeliverables : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Caption",
                table: "Deliverables");

            migrationBuilder.DropColumn(
                name: "Platform",
                table: "Deliverables");

            migrationBuilder.DropColumn(
                name: "ScheduledDate",
                table: "Deliverables");

            migrationBuilder.CreateTable(
                name: "ContentRequestPlatforms",
                columns: table => new
                {
                    ContentRequestPlatformId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ContentRequestId = table.Column<int>(type: "int", nullable: false),
                    Platform = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    SyncId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    IsSynced = table.Column<bool>(type: "bit", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ContentRequestPlatforms", x => x.ContentRequestPlatformId);
                    table.ForeignKey(
                        name: "FK_ContentRequestPlatforms_ContentRequests_ContentRequestId",
                        column: x => x.ContentRequestId,
                        principalTable: "ContentRequests",
                        principalColumn: "ContentRequestId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "DeliverablePlatforms",
                columns: table => new
                {
                    DeliverablePlatformId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    DeliverableId = table.Column<int>(type: "int", nullable: false),
                    Platform = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    Caption = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    PostAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    SyncId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    IsSynced = table.Column<bool>(type: "bit", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DeliverablePlatforms", x => x.DeliverablePlatformId);
                    table.ForeignKey(
                        name: "FK_DeliverablePlatforms_Deliverables_DeliverableId",
                        column: x => x.DeliverableId,
                        principalTable: "Deliverables",
                        principalColumn: "DeliverableId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_ContentRequestPlatforms_ContentRequestId_Platform",
                table: "ContentRequestPlatforms",
                columns: new[] { "ContentRequestId", "Platform" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ContentRequestPlatforms_SyncId",
                table: "ContentRequestPlatforms",
                column: "SyncId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_DeliverablePlatforms_DeliverableId_Platform",
                table: "DeliverablePlatforms",
                columns: new[] { "DeliverableId", "Platform" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_DeliverablePlatforms_SyncId",
                table: "DeliverablePlatforms",
                column: "SyncId",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ContentRequestPlatforms");

            migrationBuilder.DropTable(
                name: "DeliverablePlatforms");

            migrationBuilder.AddColumn<string>(
                name: "Caption",
                table: "Deliverables",
                type: "nvarchar(1000)",
                maxLength: 1000,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Platform",
                table: "Deliverables",
                type: "nvarchar(20)",
                maxLength: 20,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<DateTime>(
                name: "ScheduledDate",
                table: "Deliverables",
                type: "date",
                nullable: true);
        }
    }
}
