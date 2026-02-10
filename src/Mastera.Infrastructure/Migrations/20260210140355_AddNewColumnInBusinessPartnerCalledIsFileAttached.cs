using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Mastera.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddNewColumnInBusinessPartnerCalledIsFileAttached : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "is_file_attached",
                table: "business_partners",
                type: "tinyint(1)",
                nullable: false,
                defaultValue: false);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "is_file_attached",
                table: "business_partners");
        }
    }
}
