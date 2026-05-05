using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace IPS.DAL.Migrations
{
    /// <inheritdoc />
    public partial class FixLoginLogsIdIdentity : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Drop existing PK if exists
            migrationBuilder.Sql(@"
                IF OBJECT_ID('PK_LoginLogs', 'PK') IS NOT NULL
                    ALTER TABLE [LoginLogs] DROP CONSTRAINT [PK_LoginLogs];
            ");

            // Drop ID column and recreate with IDENTITY
            migrationBuilder.Sql(@"
                IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('[LoginLogs]') AND name = 'ID')
                BEGIN
                    ALTER TABLE [LoginLogs] DROP COLUMN [ID];
                END
            ");

            // Add ID column with IDENTITY
            migrationBuilder.AddColumn<long>(
                name: "ID",
                table: "LoginLogs",
                type: "bigint",
                nullable: false,
                defaultValue: 0L)
                .Annotation("SqlServer:Identity", "1, 1");

            // Create PK
            migrationBuilder.AddPrimaryKey(
                name: "PK_LoginLogs",
                table: "LoginLogs",
                column: "ID");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropPrimaryKey(
                name: "PK_LoginLogs",
                table: "LoginLogs");

            migrationBuilder.DropColumn(
                name: "ID",
                table: "LoginLogs");

            migrationBuilder.AddColumn<long>(
                name: "ID",
                table: "LoginLogs",
                type: "bigint",
                nullable: false);
        }
    }
}
