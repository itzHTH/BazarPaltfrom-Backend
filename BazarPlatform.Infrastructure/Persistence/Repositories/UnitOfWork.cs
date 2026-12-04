using BazarPlatform.Application.Interfaces.Persistence;
using BazarPlatform.Core.Entities;

namespace BazarPlatform.Infrastructure.Persistence.Repositories;

public class UnitOfWork(AppDbContext context) : IUnitOfWork
{
    
    private readonly AppDbContext _context = context;
    
    private IGenericRepository<Book>? _books;
    private IGenericRepository<BookCopy>? _bookCopies;
    private IGenericRepository<Category>? _categories;
    private IGenericRepository<Publisher>? _publishers;
    private IGenericRepository<Author>? _authors;
    private IGenericRepository<Specialty>? _specialties;
    private IGenericRepository<BookAuthor>? _bookAuthors;
    private IGenericRepository<IdentityVerification>? _identityVerifications;
    private IGenericRepository<Borrowing>? _borrowings;
    private IGenericRepository<SecurityDeposit>? _securityDeposits;
    private IGenericRepository<Fee>? _fees;

    public IGenericRepository<Book> Books => _books ??= new GenericRepository<Book>(_context);
    public IGenericRepository<BookCopy> BookCopies => _bookCopies ??= new GenericRepository<BookCopy>(_context);
    public IGenericRepository<Category> Categories => _categories ??= new GenericRepository<Category>(_context);
    public IGenericRepository<Publisher> Publishers => _publishers ??= new GenericRepository<Publisher>(_context);
    public IGenericRepository<Author> Authors => _authors ??= new GenericRepository<Author>(_context);
    public IGenericRepository<Specialty> Specialties => _specialties ??= new GenericRepository<Specialty>(_context);
    public IGenericRepository<BookAuthor> BookAuthors => _bookAuthors ??= new GenericRepository<BookAuthor>(_context);
    public IGenericRepository<IdentityVerification> IdentityVerifications => _identityVerifications ??= new GenericRepository<IdentityVerification>(_context);
    public IGenericRepository<Borrowing> Borrowings => _borrowings ??= new GenericRepository<Borrowing>(_context);
    public IGenericRepository<SecurityDeposit> SecurityDeposits => _securityDeposits ??= new GenericRepository<SecurityDeposit>(_context);
    public IGenericRepository<Fee> Fees => _fees ??= new GenericRepository<Fee>(_context);
    
    public async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        return await _context.SaveChangesAsync(cancellationToken);
    }
    
    public void Dispose()
    {
        _context.Dispose();
    }
}