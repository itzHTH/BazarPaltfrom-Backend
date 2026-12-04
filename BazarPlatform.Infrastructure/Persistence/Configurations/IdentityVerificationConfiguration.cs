using BazarPlatform.Core.Entities;
using BazarPlatform.Core.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BazarPlatform.Infrastructure.Persistence.Configurations;

public class IdentityVerificationConfiguration : IEntityTypeConfiguration<IdentityVerification>
{
    public void Configure(EntityTypeBuilder<IdentityVerification> builder)
    {
        builder.HasKey(v => v.Id);
        builder.Property(v => v.Status).HasConversion<string>().HasMaxLength(50).IsRequired().HasDefaultValue(VerificationStatus.Pending);
        builder.Property(v => v.IdFrontImgUrl).HasMaxLength(500).IsRequired();
        builder.Property(v => v.IdBackImgUrl).HasMaxLength(500).IsRequired();

        builder.HasIndex(v => v.Status);
     
        builder.HasOne(v => v.User)
            .WithMany(u => u.Verifications)  // Store The user verifications in The 'Verifications' navProp
            .HasForeignKey(v => v.UserId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(v => v.ReviewedByAdmin)
            .WithMany(u => u.ReviewedVerifications) // There is no navProp
            .HasForeignKey(v => v.ReviewedByAdminId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}