using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace IC.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddRoleRank : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "Rank",
                schema: "rbac",
                table: "Role",
                type: "int",
                nullable: false,
                defaultValue: 0);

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

            migrationBuilder.CreateIndex(
                name: "IDX_Role_Rank",
                schema: "rbac",
                table: "Role",
                column: "Rank");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IDX_Role_Rank",
                schema: "rbac",
                table: "Role");

            migrationBuilder.DropColumn(
                name: "Rank",
                schema: "rbac",
                table: "Role");
        }
    }
}
