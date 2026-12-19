using BarberFlow.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BarberFlow.Infrastructure.Migrations;

[DbContext(typeof(BarberFlowDbContext))]
[Migration("20261219050000_AddAuthenticationCredentialCleanupIndexes")]
public partial class AddAuthenticationCredentialCleanupIndexes : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateIndex(
            name: "IX_OtpCodes_ExpiresAt",
            table: "OtpCodes",
            column: "ExpiresAt");

        migrationBuilder.CreateIndex(
            name: "IX_RefreshTokens_ExpiresAt",
            table: "RefreshTokens",
            column: "ExpiresAt");
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropIndex(
            name: "IX_OtpCodes_ExpiresAt",
            table: "OtpCodes");

        migrationBuilder.DropIndex(
            name: "IX_RefreshTokens_ExpiresAt",
            table: "RefreshTokens");
    }
}
