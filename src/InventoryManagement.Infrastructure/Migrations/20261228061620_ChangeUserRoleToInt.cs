using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace InventoryManagement.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class ChangeUserRoleToInt : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("UPDATE [User] SET [Role] = CASE [Role] WHEN 'Viewer' THEN '0' WHEN 'Sales' THEN '1' WHEN 'WarehouseStaff' THEN '2' WHEN 'InventoryManager' THEN '3' WHEN 'Admin' THEN '4' END");

            migrationBuilder.AlterColumn<int>(
                name: "Role",
                table: "User",
                type: "int",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(30)",
                oldMaxLength: 30,
                oldDefaultValue: "Viewer");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "Role",
                table: "User",
                type: "nvarchar(30)",
                maxLength: 30,
                nullable: false,
                defaultValue: "Viewer",
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.Sql("UPDATE [User] SET [Role] = CASE [Role] WHEN '0' THEN 'Viewer' WHEN '1' THEN 'Sales' WHEN '2' THEN 'WarehouseStaff' WHEN '3' THEN 'InventoryManager' WHEN '4' THEN 'Admin' END");
        }
    }
}
