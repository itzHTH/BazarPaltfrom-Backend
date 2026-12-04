using BazarPlatform.Core.Entities;
using BazarPlatform.Core.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BazarPlatform.Infrastructure.Persistence.Configurations;

public class FeeConfiguration : IEntityTypeConfiguration<Fee>
{
    public void Configure(EntityTypeBuilder<Fee> builder)
    {
        builder.Property(f => f.FeeAmount).HasPrecision(18, 2).IsRequired();
        builder.Property(f => f.FeeType).HasConversion<string>().HasMaxLength(50).IsRequired();
        builder.Property(f => f.Status).HasConversion<string>().HasMaxLength(50).IsRequired().HasDefaultValue(FeeStatus.Unpaid);
        
        builder.HasIndex(f => f.Status);
        
        builder.ToTable(table =>
        {
            table.HasCheckConstraint("CK_Fees_Amount_Positive", """ "FeeAmount" > 0 """);
        });
        builder.HasOne(f => f.Borrowing)
            .WithMany(b => b.Fees)
            .HasForeignKey(f => f.BorrowId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(f => f.ProcessedByAdmin)
            .WithMany(u => u.ProcessedFees)
            .HasForeignKey(f => f.ProcessedByAdminId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}