using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace MvcMovie.Migrations
{
    /// <inheritdoc />
    public partial class AddTenantToRegister : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Users",
                columns: new[] { "Id", "Email", "FullName", "Password", "PhoneNumber", "Role", "Tenant" },
                values: new object[,]
                {
                    { 1, "alice@natwest.com", "Alice Customer", "password", "07111111111", "Customer", "NatWest" },
                    { 2, "bob@natwest.com", "Bob Helpdesk", "password", null, "HelpDeskAgent", "NatWest" },
                    { 3, "charlie@natwest.com", "Charlie Support", "password", null, "Support", "NatWest" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 3);
        }
    }
}
