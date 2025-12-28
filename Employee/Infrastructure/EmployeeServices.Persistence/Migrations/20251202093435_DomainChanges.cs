using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EmployeeServices.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class DomainChanges : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "managerId",
                table: "Employees",
                newName: "ManagerId");

            migrationBuilder.RenameColumn(
                name: "Middlename",
                table: "Employees",
                newName: "MiddleName");

            migrationBuilder.RenameColumn(
                name: "Lastname",
                table: "Employees",
                newName: "LastName");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "MiddleName",
                table: "Employees",
                newName: "Middlename");

            migrationBuilder.RenameColumn(
                name: "ManagerId",
                table: "Employees",
                newName: "managerId");

            migrationBuilder.RenameColumn(
                name: "LastName",
                table: "Employees",
                newName: "Lastname");
        }
    }
}
