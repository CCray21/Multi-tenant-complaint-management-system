using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MvcMovie.Migrations
{
    /// <inheritdoc />
    public partial class AddTenantsAndReviews : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Tenant",
                table: "Users",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AlterColumn<int>(
                name: "Status",
                table: "Complaints",
                type: "int",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AddColumn<int>(
                name: "AssignedToUserId",
                table: "Complaints",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "ConfirmedAt",
                table: "Complaints",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "ConsumerConfirmed",
                table: "Complaints",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<string>(
                name: "Tenant",
                table: "Complaints",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.CreateIndex(
                name: "IX_Complaints_AssignedToUserId",
                table: "Complaints",
                column: "AssignedToUserId");

            migrationBuilder.CreateIndex(
                name: "IX_Complaints_CreatedByUserId",
                table: "Complaints",
                column: "CreatedByUserId");

            migrationBuilder.CreateIndex(
                name: "IX_Complaints_CreatedForUserId",
                table: "Complaints",
                column: "CreatedForUserId");

            migrationBuilder.AddForeignKey(
                name: "FK_Complaints_Users_AssignedToUserId",
                table: "Complaints",
                column: "AssignedToUserId",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);

            migrationBuilder.AddForeignKey(
                name: "FK_Complaints_Users_CreatedByUserId",
                table: "Complaints",
                column: "CreatedByUserId",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Complaints_Users_CreatedForUserId",
                table: "Complaints",
                column: "CreatedForUserId",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Complaints_Users_AssignedToUserId",
                table: "Complaints");

            migrationBuilder.DropForeignKey(
                name: "FK_Complaints_Users_CreatedByUserId",
                table: "Complaints");

            migrationBuilder.DropForeignKey(
                name: "FK_Complaints_Users_CreatedForUserId",
                table: "Complaints");

            migrationBuilder.DropIndex(
                name: "IX_Complaints_AssignedToUserId",
                table: "Complaints");

            migrationBuilder.DropIndex(
                name: "IX_Complaints_CreatedByUserId",
                table: "Complaints");

            migrationBuilder.DropIndex(
                name: "IX_Complaints_CreatedForUserId",
                table: "Complaints");

            migrationBuilder.DropColumn(
                name: "Tenant",
                table: "Users");

            migrationBuilder.DropColumn(
                name: "AssignedToUserId",
                table: "Complaints");

            migrationBuilder.DropColumn(
                name: "ConfirmedAt",
                table: "Complaints");

            migrationBuilder.DropColumn(
                name: "ConsumerConfirmed",
                table: "Complaints");

            migrationBuilder.DropColumn(
                name: "Tenant",
                table: "Complaints");

            migrationBuilder.AlterColumn<string>(
                name: "Status",
                table: "Complaints",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "int");
        }
    }
}
