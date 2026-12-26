using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BazarPlatform.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class FixBorrowingActiveBookCopyIndex : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Borrowings_BookCopyId",
                table: "Borrowings");

            migrationBuilder.CreateIndex(
                name: "IX_Borrowings_BookCopyId",
                table: "Borrowings",
                column: "BookCopyId",
                unique: true,
                filter: "\"Status\" IN (\n    'Pending',\n    'Preparing',\n    'ReadyForPickup',\n    'Borrowed'\n)");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Borrowings_BookCopyId",
                table: "Borrowings");

            migrationBuilder.CreateIndex(
                name: "IX_Borrowings_BookCopyId",
                table: "Borrowings",
                column: "BookCopyId",
                unique: true,
                filter: " \"ReturnedAt\" IS NULL ");
        }
    }
}
