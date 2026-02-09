using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Mastera.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AdjustTheResponeByDeletingTableBusinessPartnerItemAddNewFieldsInBusinessPartnerTaxStatusAndStatus : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "business_partner_items");

            migrationBuilder.RenameColumn(
                name: "industry",
                table: "business_partners",
                newName: "indicator");

            migrationBuilder.DropColumn(
                name: "address_number",
                table: "business_partners");

            migrationBuilder.AddColumn<string>(
                name: "status",
                table: "business_partners",
                type: "longtext",
                nullable: true)
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AddColumn<string>(
                name: "tax_Status",
                table: "business_partners",
                type: "longtext",
                nullable: true)
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AddColumn<string>(
                name: "desc",
                table: "business_partner_identifications",
                type: "longtext",
                nullable: true)
                .Annotation("MySql:CharSet", "utf8mb4");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            // remove newly added columns
            migrationBuilder.DropColumn(
                name: "status",
                table: "business_partners");

            migrationBuilder.DropColumn(
                name: "tax_Status",
                table: "business_partners");

            migrationBuilder.DropColumn(
                name: "desc",
                table: "business_partner_identifications");

            // restore renamed column
            migrationBuilder.RenameColumn(
                name: "indicator",
                table: "business_partners",
                newName: "industry");

            // restore dropped column
            migrationBuilder.AddColumn<string>(
                name: "address_number",
                table: "business_partners",
                type: "longtext",
                nullable: true)
                .Annotation("MySql:CharSet", "utf8mb4");

            // recreate dropped table
            migrationBuilder.CreateTable(
                name: "business_partner_items",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "char(36)", nullable: false, collation: "ascii_general_ci"),
                    business_partner_id = table.Column<Guid>(type: "char(36)", nullable: true, collation: "ascii_general_ci"),
                    company_code = table.Column<string>(type: "varchar(255)", nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    created_at = table.Column<DateTime>(type: "datetime(6)", nullable: false),
                    is_withholding_subject = table.Column<bool>(type: "tinyint(1)", nullable: false),
                    partner_number = table.Column<string>(type: "varchar(255)", nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    withholding_tax_code = table.Column<string>(type: "longtext", nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    withholding_tax_type = table.Column<string>(type: "longtext", nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4")
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_business_partner_items", x => x.id);
                    table.ForeignKey(
                        name: "fk_business_partner_items_business_partners_business_partner_id",
                        column: x => x.business_partner_id,
                        principalTable: "business_partners",
                        principalColumn: "id");
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateIndex(
                name: "ix_business_partner_items_business_partner_id",
                table: "business_partner_items",
                column: "business_partner_id");

            migrationBuilder.CreateIndex(
                name: "ix_business_partner_items_partner_number_company_code",
                table: "business_partner_items",
                columns: new[] { "partner_number", "company_code" });
        }
    }
}