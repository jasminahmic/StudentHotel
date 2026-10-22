using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace StudentHotel.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AppRoles : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IsEmployee",
                table: "Users");

            migrationBuilder.RenameColumn(
                name: "IsManager",
                table: "Users",
                newName: "IsStudent");

            migrationBuilder.AddColumn<bool>(
                name: "IsKitchenStaff",
                table: "Users",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IsReceptionist",
                table: "Users",
                type: "bit",
                nullable: false,
                defaultValue: false);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IsKitchenStaff",
                table: "Users");

            migrationBuilder.DropColumn(
                name: "IsReceptionist",
                table: "Users");

            migrationBuilder.RenameColumn(
                name: "IsStudent",
                table: "Users",
                newName: "IsManager");

            migrationBuilder.AddColumn<bool>(
                name: "IsEmployee",
                table: "Users",
                type: "bit",
                nullable: false,
                defaultValue: true);
        }
    }
}
