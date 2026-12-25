using BazarPlatform.Core.Entities;
using BazarPlatform.Core.Entities.Auth;
using Microsoft.EntityFrameworkCore;

namespace BazarPlatform.Application.Interfaces.Common;

public interface IAppDbContext
{
    DbSet<Book> Books { get; }
    DbSet<BookCopy> BookCopies { get; }
    DbSet<Category> Categories { get; }
    DbSet<Publisher> Publishers { get; }
    DbSet<Author> Authors { get; }
    DbSet<Specialty> Specialties { get; }
    DbSet<BookAuthor> BookAuthors { get; }
    DbSet<IdentityVerification> IdentityVerifications { get; }
    DbSet<Borrowing> Borrowings { get; }
    DbSet<SecurityDeposit> SecurityDeposits { get; }
    DbSet<Fee> Fees { get; }
    DbSet<RefreshToken> RefreshTokens { get; }

    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
    Task<IAppTransaction> BeginTransactionAsync(
        CancellationToken cancellationToken = default);
}