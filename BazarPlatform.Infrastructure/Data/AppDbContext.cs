using BazarPlatform.Application.Interfaces.Common;
using BazarPlatform.Core.Entities;
using BazarPlatform.Core.Entities.Auth;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace BazarPlatform.Infrastructure.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options)
    : IdentityDbContext<ApplicationUser, IdentityRole<Guid>, Guid>(options) , IAppDbContext
{
    public DbSet<Book> Books => Set<Book>();
    public DbSet<BookCopy> BookCopies => Set<BookCopy>();
    public DbSet<Category> Categories => Set<Category>();
    public DbSet<Publisher> Publishers => Set<Publisher>();
    public DbSet<Author> Authors => Set<Author>();
    public DbSet<Specialty> Specialties => Set<Specialty>();
    public DbSet<BookAuthor> BookAuthors => Set<BookAuthor>();
    public DbSet<IdentityVerification> IdentityVerifications => Set<IdentityVerification>();
    public DbSet<Borrowing> Borrowings => Set<Borrowing>();
    public DbSet<SecurityDeposit> SecurityDeposits => Set<SecurityDeposit>();
    public DbSet<Fee> Fees => Set<Fee>();
    public DbSet<RefreshToken> RefreshTokens  =>  Set<RefreshToken>();
    public async Task<IAppTransaction> BeginTransactionAsync(CancellationToken cancellationToken = default)
    {
        var transaction = await Database.BeginTransactionAsync(
            cancellationToken);

        return new EfAppTransaction(transaction);
    }

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);
        
        builder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
        
        builder.Entity<Book>().HasQueryFilter(e => !e.IsDeleted);
        builder.Entity<BookCopy>().HasQueryFilter(e => !e.IsDeleted);
        builder.Entity<Category>().HasQueryFilter(e => !e.IsDeleted);
        builder.Entity<Publisher>().HasQueryFilter(e => !e.IsDeleted);
        builder.Entity<Author>().HasQueryFilter(e => !e.IsDeleted);
        builder.Entity<Specialty>().HasQueryFilter(e => !e.IsDeleted);
        builder.Entity<BookAuthor>().HasQueryFilter(e => !e.IsDeleted);
        builder.Entity<IdentityVerification>().HasQueryFilter(e => !e.IsDeleted);
        builder.Entity<Borrowing>().HasQueryFilter(e => !e.IsDeleted);
        builder.Entity<SecurityDeposit>().HasQueryFilter(e => !e.IsDeleted);
        builder.Entity<Fee>().HasQueryFilter(e => !e.IsDeleted);
        builder.Entity<ApplicationUser>().HasQueryFilter(e => !e.IsDeleted);
    }
}