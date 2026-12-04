using BazarPlatform.Core.Entities;
using BazarPlatform.Core.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BazarPlatform.Infrastructure.Persistence.Configurations;

public class BookCopyConfiguration : IEntityTypeConfiguration<BookCopy>
{
    public void Configure(EntityTypeBuilder<BookCopy> builder)
    {
        builder.Property(bc => bc.CopyNumber).HasMaxLength(120).IsRequired();
        builder.Property(bc => bc.Status).HasConversion<string>().HasMaxLength(50).IsRequired().HasDefaultValue(BookCopyStatus.Available);

        builder.HasIndex(bc => bc.Status);
        builder.HasIndex(bc => bc.CopyNumber);
        builder.HasIndex(bc => new { bc.BookId, bc.CopyNumber }).IsUnique();
        builder.HasOne(bc => bc.Book).WithMany(b => b.Copies).HasForeignKey(bc => bc.BookId).OnDelete(DeleteBehavior.Restrict);
    }
}