using BazarPlatform.Core.Entities;

namespace BazarPlatform.Application.Interfaces.Persistence;

public interface IUnitOfWork : IDisposable
{
    IGenericRepository<Book>  Books { get; }
    IGenericRepository<BookCopy>  BookCopies{ get; }
    IGenericRepository<Category> Categories { get; }
    IGenericRepository<Publisher> Publishers { get; }
    IGenericRepository<Author> Authors { get; }
    IGenericRepository<Specialty> Specialties { get; }
    IGenericRepository<BookAuthor> BookAuthors { get; }
    IGenericRepository<IdentityVerification> IdentityVerifications { get; }
    IGenericRepository<Borrowing> Borrowings { get; }
    IGenericRepository<SecurityDeposit> SecurityDeposits { get; }
    IGenericRepository<Fee> Fees { get; }
    
    Task<int>  SaveChangesAsync(CancellationToken cancellationToken = default);
}