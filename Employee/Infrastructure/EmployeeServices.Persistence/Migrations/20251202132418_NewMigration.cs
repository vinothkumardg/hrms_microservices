using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EmployeeServices.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class NewMigration : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_AssetCardDetails_Employees_EmployeeId",
                table: "AssetCardDetails");

            migrationBuilder.DropForeignKey(
                name: "FK_AssetMaster_Employees_EmployeeDetailsEmployeeId",
                table: "AssetMaster");

            migrationBuilder.DropForeignKey(
                name: "FK_BankDetails_Employees_EmployeeId",
                table: "BankDetails");

            migrationBuilder.DropForeignKey(
                name: "FK_FamilyDetails_Employees_EmployeeId",
                table: "FamilyDetails");

            migrationBuilder.DropForeignKey(
                name: "FK_PassportDetails_Employees_EmployeeId",
                table: "PassportDetails");

            migrationBuilder.DropForeignKey(
                name: "FK_VisaDetails_Employees_EmployeeId",
                table: "VisaDetails");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Employees",
                table: "Employees");

            migrationBuilder.RenameTable(
                name: "Employees",
                newName: "EmployeeDetails");

            migrationBuilder.AddPrimaryKey(
                name: "PK_EmployeeDetails",
                table: "EmployeeDetails",
                column: "EmployeeId");

            migrationBuilder.AddForeignKey(
                name: "FK_AssetCardDetails_EmployeeDetails_EmployeeId",
                table: "AssetCardDetails",
                column: "EmployeeId",
                principalTable: "EmployeeDetails",
                principalColumn: "EmployeeId",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_AssetMaster_EmployeeDetails_EmployeeDetailsEmployeeId",
                table: "AssetMaster",
                column: "EmployeeDetailsEmployeeId",
                principalTable: "EmployeeDetails",
                principalColumn: "EmployeeId");

            migrationBuilder.AddForeignKey(
                name: "FK_BankDetails_EmployeeDetails_EmployeeId",
                table: "BankDetails",
                column: "EmployeeId",
                principalTable: "EmployeeDetails",
                principalColumn: "EmployeeId",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_FamilyDetails_EmployeeDetails_EmployeeId",
                table: "FamilyDetails",
                column: "EmployeeId",
                principalTable: "EmployeeDetails",
                principalColumn: "EmployeeId",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_PassportDetails_EmployeeDetails_EmployeeId",
                table: "PassportDetails",
                column: "EmployeeId",
                principalTable: "EmployeeDetails",
                principalColumn: "EmployeeId",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_VisaDetails_EmployeeDetails_EmployeeId",
                table: "VisaDetails",
                column: "EmployeeId",
                principalTable: "EmployeeDetails",
                principalColumn: "EmployeeId",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_AssetCardDetails_EmployeeDetails_EmployeeId",
                table: "AssetCardDetails");

            migrationBuilder.DropForeignKey(
                name: "FK_AssetMaster_EmployeeDetails_EmployeeDetailsEmployeeId",
                table: "AssetMaster");

            migrationBuilder.DropForeignKey(
                name: "FK_BankDetails_EmployeeDetails_EmployeeId",
                table: "BankDetails");

            migrationBuilder.DropForeignKey(
                name: "FK_FamilyDetails_EmployeeDetails_EmployeeId",
                table: "FamilyDetails");

            migrationBuilder.DropForeignKey(
                name: "FK_PassportDetails_EmployeeDetails_EmployeeId",
                table: "PassportDetails");

            migrationBuilder.DropForeignKey(
                name: "FK_VisaDetails_EmployeeDetails_EmployeeId",
                table: "VisaDetails");

            migrationBuilder.DropPrimaryKey(
                name: "PK_EmployeeDetails",
                table: "EmployeeDetails");

            migrationBuilder.RenameTable(
                name: "EmployeeDetails",
                newName: "Employees");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Employees",
                table: "Employees",
                column: "EmployeeId");

            migrationBuilder.AddForeignKey(
                name: "FK_AssetCardDetails_Employees_EmployeeId",
                table: "AssetCardDetails",
                column: "EmployeeId",
                principalTable: "Employees",
                principalColumn: "EmployeeId",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_AssetMaster_Employees_EmployeeDetailsEmployeeId",
                table: "AssetMaster",
                column: "EmployeeDetailsEmployeeId",
                principalTable: "Employees",
                principalColumn: "EmployeeId");

            migrationBuilder.AddForeignKey(
                name: "FK_BankDetails_Employees_EmployeeId",
                table: "BankDetails",
                column: "EmployeeId",
                principalTable: "Employees",
                principalColumn: "EmployeeId",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_FamilyDetails_Employees_EmployeeId",
                table: "FamilyDetails",
                column: "EmployeeId",
                principalTable: "Employees",
                principalColumn: "EmployeeId",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_PassportDetails_Employees_EmployeeId",
                table: "PassportDetails",
                column: "EmployeeId",
                principalTable: "Employees",
                principalColumn: "EmployeeId",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_VisaDetails_Employees_EmployeeId",
                table: "VisaDetails",
                column: "EmployeeId",
                principalTable: "Employees",
                principalColumn: "EmployeeId",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
