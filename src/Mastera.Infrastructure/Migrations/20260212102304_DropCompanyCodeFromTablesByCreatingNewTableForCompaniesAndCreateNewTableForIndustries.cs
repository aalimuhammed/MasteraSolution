using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Mastera.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class DropCompanyCodeFromTablesByCreatingNewTableForCompaniesAndCreateNewTableForIndustries : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "ix_business_partners_partner_number_company_code",
                table: "business_partners");

            migrationBuilder.DropIndex(
                name: "ix_business_partner_identifications_partner_number_company_code",
                table: "business_partner_identifications");

            migrationBuilder.DropColumn(
                name: "company_code",
                table: "business_partners");

            migrationBuilder.DropColumn(
                name: "company_code",
                table: "business_partner_identifications");

            migrationBuilder.CreateTable(
                name: "business_partner_companies",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "char(36)", nullable: false, collation: "ascii_general_ci"),
                    partner_number = table.Column<string>(type: "longtext", nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    company_code = table.Column<string>(type: "longtext", nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    business_partner_id = table.Column<Guid>(type: "char(36)", nullable: true, collation: "ascii_general_ci"),
                    created_at = table.Column<DateTime>(type: "datetime(6)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_business_partner_companies", x => x.id);
                    table.ForeignKey(
                        name: "fk_business_partner_companies_business_partners_business_partne",
                        column: x => x.business_partner_id,
                        principalTable: "business_partners",
                        principalColumn: "id");
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "business_partner_industries",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "char(36)", nullable: false, collation: "ascii_general_ci"),
                    partner_number = table.Column<string>(type: "longtext", nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    industry = table.Column<string>(type: "longtext", nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    business_partner_id = table.Column<Guid>(type: "char(36)", nullable: true, collation: "ascii_general_ci"),
                    created_at = table.Column<DateTime>(type: "datetime(6)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_business_partner_industries", x => x.id);
                    table.ForeignKey(
                        name: "fk_business_partner_industries_business_partners_business_partn",
                        column: x => x.business_partner_id,
                        principalTable: "business_partners",
                        principalColumn: "id");
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateIndex(
                name: "ix_business_partners_partner_number",
                table: "business_partners",
                column: "partner_number",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_business_partner_identifications_partner_number",
                table: "business_partner_identifications",
                column: "partner_number");

            migrationBuilder.CreateIndex(
                name: "ix_business_partner_companies_business_partner_id",
                table: "business_partner_companies",
                column: "business_partner_id");

            migrationBuilder.CreateIndex(
                name: "ix_business_partner_industries_business_partner_id",
                table: "business_partner_industries",
                column: "business_partner_id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "business_partner_companies");

            migrationBuilder.DropTable(
                name: "business_partner_industries");

            migrationBuilder.DropIndex(
                name: "ix_business_partners_partner_number",
                table: "business_partners");

            migrationBuilder.DropIndex(
                name: "ix_business_partner_identifications_partner_number",
                table: "business_partner_identifications");

            migrationBuilder.AddColumn<string>(
                name: "company_code",
                table: "business_partners",
                type: "varchar(255)",
                nullable: false,
                defaultValue: "")
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AddColumn<string>(
                name: "company_code",
                table: "business_partner_identifications",
                type: "varchar(255)",
                nullable: false,
                defaultValue: "")
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateIndex(
                name: "ix_business_partners_partner_number_company_code",
                table: "business_partners",
                columns: new[] { "partner_number", "company_code" });

            migrationBuilder.CreateIndex(
                name: "ix_business_partner_identifications_partner_number_company_code",
                table: "business_partner_identifications",
                columns: new[] { "partner_number", "company_code" });
        }
    }
}
