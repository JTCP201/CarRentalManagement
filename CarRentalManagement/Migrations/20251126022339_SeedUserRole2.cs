using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CarRentalManagement.Migrations
{
    /// <inheritdoc />
    public partial class SeedUserRole2 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "AspNetUsers",
                columns: new[] { "Id", "AccessFailedCount", "ConcurrencyStamp", "Email", "EmailConfirmed", "FirstName", "LastName", "LockoutEnabled", "LockoutEnd", "NormalizedEmail", "NormalizedUserName", "PasswordHash", "PhoneNumber", "PhoneNumberConfirmed", "SecurityStamp", "TwoFactorEnabled", "UserName" },
                values: new object[] { "3781efa7-66dc-47f0-860f-e506d04102e4", 0, "8591b239-cbdb-4fd0-aa53-35483b91b711", "admin@localhost.com", true, "Admin", "User", false, null, "ADMIN@LOCALHOST.COM", "ADMIN@LOCALHOST.COM", "AQAAAAIAAYagAAAAENYYUSzj4GmA+/L41YcI+UiHJMEmmoBeYBZwtW+P1dSRSTwMbAwYuiotL5IwC6hwiw==", null, false, "b0384267-96a3-4381-8d7d-79c497a507e8", false, "admin@localhost.com" });

            migrationBuilder.UpdateData(
                table: "Colour",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "DateCreated", "DateUpdated" },
                values: new object[] { new DateTime(2025, 11, 26, 10, 23, 38, 977, DateTimeKind.Local).AddTicks(5769), new DateTime(2025, 11, 26, 10, 23, 38, 977, DateTimeKind.Local).AddTicks(5783) });

            migrationBuilder.UpdateData(
                table: "Colour",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "DateCreated", "DateUpdated" },
                values: new object[] { new DateTime(2025, 11, 26, 10, 23, 38, 977, DateTimeKind.Local).AddTicks(5785), new DateTime(2025, 11, 26, 10, 23, 38, 977, DateTimeKind.Local).AddTicks(5785) });

            migrationBuilder.UpdateData(
                table: "Make",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "DateCreated", "DateUpdated" },
                values: new object[] { new DateTime(2025, 11, 26, 10, 23, 38, 977, DateTimeKind.Local).AddTicks(5914), new DateTime(2025, 11, 26, 10, 23, 38, 977, DateTimeKind.Local).AddTicks(5916) });

            migrationBuilder.UpdateData(
                table: "Make",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "DateCreated", "DateUpdated" },
                values: new object[] { new DateTime(2025, 11, 26, 10, 23, 38, 977, DateTimeKind.Local).AddTicks(5918), new DateTime(2025, 11, 26, 10, 23, 38, 977, DateTimeKind.Local).AddTicks(5919) });

            migrationBuilder.UpdateData(
                table: "Model",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "DateCreated", "DateUpdated" },
                values: new object[] { new DateTime(2025, 11, 26, 10, 23, 38, 977, DateTimeKind.Local).AddTicks(5969), new DateTime(2025, 11, 26, 10, 23, 38, 977, DateTimeKind.Local).AddTicks(5970) });

            migrationBuilder.UpdateData(
                table: "Model",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "DateCreated", "DateUpdated" },
                values: new object[] { new DateTime(2025, 11, 26, 10, 23, 38, 977, DateTimeKind.Local).AddTicks(5971), new DateTime(2025, 11, 26, 10, 23, 38, 977, DateTimeKind.Local).AddTicks(5971) });

            migrationBuilder.UpdateData(
                table: "Model",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "DateCreated", "DateUpdated" },
                values: new object[] { new DateTime(2025, 11, 26, 10, 23, 38, 977, DateTimeKind.Local).AddTicks(5972), new DateTime(2025, 11, 26, 10, 23, 38, 977, DateTimeKind.Local).AddTicks(5973) });

            migrationBuilder.UpdateData(
                table: "Model",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "DateCreated", "DateUpdated" },
                values: new object[] { new DateTime(2025, 11, 26, 10, 23, 38, 977, DateTimeKind.Local).AddTicks(5974), new DateTime(2025, 11, 26, 10, 23, 38, 977, DateTimeKind.Local).AddTicks(5974) });

            migrationBuilder.InsertData(
                table: "AspNetUserRoles",
                columns: new[] { "RoleId", "UserId" },
                values: new object[] { "ad2bcf0c-20db-474f-8407-5a6b159518ba", "3781efa7-66dc-47f0-860f-e506d04102e4" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "AspNetUserRoles",
                keyColumns: new[] { "RoleId", "UserId" },
                keyValues: new object[] { "ad2bcf0c-20db-474f-8407-5a6b159518ba", "3781efa7-66dc-47f0-860f-e506d04102e4" });

            migrationBuilder.DeleteData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "3781efa7-66dc-47f0-860f-e506d04102e4");

            migrationBuilder.UpdateData(
                table: "Colour",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "DateCreated", "DateUpdated" },
                values: new object[] { new DateTime(2025, 11, 26, 10, 22, 5, 272, DateTimeKind.Local).AddTicks(3276), new DateTime(2025, 11, 26, 10, 22, 5, 272, DateTimeKind.Local).AddTicks(3288) });

            migrationBuilder.UpdateData(
                table: "Colour",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "DateCreated", "DateUpdated" },
                values: new object[] { new DateTime(2025, 11, 26, 10, 22, 5, 272, DateTimeKind.Local).AddTicks(3289), new DateTime(2025, 11, 26, 10, 22, 5, 272, DateTimeKind.Local).AddTicks(3290) });

            migrationBuilder.UpdateData(
                table: "Make",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "DateCreated", "DateUpdated" },
                values: new object[] { new DateTime(2025, 11, 26, 10, 22, 5, 272, DateTimeKind.Local).AddTicks(3410), new DateTime(2025, 11, 26, 10, 22, 5, 272, DateTimeKind.Local).AddTicks(3411) });

            migrationBuilder.UpdateData(
                table: "Make",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "DateCreated", "DateUpdated" },
                values: new object[] { new DateTime(2025, 11, 26, 10, 22, 5, 272, DateTimeKind.Local).AddTicks(3412), new DateTime(2025, 11, 26, 10, 22, 5, 272, DateTimeKind.Local).AddTicks(3412) });

            migrationBuilder.UpdateData(
                table: "Model",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "DateCreated", "DateUpdated" },
                values: new object[] { new DateTime(2025, 11, 26, 10, 22, 5, 272, DateTimeKind.Local).AddTicks(3590), new DateTime(2025, 11, 26, 10, 22, 5, 272, DateTimeKind.Local).AddTicks(3591) });

            migrationBuilder.UpdateData(
                table: "Model",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "DateCreated", "DateUpdated" },
                values: new object[] { new DateTime(2025, 11, 26, 10, 22, 5, 272, DateTimeKind.Local).AddTicks(3592), new DateTime(2025, 11, 26, 10, 22, 5, 272, DateTimeKind.Local).AddTicks(3592) });

            migrationBuilder.UpdateData(
                table: "Model",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "DateCreated", "DateUpdated" },
                values: new object[] { new DateTime(2025, 11, 26, 10, 22, 5, 272, DateTimeKind.Local).AddTicks(3593), new DateTime(2025, 11, 26, 10, 22, 5, 272, DateTimeKind.Local).AddTicks(3594) });

            migrationBuilder.UpdateData(
                table: "Model",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "DateCreated", "DateUpdated" },
                values: new object[] { new DateTime(2025, 11, 26, 10, 22, 5, 272, DateTimeKind.Local).AddTicks(3595), new DateTime(2025, 11, 26, 10, 22, 5, 272, DateTimeKind.Local).AddTicks(3595) });
        }
    }
}
