using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BarberFlow.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddUserHomeLocation : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "HomeLocationSearchId",
                table: "Users",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Users_HomeLocationSearchId",
                table: "Users",
                column: "HomeLocationSearchId");

            migrationBuilder.AddForeignKey(
                name: "FK_Users_LocationSearches_HomeLocationSearchId",
                table: "Users",
                column: "HomeLocationSearchId",
                principalTable: "LocationSearches",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Users_LocationSearches_HomeLocationSearchId",
                table: "Users");

            migrationBuilder.DropIndex(
                name: "IX_Users_HomeLocationSearchId",
                table: "Users");

            migrationBuilder.DropColumn(
                name: "HomeLocationSearchId",
                table: "Users");
        }
    }
}
