using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace CarRentalManagement.Migrations
{
    /// <inheritdoc />
    public partial class SeedData : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Colour",
                columns: new[] { "Id", "CreatedBy", "DataCreated", "DataUpdated", "Name", "UpdatedBy" },
                values: new object[,]
                {
                    { 1, "System", new DateTime(2025, 11, 6, 9, 42, 5, 327, DateTimeKind.Local).AddTicks(3755), new DateTime(2025, 11, 6, 9, 42, 5, 327, DateTimeKind.Local).AddTicks(3776), "Black", "System" },
                    { 2, "System", new DateTime(2025, 11, 6, 9, 42, 5, 327, DateTimeKind.Local).AddTicks(3781), new DateTime(2025, 11, 6, 9, 42, 5, 327, DateTimeKind.Local).AddTicks(3782), "Blue", "System" }
                });

            migrationBuilder.InsertData(
                table: "Make",
                columns: new[] { "Id", "CreatedBy", "DataCreated", "DataUpdated", "Name", "UpdatedBy" },
                values: new object[,]
                {
                    { 1, "System", new DateTime(2025, 11, 6, 9, 42, 5, 327, DateTimeKind.Local).AddTicks(4155), new DateTime(2025, 11, 6, 9, 42, 5, 327, DateTimeKind.Local).AddTicks(4157), "BMW", "System" },
                    { 2, "System", new DateTime(2025, 11, 6, 9, 42, 5, 327, DateTimeKind.Local).AddTicks(4160), new DateTime(2025, 11, 6, 9, 42, 5, 327, DateTimeKind.Local).AddTicks(4161), "Toyota", "System" }
                });

            migrationBuilder.InsertData(
                table: "Model",
                columns: new[] { "Id", "CreatedBy", "DataCreated", "DataUpdated", "Name", "UpdatedBy" },
                values: new object[,]
                {
                    { 1, "System", new DateTime(2025, 11, 6, 9, 42, 5, 327, DateTimeKind.Local).AddTicks(4347), new DateTime(2025, 11, 6, 9, 42, 5, 327, DateTimeKind.Local).AddTicks(4348), "i4", "System" },
                    { 2, "System", new DateTime(2025, 11, 6, 9, 42, 5, 327, DateTimeKind.Local).AddTicks(4350), new DateTime(2025, 11, 6, 9, 42, 5, 327, DateTimeKind.Local).AddTicks(4351), "X5", "System" },
                    { 3, "System", new DateTime(2025, 11, 6, 9, 42, 5, 327, DateTimeKind.Local).AddTicks(4353), new DateTime(2025, 11, 6, 9, 42, 5, 327, DateTimeKind.Local).AddTicks(4354), "Prius", "System" },
                    { 4, "System", new DateTime(2025, 11, 6, 9, 42, 5, 327, DateTimeKind.Local).AddTicks(4356), new DateTime(2025, 11, 6, 9, 42, 5, 327, DateTimeKind.Local).AddTicks(4357), "C-HR", "System" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Colour",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Colour",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Make",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Make",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Model",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Model",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Model",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Model",
                keyColumn: "Id",
                keyValue: 4);
        }
    }
}
