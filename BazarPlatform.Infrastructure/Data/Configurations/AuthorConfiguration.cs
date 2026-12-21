using BazarPlatform.Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BazarPlatform.Infrastructure.Data.Configurations;

public class AuthorConfiguration : IEntityTypeConfiguration<Author>
{
    public void Configure(EntityTypeBuilder<Author> builder)
    {
        builder.Property(a => a.FirstName).HasMaxLength(255).IsRequired();
        builder.Property(a => a.LastName).HasMaxLength(255).IsRequired();
        builder.Property(a => a.Bio)
            .IsRequired(false);
  
        builder.HasIndex(a => a.FirstName);
        builder.HasIndex(a => a.LastName);
        builder.HasOne(a => a.Specialty)
            .WithMany(a => a.Authors)
            .HasForeignKey(a => a.SpecialtyId)
            .IsRequired(false).OnDelete(DeleteBehavior.Restrict);
     
    }
}