using BazarPlatform.Core.Entities;
using BazarPlatform.Core.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.Extensions.Configuration;

namespace BazarPlatform.Infrastructure.Persistence.Configurations;

public class ApplicationUserConfiguration : IEntityTypeConfiguration<ApplicationUser>
{
    public void Configure(EntityTypeBuilder<ApplicationUser> builder)
    {
        builder.HasKey(x => x.Id);
        builder.Property(x => x.FirstName).HasMaxLength(255).IsRequired();
        builder.Property(x => x.LastName).HasMaxLength(255).IsRequired();
        builder.Property(x => x.ImageUrl).HasMaxLength(500);
        
        builder.Property(x => x.IsVerified).HasDefaultValue(false).IsRequired();
        builder.Property(x => x.AccountStatus).HasConversion<string>().HasMaxLength(50).IsRequired().HasDefaultValue(AccountStatus.Active);
        
    }
}