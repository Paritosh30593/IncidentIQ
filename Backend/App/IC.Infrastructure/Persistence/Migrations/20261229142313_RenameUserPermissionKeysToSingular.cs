using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace IC.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class RenameUserPermissionKeysToSingular : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                schema: "rbac",
                table: "Feature",
                keyColumn: "Id",
                keyValue: 1,
                column: "Name",
                value: "User");

            migrationBuilder.UpdateData(
                schema: "rbac",
                table: "Permission",
                keyColumn: "Id",
                keyValue: 1,
                column: "Key",
                value: "user:view");

            migrationBuilder.UpdateData(
                schema: "rbac",
                table: "Permission",
                keyColumn: "Id",
                keyValue: 2,
                column: "Key",
                value: "user:create");

            migrationBuilder.UpdateData(
                schema: "rbac",
                table: "Permission",
                keyColumn: "Id",
                keyValue: 3,
                column: "Key",
                value: "user:update");

            migrationBuilder.UpdateData(
                schema: "rbac",
                table: "Permission",
                keyColumn: "Id",
                keyValue: 4,
                column: "Key",
                value: "user:delete");

            migrationBuilder.UpdateData(
                schema: "rbac",
                table: "Permission",
                keyColumn: "Id",
                keyValue: 5,
                column: "Key",
                value: "user:manage-roles");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                schema: "rbac",
                table: "Feature",
                keyColumn: "Id",
                keyValue: 1,
                column: "Name",
                value: "UserManagement");

            migrationBuilder.UpdateData(
                schema: "rbac",
                table: "Permission",
                keyColumn: "Id",
                keyValue: 1,
                column: "Key",
                value: "users:view");

            migrationBuilder.UpdateData(
                schema: "rbac",
                table: "Permission",
                keyColumn: "Id",
                keyValue: 2,
                column: "Key",
                value: "users:create");

            migrationBuilder.UpdateData(
                schema: "rbac",
                table: "Permission",
                keyColumn: "Id",
                keyValue: 3,
                column: "Key",
                value: "users:update");

            migrationBuilder.UpdateData(
                schema: "rbac",
                table: "Permission",
                keyColumn: "Id",
                keyValue: 4,
                column: "Key",
                value: "users:delete");

            migrationBuilder.UpdateData(
                schema: "rbac",
                table: "Permission",
                keyColumn: "Id",
                keyValue: 5,
                column: "Key",
                value: "users:manage-roles");
        }
    }
}
