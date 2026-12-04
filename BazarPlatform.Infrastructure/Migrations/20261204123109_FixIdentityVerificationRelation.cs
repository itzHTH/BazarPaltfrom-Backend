using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BazarPlatform.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class FixIdentityVerificationRelation : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_IdentityVerifications_AspNetUsers_ApplicationUserId",
                table: "IdentityVerifications");

            migrationBuilder.DropIndex(
                name: "IX_IdentityVerifications_ApplicationUserId",
                table: "IdentityVerifications");

            migrationBuilder.DropColumn(
                name: "ApplicationUserId",
                table: "IdentityVerifications");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "ApplicationUserId",
                table: "IdentityVerifications",
                type: "uuid",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_IdentityVerifications_ApplicationUserId",
                table: "IdentityVerifications",
                column: "ApplicationUserId");

            migrationBuilder.AddForeignKey(
                name: "FK_IdentityVerifications_AspNetUsers_ApplicationUserId",
                table: "IdentityVerifications",
                column: "ApplicationUserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id");
        }
    }
}
