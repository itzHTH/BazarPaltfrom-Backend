using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BazarPlatform.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddIndexesAndCheckConstraints : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Borrowings_BookCopyId",
                table: "Borrowings");

            migrationBuilder.DropCheckConstraint(
                name: "CK_Books_ISBN_NoHyphens",
                table: "Books");

            migrationBuilder.CreateIndex(
                name: "IX_Specialties_Name",
                table: "Specialties",
                column: "Name",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_SecurityDeposits_Status",
                table: "SecurityDeposits",
                column: "Status");

            migrationBuilder.AddCheckConstraint(
                name: "CK_SecurityDeposits_Amount_Positive",
                table: "SecurityDeposits",
                sql: " \"ForfeitedAmount\" >= 0 ");

            migrationBuilder.CreateIndex(
                name: "IX_Publishers_Name",
                table: "Publishers",
                column: "Name");

            migrationBuilder.CreateIndex(
                name: "IX_IdentityVerifications_Status",
                table: "IdentityVerifications",
                column: "Status");

            migrationBuilder.CreateIndex(
                name: "IX_Fees_Status",
                table: "Fees",
                column: "Status");

            migrationBuilder.AddCheckConstraint(
                name: "CK_Fees_Amount_Positive",
                table: "Fees",
                sql: " \"FeeAmount\" > 0 ");

            migrationBuilder.CreateIndex(
                name: "IX_Categories_Title",
                table: "Categories",
                column: "Title",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Borrowings_BookCopyId",
                table: "Borrowings",
                column: "BookCopyId",
                unique: true,
                filter: " \"ReturnedAt\" IS NULL ");

            migrationBuilder.CreateIndex(
                name: "IX_Borrowings_Status_DueDate_ReturnedAt",
                table: "Borrowings",
                columns: new[] { "Status", "DueDate", "ReturnedAt" });

            migrationBuilder.AddCheckConstraint(
                name: "CK_Borrowings_DueDate_Valid",
                table: "Borrowings",
                sql: " \"DueDate\" > \"BorrowedAt\" ");

            migrationBuilder.AddCheckConstraint(
                name: "CK_Borrowings_Positive_ServiceAmount_Valid",
                table: "Borrowings",
                sql: " \"ServiceAmount\" >= 0 ");

            migrationBuilder.AddCheckConstraint(
                name: "CK_Borrowings_ReturnDate_Valid",
                table: "Borrowings",
                sql: " \"ReturnedAt\" IS NULL OR \"ReturnedAt\" >= \"BorrowedAt\" ");

            migrationBuilder.AddCheckConstraint(
                name: "CK_Borrowings_Status_ReturnDate_Sync",
                table: "Borrowings",
                sql: " (\"Status\" = 'Returned' AND \"ReturnedAt\" IS NOT NULL) OR (\"Status\" <> 'Returned' AND \"ReturnedAt\" IS NULL) ");

            migrationBuilder.CreateIndex(
                name: "IX_Books_Title",
                table: "Books",
                column: "Title");

            migrationBuilder.AddCheckConstraint(
                name: "CK_Books_ISBN_NoHyphens",
                table: "Books",
                sql: " \"ISBN\" IS NULL OR (\"ISBN\" NOT LIKE '%-%' AND \"ISBN\" NOT LIKE '% %') ");

            migrationBuilder.AddCheckConstraint(
                name: "CK_Books_Price_Positive",
                table: "Books",
                sql: " \"Price\" >= 0 ");

            migrationBuilder.CreateIndex(
                name: "IX_BookCopies_CopyNumber",
                table: "BookCopies",
                column: "CopyNumber");

            migrationBuilder.CreateIndex(
                name: "IX_BookCopies_Status",
                table: "BookCopies",
                column: "Status");

            migrationBuilder.CreateIndex(
                name: "IX_Authors_FirstName",
                table: "Authors",
                column: "FirstName");

            migrationBuilder.CreateIndex(
                name: "IX_Authors_LastName",
                table: "Authors",
                column: "LastName");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Specialties_Name",
                table: "Specialties");

            migrationBuilder.DropIndex(
                name: "IX_SecurityDeposits_Status",
                table: "SecurityDeposits");

            migrationBuilder.DropCheckConstraint(
                name: "CK_SecurityDeposits_Amount_Positive",
                table: "SecurityDeposits");

            migrationBuilder.DropIndex(
                name: "IX_Publishers_Name",
                table: "Publishers");

            migrationBuilder.DropIndex(
                name: "IX_IdentityVerifications_Status",
                table: "IdentityVerifications");

            migrationBuilder.DropIndex(
                name: "IX_Fees_Status",
                table: "Fees");

            migrationBuilder.DropCheckConstraint(
                name: "CK_Fees_Amount_Positive",
                table: "Fees");

            migrationBuilder.DropIndex(
                name: "IX_Categories_Title",
                table: "Categories");

            migrationBuilder.DropIndex(
                name: "IX_Borrowings_BookCopyId",
                table: "Borrowings");

            migrationBuilder.DropIndex(
                name: "IX_Borrowings_Status_DueDate_ReturnedAt",
                table: "Borrowings");

            migrationBuilder.DropCheckConstraint(
                name: "CK_Borrowings_DueDate_Valid",
                table: "Borrowings");

            migrationBuilder.DropCheckConstraint(
                name: "CK_Borrowings_Positive_ServiceAmount_Valid",
                table: "Borrowings");

            migrationBuilder.DropCheckConstraint(
                name: "CK_Borrowings_ReturnDate_Valid",
                table: "Borrowings");

            migrationBuilder.DropCheckConstraint(
                name: "CK_Borrowings_Status_ReturnDate_Sync",
                table: "Borrowings");

            migrationBuilder.DropIndex(
                name: "IX_Books_Title",
                table: "Books");

            migrationBuilder.DropCheckConstraint(
                name: "CK_Books_ISBN_NoHyphens",
                table: "Books");

            migrationBuilder.DropCheckConstraint(
                name: "CK_Books_Price_Positive",
                table: "Books");

            migrationBuilder.DropIndex(
                name: "IX_BookCopies_CopyNumber",
                table: "BookCopies");

            migrationBuilder.DropIndex(
                name: "IX_BookCopies_Status",
                table: "BookCopies");

            migrationBuilder.DropIndex(
                name: "IX_Authors_FirstName",
                table: "Authors");

            migrationBuilder.DropIndex(
                name: "IX_Authors_LastName",
                table: "Authors");

            migrationBuilder.CreateIndex(
                name: "IX_Borrowings_BookCopyId",
                table: "Borrowings",
                column: "BookCopyId");

            migrationBuilder.AddCheckConstraint(
                name: "CK_Books_ISBN_NoHyphens",
                table: "Books",
                sql: "\"ISBN\" IS NULL OR (\"ISBN\" NOT LIKE '%-%' AND \"ISBN\" NOT LIKE '% %')");
        }
    }
}
