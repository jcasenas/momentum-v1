using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MomentumCRM.infrastructure.Migrations.Tenant
{
    /// <inheritdoc />
    public partial class AddPromotions : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "PromotionId",
                table: "Retainers",
                type: "int",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "Promotions",
                columns: table => new
                {
                    PromotionId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    PercentOff = table.Column<decimal>(type: "decimal(5,2)", precision: 5, scale: 2, nullable: false),
                    StartDate = table.Column<DateTime>(type: "date", nullable: false),
                    EndDate = table.Column<DateTime>(type: "date", nullable: false),
                    RetainerTierId = table.Column<int>(type: "int", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Promotions", x => x.PromotionId);
                    table.CheckConstraint("CK_Promotions_Dates", "[EndDate] >= [StartDate]");
                    table.CheckConstraint("CK_Promotions_Percent", "[PercentOff] > 0 AND [PercentOff] <= 100");
                    table.ForeignKey(
                        name: "FK_Promotions_RetainerTiers_RetainerTierId",
                        column: x => x.RetainerTierId,
                        principalTable: "RetainerTiers",
                        principalColumn: "RetainerTierId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Retainers_PromotionId",
                table: "Retainers",
                column: "PromotionId");

            migrationBuilder.CreateIndex(
                name: "IX_Promotions_RetainerTierId",
                table: "Promotions",
                column: "RetainerTierId");

            migrationBuilder.AddForeignKey(
                name: "FK_Retainers_Promotions_PromotionId",
                table: "Retainers",
                column: "PromotionId",
                principalTable: "Promotions",
                principalColumn: "PromotionId",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Retainers_Promotions_PromotionId",
                table: "Retainers");

            migrationBuilder.DropTable(
                name: "Promotions");

            migrationBuilder.DropIndex(
                name: "IX_Retainers_PromotionId",
                table: "Retainers");

            migrationBuilder.DropColumn(
                name: "PromotionId",
                table: "Retainers");
        }
    }
}
