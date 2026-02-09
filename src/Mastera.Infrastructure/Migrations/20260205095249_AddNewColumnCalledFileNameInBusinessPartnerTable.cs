using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Mastera.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddNewColumnCalledFileNameInBusinessPartnerTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "file_name",
                table: "business_partners",
                type: "longtext",
                nullable: true)
                .Annotation("MySql:CharSet", "utf8mb4");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "file_name",
                table: "business_partners");
        }
    }
}
