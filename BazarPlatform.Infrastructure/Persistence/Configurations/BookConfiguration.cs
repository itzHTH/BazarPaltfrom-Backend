using BazarPlatform.Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BazarPlatform.Infrastructure.Persistence.Configurations;

public class BookConfiguration : IEntityTypeConfiguration<Book>
{
    public void Configure(EntityTypeBuilder<Book> builder)
    {
        builder.Property(b => b.Title).HasMaxLength(255).IsRequired();
        builder.Property(b => b.Description).IsRequired();
        builder.Property(b => b.ISBN).HasMaxLength(13);
        builder.Property(b => b.CoverImgUrl).HasMaxLength(255);
        builder.Property(b => b.Price).HasPrecision(18, 2).IsRequired();

        builder.HasIndex(b => b.ISBN).IsUnique(); 
        builder.HasIndex(b => b.Title);
        
        builder.ToTable(t => t.HasCheckConstraint(
            "CK_Books_ISBN_NoHyphens", 
            """ "ISBN" IS NULL OR ("ISBN" NOT LIKE '%-%' AND "ISBN" NOT LIKE '% %') """
        ));
        builder.ToTable(table =>
        {
            table.HasCheckConstraint("CK_Books_Price_Positive", """ "Price" >= 0 """);
        });
        
        builder.HasOne(b => b.Category).WithMany(c => c.Books).HasForeignKey(b => b.CategoryId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(b => b.Publisher).WithMany(p => p.Books).HasForeignKey(b => b.PublisherId).OnDelete(DeleteBehavior.Restrict);
    
    }
}