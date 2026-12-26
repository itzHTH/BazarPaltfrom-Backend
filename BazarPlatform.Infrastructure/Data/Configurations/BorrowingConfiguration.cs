using BazarPlatform.Core.Entities;
using BazarPlatform.Core.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BazarPlatform.Infrastructure.Data.Configurations;

public class BorrowingConfiguration : IEntityTypeConfiguration<Borrowing>
{
    public void Configure(EntityTypeBuilder<Borrowing> builder)
    {
        builder.Property(b => b.Status).HasConversion<string>().HasMaxLength(50).IsRequired().HasDefaultValue(BorrowingStatus.Pending);
        builder.Property(b => b.ServiceAmount).HasPrecision(18, 2).IsRequired();
        
        
        builder.HasIndex(b => new { b.Status, b.DueDate  , b.ReturnedAt});
        
        builder.ToTable(table =>
        {
            table.HasCheckConstraint("CK_Borrowings_DueDate_Valid", """ "DueDate" > "BorrowedAt" """);
            table.HasCheckConstraint("CK_Borrowings_ReturnDate_Valid", """ "ReturnedAt" IS NULL OR "ReturnedAt" >= "BorrowedAt" """);
            table.HasCheckConstraint(
                "CK_Borrowings_Status_ReturnDate_Sync",
                """ ("Status" = 'Returned' AND "ReturnedAt" IS NOT NULL) OR ("Status" <> 'Returned' AND "ReturnedAt" IS NULL) """
            );
            table.HasCheckConstraint(name: "CK_Borrowings_Positive_ServiceAmount_Valid", """ "ServiceAmount" >= 0 """);
            
        });
        
        // dont store same BookCopyId If it is not Returned Yet.
        builder.HasIndex(b => b.BookCopyId)
            .IsUnique()
            .HasFilter("""
                       "Status" IN (
                           'Pending',
                           'Preparing',
                           'ReadyForPickup',
                           'Borrowed'
                       )
                       """);

        builder.HasOne(b => b.User)
            .WithMany(u => u.Borrowings)
            .HasForeignKey(b => b.UserId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(b => b.BookCopy)
            .WithMany(bc => bc.Borrowings)
            .HasForeignKey(b => b.BookCopyId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}