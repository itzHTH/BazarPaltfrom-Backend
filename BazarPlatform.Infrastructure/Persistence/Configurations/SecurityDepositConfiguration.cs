using BazarPlatform.Core.Entities;
using BazarPlatform.Core.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BazarPlatform.Infrastructure.Persistence.Configurations;

public class SecurityDepositConfiguration : IEntityTypeConfiguration<SecurityDeposit>
{
    public void Configure(EntityTypeBuilder<SecurityDeposit> builder)
    {
        builder.Property(sd => sd.HeldAmount).HasPrecision(18, 2).IsRequired();
        builder.Property(sd => sd.ForfeitedAmount).HasPrecision(18, 2).IsRequired();
        builder.Property(sd => sd.Status).HasConversion<string>().HasMaxLength(50).IsRequired().HasDefaultValue(SecurityDepositStatus.Held);
        
        builder.HasIndex(sd => sd.Status);
        
        builder.ToTable(table =>
        {
            table.HasCheckConstraint("CK_SecurityDeposits_Amount_Positive", """ "HeldAmountAmount" >= 0 """);
            table.HasCheckConstraint("CK_SecurityDeposits_Amount_Positive", """ "ForfeitedAmount" >= 0 """);
            
        });
        
        builder.HasOne(sd => sd.Borrowing)
            .WithOne(b => b.SecurityDeposit)
            .HasForeignKey<SecurityDeposit>(sd => sd.BorrowId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(sd => sd.ProcessedByAdmin)
            .WithMany(u => u.ProcessedDeposits)
            .HasForeignKey(sd => sd.ProcessedByAdminId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}