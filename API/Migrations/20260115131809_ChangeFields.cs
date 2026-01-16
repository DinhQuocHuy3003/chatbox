using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace API.Migrations
{
    /// <inheritdoc />
    public partial class ChangeFields : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "MachineName",
                table: "Users",
                newName: "UserName");

            migrationBuilder.RenameColumn(
                name: "IP",
                table: "Users",
                newName: "MAC");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "UserName",
                table: "Users",
                newName: "MachineName");

            migrationBuilder.RenameColumn(
                name: "MAC",
                table: "Users",
                newName: "IP");
        }
    }
}
