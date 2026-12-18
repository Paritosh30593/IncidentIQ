using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace IC.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class SeedRoles : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                schema: "rbac",
                table: "Role",
                columns: new[] { "Id", "CreatedAt", "Description", "IsSystem", "Name" },
                values: new object[,]
                {
                    { 1, new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Utc), "Full system access, including feature and role-permission management.", true, "SuperAdmin" },
                    { 2, new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Utc), "Full access to day-to-day administration, excluding feature and role-permission management.", true, "Admin" },
                    { 3, new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Utc), "Manages incidents and reports within their team.", false, "Manager" },
                    { 4, new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Utc), "Handles day-to-day incident work: view, create, and update incidents.", false, "Agent" },
                    { 5, new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Utc), "View-only access to incidents and reports. Default role for new users.", false, "Viewer" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                schema: "rbac",
                table: "Role",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                schema: "rbac",
                table: "Role",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                schema: "rbac",
                table: "Role",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                schema: "rbac",
                table: "Role",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                schema: "rbac",
                table: "Role",
                keyColumn: "Id",
                keyValue: 5);
        }
    }
}
