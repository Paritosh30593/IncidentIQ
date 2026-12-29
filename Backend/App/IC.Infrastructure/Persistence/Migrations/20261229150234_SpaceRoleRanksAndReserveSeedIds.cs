using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace IC.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class SpaceRoleRanksAndReserveSeedIds : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                schema: "rbac",
                table: "Role",
                keyColumn: "Id",
                keyValue: 1,
                column: "Rank",
                value: 10);

            migrationBuilder.UpdateData(
                schema: "rbac",
                table: "Role",
                keyColumn: "Id",
                keyValue: 2,
                column: "Rank",
                value: 20);

            migrationBuilder.UpdateData(
                schema: "rbac",
                table: "Role",
                keyColumn: "Id",
                keyValue: 3,
                column: "Rank",
                value: 30);

            migrationBuilder.UpdateData(
                schema: "rbac",
                table: "Role",
                keyColumn: "Id",
                keyValue: 4,
                column: "Rank",
                value: 40);

            migrationBuilder.UpdateData(
                schema: "rbac",
                table: "Role",
                keyColumn: "Id",
                keyValue: 5,
                column: "Rank",
                value: 50);

            // Ids below 1000 are reserved for seed data, so rows created at runtime cannot collide with
            // roles or features seeded by later migrations. The next generated id is 1000.
            migrationBuilder.Sql("DBCC CHECKIDENT ('rbac.Role', RESEED, 999);");
            migrationBuilder.Sql("DBCC CHECKIDENT ('rbac.Feature', RESEED, 999);");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            // The identity reseed is deliberately not reverted: lowering it could collide with runtime rows.
            migrationBuilder.UpdateData(
                schema: "rbac",
                table: "Role",
                keyColumn: "Id",
                keyValue: 1,
                column: "Rank",
                value: 1);

            migrationBuilder.UpdateData(
                schema: "rbac",
                table: "Role",
                keyColumn: "Id",
                keyValue: 2,
                column: "Rank",
                value: 2);

            migrationBuilder.UpdateData(
                schema: "rbac",
                table: "Role",
                keyColumn: "Id",
                keyValue: 3,
                column: "Rank",
                value: 3);

            migrationBuilder.UpdateData(
                schema: "rbac",
                table: "Role",
                keyColumn: "Id",
                keyValue: 4,
                column: "Rank",
                value: 4);

            migrationBuilder.UpdateData(
                schema: "rbac",
                table: "Role",
                keyColumn: "Id",
                keyValue: 5,
                column: "Rank",
                value: 5);
        }
    }
}
