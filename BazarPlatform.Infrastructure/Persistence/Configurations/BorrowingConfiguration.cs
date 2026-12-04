using BazarPlatform.Core.Entities;
using BazarPlatform.Core.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BazarPlatform.Infrastructure.Persistence.Configurations;

public class BorrowingConfiguration : IEntityTypeConfiguration<Borrowing>
{
    public void Configure(EntityTypeBuilder<Borrowing> builder)
    {
        builder.Property(b => b.Status).HasConversion<string>().HasMaxLength(50).IsRequired().HasDefaultValue(BorrowingStatus.Pending);
        builder.Property(b => b.ServiceAmount).HasPrecision(18, 2).IsRequired();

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