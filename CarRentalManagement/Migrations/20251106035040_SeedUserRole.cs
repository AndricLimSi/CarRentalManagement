using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace CarRentalManagement.Migrations
{
    /// <inheritdoc />
    public partial class SeedUserRole : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "FirstName",
                table: "AspNetUsers",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "LastName",
                table: "AspNetUsers",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.InsertData(
                table: "AspNetRoles",
                columns: new[] { "Id", "ConcurrencyStamp", "Name", "NormalizedName" },
                values: new object[,]
                {
                    { "ad2bcf0c-20db-474f-8407-5a6b159518ba", null, "Administrator", "ADMINISTRATOR" },
                    { "bd2bcf0c-20db-474f-8407-5a6b159518bb", null, "User", "USER" }
                });

            migrationBuilder.InsertData(
                table: "AspNetUsers",
                columns: new[] { "Id", "AccessFailedCount", "ConcurrencyStamp", "Email", "EmailConfirmed", "FirstName", "LastName", "LockoutEnabled", "LockoutEnd", "NormalizedEmail", "NormalizedUserName", "PasswordHash", "PhoneNumber", "PhoneNumberConfirmed", "SecurityStamp", "TwoFactorEnabled", "UserName" },
                values: new object[] { "3781efa7-66dc-47f0-860f-e506d04102e4", 0, "3bee2ed6-b969-43de-84a5-3cf8d02c9cb4", "admin@localhost.com", true, "Admin", "User", false, null, "ADMIN@LOCALHOST.COM", "ADMIN@LOCALHOST.COM", "AQAAAAIAAYagAAAAEIY3F09yXM8gUKzmWUy6X38HUVFXUjwfxXCObfKw+qJ40DMYR+V4TRbs2SVw23ZdFw==", null, false, "53c1043f-e36d-4dd7-ab28-c2e50bf52f74", false, "admin@localhost.com" });

            migrationBuilder.UpdateData(
                table: "Colour",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "DataCreated", "DataUpdated" },
                values: new object[] { new DateTime(2025, 11, 6, 11, 50, 38, 116, DateTimeKind.Local).AddTicks(5954), new DateTime(2025, 11, 6, 11, 50, 38, 116, DateTimeKind.Local).AddTicks(5971) });

            migrationBuilder.UpdateData(
                table: "Colour",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "DataCreated", "DataUpdated" },
                values: new object[] { new DateTime(2025, 11, 6, 11, 50, 38, 116, DateTimeKind.Local).AddTicks(5976), new DateTime(2025, 11, 6, 11, 50, 38, 116, DateTimeKind.Local).AddTicks(5977) });

            migrationBuilder.UpdateData(
                table: "Make",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "DataCreated", "DataUpdated" },
                values: new object[] { new DateTime(2025, 11, 6, 11, 50, 38, 116, DateTimeKind.Local).AddTicks(6402), new DateTime(2025, 11, 6, 11, 50, 38, 116, DateTimeKind.Local).AddTicks(6403) });

            migrationBuilder.UpdateData(
                table: "Make",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "DataCreated", "DataUpdated" },
                values: new object[] { new DateTime(2025, 11, 6, 11, 50, 38, 116, DateTimeKind.Local).AddTicks(6406), new DateTime(2025, 11, 6, 11, 50, 38, 116, DateTimeKind.Local).AddTicks(6407) });

            migrationBuilder.UpdateData(
                table: "Model",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "DataCreated", "DataUpdated" },
                values: new object[] { new DateTime(2025, 11, 6, 11, 50, 38, 116, DateTimeKind.Local).AddTicks(6596), new DateTime(2025, 11, 6, 11, 50, 38, 116, DateTimeKind.Local).AddTicks(6597) });

            migrationBuilder.UpdateData(
                table: "Model",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "DataCreated", "DataUpdated" },
                values: new object[] { new DateTime(2025, 11, 6, 11, 50, 38, 116, DateTimeKind.Local).AddTicks(6599), new DateTime(2025, 11, 6, 11, 50, 38, 116, DateTimeKind.Local).AddTicks(6600) });

            migrationBuilder.UpdateData(
                table: "Model",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "DataCreated", "DataUpdated" },
                values: new object[] { new DateTime(2025, 11, 6, 11, 50, 38, 116, DateTimeKind.Local).AddTicks(6602), new DateTime(2025, 11, 6, 11, 50, 38, 116, DateTimeKind.Local).AddTicks(6603) });

            migrationBuilder.UpdateData(
                table: "Model",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "DataCreated", "DataUpdated" },
                values: new object[] { new DateTime(2025, 11, 6, 11, 50, 38, 116, DateTimeKind.Local).AddTicks(6606), new DateTime(2025, 11, 6, 11, 50, 38, 116, DateTimeKind.Local).AddTicks(6606) });

            migrationBuilder.InsertData(
                table: "AspNetUserRoles",
                columns: new[] { "RoleId", "UserId" },
                values: new object[] { "ad2bcf0c-20db-474f-8407-5a6b159518ba", "3781efa7-66dc-47f0-860f-e506d04102e4" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "bd2bcf0c-20db-474f-8407-5a6b159518bb");

            migrationBuilder.DeleteData(
                table: "AspNetUserRoles",
                keyColumns: new[] { "RoleId", "UserId" },
                keyValues: new object[] { "ad2bcf0c-20db-474f-8407-5a6b159518ba", "3781efa7-66dc-47f0-860f-e506d04102e4" });

            migrationBuilder.DeleteData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "ad2bcf0c-20db-474f-8407-5a6b159518ba");

            migrationBuilder.DeleteData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "3781efa7-66dc-47f0-860f-e506d04102e4");

            migrationBuilder.DropColumn(
                name: "FirstName",
                table: "AspNetUsers");

            migrationBuilder.DropColumn(
                name: "LastName",
                table: "AspNetUsers");

            migrationBuilder.UpdateData(
                table: "Colour",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "DataCreated", "DataUpdated" },
                values: new object[] { new DateTime(2025, 11, 6, 10, 31, 28, 951, DateTimeKind.Local).AddTicks(4580), new DateTime(2025, 11, 6, 10, 31, 28, 951, DateTimeKind.Local).AddTicks(4599) });

            migrationBuilder.UpdateData(
                table: "Colour",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "DataCreated", "DataUpdated" },
                values: new object[] { new DateTime(2025, 11, 6, 10, 31, 28, 951, DateTimeKind.Local).AddTicks(4603), new DateTime(2025, 11, 6, 10, 31, 28, 951, DateTimeKind.Local).AddTicks(4604) });

            migrationBuilder.UpdateData(
                table: "Make",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "DataCreated", "DataUpdated" },
                values: new object[] { new DateTime(2025, 11, 6, 10, 31, 28, 951, DateTimeKind.Local).AddTicks(5032), new DateTime(2025, 11, 6, 10, 31, 28, 951, DateTimeKind.Local).AddTicks(5033) });

            migrationBuilder.UpdateData(
                table: "Make",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "DataCreated", "DataUpdated" },
                values: new object[] { new DateTime(2025, 11, 6, 10, 31, 28, 951, DateTimeKind.Local).AddTicks(5036), new DateTime(2025, 11, 6, 10, 31, 28, 951, DateTimeKind.Local).AddTicks(5037) });

            migrationBuilder.UpdateData(
                table: "Model",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "DataCreated", "DataUpdated" },
                values: new object[] { new DateTime(2025, 11, 6, 10, 31, 28, 951, DateTimeKind.Local).AddTicks(5226), new DateTime(2025, 11, 6, 10, 31, 28, 951, DateTimeKind.Local).AddTicks(5227) });

            migrationBuilder.UpdateData(
                table: "Model",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "DataCreated", "DataUpdated" },
                values: new object[] { new DateTime(2025, 11, 6, 10, 31, 28, 951, DateTimeKind.Local).AddTicks(5230), new DateTime(2025, 11, 6, 10, 31, 28, 951, DateTimeKind.Local).AddTicks(5231) });

            migrationBuilder.UpdateData(
                table: "Model",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "DataCreated", "DataUpdated" },
                values: new object[] { new DateTime(2025, 11, 6, 10, 31, 28, 951, DateTimeKind.Local).AddTicks(5233), new DateTime(2025, 11, 6, 10, 31, 28, 951, DateTimeKind.Local).AddTicks(5234) });

            migrationBuilder.UpdateData(
                table: "Model",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "DataCreated", "DataUpdated" },
                values: new object[] { new DateTime(2025, 11, 6, 10, 31, 28, 951, DateTimeKind.Local).AddTicks(5236), new DateTime(2025, 11, 6, 10, 31, 28, 951, DateTimeKind.Local).AddTicks(5237) });
        }
    }
}
