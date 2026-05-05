using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace IPS.DomainEntities.Migrations
{
    public partial class AddPackageSearchQuota : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "PackageSearchQuota",
                columns: table => new
                {
                    PackageId = table.Column<int>(type: "int", nullable: false),
                    LimitPerDay = table.Column<int>(type: "int", nullable: true),
                    PeriodDays = table.Column<int>(type: "int", nullable: true),
                    ExpiresAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false, defaultValue: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PackageSearchQuota", x => x.PackageId);
                    table.ForeignKey(
                        name: "FK_PackageSearchQuota_Packages",
                        column: x => x.PackageId,
                        principalTable: "Packages",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_PackageSearchQuota_ExpiresAt",
                table: "PackageSearchQuota",
                column: "ExpiresAt");

            migrationBuilder.CreateIndex(
                name: "IX_PackageSearchQuota_IsActive",
                table: "PackageSearchQuota",
                column: "IsActive");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "PackageSearchQuota");
        }
    }
}
