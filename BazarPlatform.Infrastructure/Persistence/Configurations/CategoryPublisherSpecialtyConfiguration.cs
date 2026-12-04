using BazarPlatform.Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BazarPlatform.Infrastructure.Persistence.Configurations;

public class LookupTablesConfiguration : 
    IEntityTypeConfiguration<Category>, 
    IEntityTypeConfiguration<Publisher>, 
    IEntityTypeConfiguration<Specialty>
{
    // The Realations is Maked By Book/Author Conifg Files , see it My Bro
    
    public void Configure(EntityTypeBuilder<Category> builder)
    {
        builder.Property(c => c.Title).HasMaxLength(255).IsRequired();
        builder.HasIndex(c => c.Title).IsUnique();
    }

    public void Configure(EntityTypeBuilder<Publisher> builder)
    {
        builder.Property(p => p.Name).HasMaxLength(255).IsRequired();
        builder.Property(p => p.ImgUrl).HasMaxLength(500);
        
        builder.HasIndex(c => c.Name);
    }

    public void Configure(EntityTypeBuilder<Specialty> builder)
    {
        builder.Property(s => s.Name).HasMaxLength(255).IsRequired();

        builder.HasIndex(c => c.Name).IsUnique();
    }
}