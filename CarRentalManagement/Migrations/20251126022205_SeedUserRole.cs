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
            migrationBuilder.InsertData(
                table: "AspNetRoles",
                columns: new[] { "Id", "ConcurrencyStamp", "Name", "NormalizedName" },
                values: new object[,]
                {
                    { "ad2bcf0c-20db-474f-8407-5a6b159518ba", null, "Administrator", "ADMINISTRATOR" },
                    { "bd2bcf0c-20db-474f-8407-5a6b159518bb", null, "User", "USER" }
                });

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

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "ad2bcf0c-20db-474f-8407-5a6b159518ba");

            migrationBuilder.DeleteData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "bd2bcf0c-20db-474f-8407-5a6b159518bb");

            migrationBuilder.UpdateData(
                table: "Colour",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "DateCreated", "DateUpdated" },
                values: new object[] { new DateTime(2025, 11, 26, 10, 20, 49, 558, DateTimeKind.Local).AddTicks(9273), new DateTime(2025, 11, 26, 10, 20, 49, 558, DateTimeKind.Local).AddTicks(9287) });

            migrationBuilder.UpdateData(
                table: "Colour",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "DateCreated", "DateUpdated" },
                values: new object[] { new DateTime(2025, 11, 26, 10, 20, 49, 558, DateTimeKind.Local).AddTicks(9289), new DateTime(2025, 11, 26, 10, 20, 49, 558, DateTimeKind.Local).AddTicks(9289) });

            migrationBuilder.UpdateData(
                table: "Make",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "DateCreated", "DateUpdated" },
                values: new object[] { new DateTime(2025, 11, 26, 10, 20, 49, 558, DateTimeKind.Local).AddTicks(9416), new DateTime(2025, 11, 26, 10, 20, 49, 558, DateTimeKind.Local).AddTicks(9416) });

            migrationBuilder.UpdateData(
                table: "Make",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "DateCreated", "DateUpdated" },
                values: new object[] { new DateTime(2025, 11, 26, 10, 20, 49, 558, DateTimeKind.Local).AddTicks(9418), new DateTime(2025, 11, 26, 10, 20, 49, 558, DateTimeKind.Local).AddTicks(9418) });

            migrationBuilder.UpdateData(
                table: "Model",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "DateCreated", "DateUpdated" },
                values: new object[] { new DateTime(2025, 11, 26, 10, 20, 49, 558, DateTimeKind.Local).AddTicks(9474), new DateTime(2025, 11, 26, 10, 20, 49, 558, DateTimeKind.Local).AddTicks(9475) });

            migrationBuilder.UpdateData(
                table: "Model",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "DateCreated", "DateUpdated" },
                values: new object[] { new DateTime(2025, 11, 26, 10, 20, 49, 558, DateTimeKind.Local).AddTicks(9476), new DateTime(2025, 11, 26, 10, 20, 49, 558, DateTimeKind.Local).AddTicks(9476) });

            migrationBuilder.UpdateData(
                table: "Model",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "DateCreated", "DateUpdated" },
                values: new object[] { new DateTime(2025, 11, 26, 10, 20, 49, 558, DateTimeKind.Local).AddTicks(9477), new DateTime(2025, 11, 26, 10, 20, 49, 558, DateTimeKind.Local).AddTicks(9478) });

            migrationBuilder.UpdateData(
                table: "Model",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "DateCreated", "DateUpdated" },
                values: new object[] { new DateTime(2025, 11, 26, 10, 20, 49, 558, DateTimeKind.Local).AddTicks(9479), new DateTime(2025, 11, 26, 10, 20, 49, 558, DateTimeKind.Local).AddTicks(9479) });
        }
    }
}
