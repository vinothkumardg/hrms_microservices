using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EmployeeServices.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class addfks : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "EmployeeDetailsEmployeeId",
                table: "AssetMaster",
                type: "uuid",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_VisaDetails_EmployeeId",
                table: "VisaDetails",
                column: "EmployeeId");

            migrationBuilder.CreateIndex(
                name: "IX_VisaDetails_PassportDetailsId",
                table: "VisaDetails",
                column: "PassportDetailsId");

            migrationBuilder.CreateIndex(
                name: "IX_PassportDetails_EmployeeId",
                table: "PassportDetails",
                column: "EmployeeId");

            migrationBuilder.CreateIndex(
                name: "IX_FamilyDetails_EmployeeId",
                table: "FamilyDetails",
                column: "EmployeeId");

            migrationBuilder.CreateIndex(
                name: "IX_BankDetails_EmployeeId",
                table: "BankDetails",
                column: "EmployeeId");

            migrationBuilder.CreateIndex(
                name: "IX_AssetMaster_AssetTypesId",
                table: "AssetMaster",
                column: "AssetTypesId");

            migrationBuilder.CreateIndex(
                name: "IX_AssetMaster_EmployeeDetailsEmployeeId",
                table: "AssetMaster",
                column: "EmployeeDetailsEmployeeId");

            migrationBuilder.CreateIndex(
                name: "IX_AssetCardDetails_EmployeeId",
                table: "AssetCardDetails",
                column: "EmployeeId");

            migrationBuilder.AddForeignKey(
                name: "FK_AssetCardDetails_Employees_EmployeeId",
                table: "AssetCardDetails",
                column: "EmployeeId",
                principalTable: "Employees",
                principalColumn: "EmployeeId",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_AssetMaster_AssetTypes_AssetTypesId",
                table: "AssetMaster",
                column: "AssetTypesId",
                principalTable: "AssetTypes",
                principalColumn: "AssetTypesId",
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

            migrationBuilder.AddForeignKey(
                name: "FK_VisaDetails_PassportDetails_PassportDetailsId",
                table: "VisaDetails",
                column: "PassportDetailsId",
                principalTable: "PassportDetails",
                principalColumn: "PassportDetailsId",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_AssetCardDetails_Employees_EmployeeId",
                table: "AssetCardDetails");

            migrationBuilder.DropForeignKey(
                name: "FK_AssetMaster_AssetTypes_AssetTypesId",
                table: "AssetMaster");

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

            migrationBuilder.DropForeignKey(
                name: "FK_VisaDetails_PassportDetails_PassportDetailsId",
                table: "VisaDetails");

            migrationBuilder.DropIndex(
                name: "IX_VisaDetails_EmployeeId",
                table: "VisaDetails");

            migrationBuilder.DropIndex(
                name: "IX_VisaDetails_PassportDetailsId",
                table: "VisaDetails");

            migrationBuilder.DropIndex(
                name: "IX_PassportDetails_EmployeeId",
                table: "PassportDetails");

            migrationBuilder.DropIndex(
                name: "IX_FamilyDetails_EmployeeId",
                table: "FamilyDetails");

            migrationBuilder.DropIndex(
                name: "IX_BankDetails_EmployeeId",
                table: "BankDetails");

            migrationBuilder.DropIndex(
                name: "IX_AssetMaster_AssetTypesId",
                table: "AssetMaster");

            migrationBuilder.DropIndex(
                name: "IX_AssetMaster_EmployeeDetailsEmployeeId",
                table: "AssetMaster");

            migrationBuilder.DropIndex(
                name: "IX_AssetCardDetails_EmployeeId",
                table: "AssetCardDetails");

            migrationBuilder.DropColumn(
                name: "EmployeeDetailsEmployeeId",
                table: "AssetMaster");
        }
    }
}
