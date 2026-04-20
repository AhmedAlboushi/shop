using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Shop.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class SeedCompanyTypes : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "CompanyTypes",
                columns: new[] { "CompanyTypeId", "CompanyTypeName" },
                values: new object[,]
                {
                    { 1, "Restaurant" },
                    { 2, "Fast Food" },
                    { 3, "Café" },
                    { 4, "Bakery" },
                    { 5, "Dessert / Sweets" },
                    { 6, "Catering" },
                    { 7, "Grocery / Supermarket" },
                    { 8, "Food Delivery" },
                    { 9, "Water / Beverages" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "CompanyTypes",
                keyColumn: "CompanyTypeId",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "CompanyTypes",
                keyColumn: "CompanyTypeId",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "CompanyTypes",
                keyColumn: "CompanyTypeId",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "CompanyTypes",
                keyColumn: "CompanyTypeId",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "CompanyTypes",
                keyColumn: "CompanyTypeId",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "CompanyTypes",
                keyColumn: "CompanyTypeId",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "CompanyTypes",
                keyColumn: "CompanyTypeId",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "CompanyTypes",
                keyColumn: "CompanyTypeId",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "CompanyTypes",
                keyColumn: "CompanyTypeId",
                keyValue: 9);
        }
    }
}
