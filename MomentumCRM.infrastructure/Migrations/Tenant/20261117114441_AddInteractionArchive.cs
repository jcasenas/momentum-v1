using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MomentumCRM.infrastructure.Migrations.Tenant
{
    /// <inheritdoc />
    public partial class AddInteractionArchive : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "IsArchived",
                table: "CustomerInteractions",
                type: "bit",
                nullable: false,
                defaultValue: false);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IsArchived",
                table: "CustomerInteractions");
        }
    }
}
