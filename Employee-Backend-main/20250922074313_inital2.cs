using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EmployeeManagementSystem.Migrations
{
    /// <inheritdoc />
    public partial class inital2 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "RoleId",
                table: "Logins",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Logins_RoleId",
                table: "Logins",
                column: "RoleId");

            migrationBuilder.AddForeignKey(
                name: "FK_Logins_Roles_RoleId",
                table: "Logins",
                column: "RoleId",
                principalTable: "Roles",
                principalColumn: "RoleId",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Logins_Roles_RoleId",
                table: "Logins");

            migrationBuilder.DropIndex(
                name: "IX_Logins_RoleId",
                table: "Logins");

            migrationBuilder.DropColumn(
                name: "RoleId",
                table: "Logins");
        }
    }
}
