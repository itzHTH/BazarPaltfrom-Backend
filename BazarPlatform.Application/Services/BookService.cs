
using BazarPlatform.Application.Common;
using BazarPlatform.Application.DTOs.Author;
using BazarPlatform.Application.DTOs.Book;
using BazarPlatform.Application.DTOs.Book.Requests;
using BazarPlatform.Application.Interfaces.Common;
using BazarPlatform.Application.Interfaces.Infrastructure;
using BazarPlatform.Application.Interfaces.Services;
using BazarPlatform.Core.Entities;
using BazarPlatform.Core.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace BazarPlatform.Application.Services;

public class BookService(IAppDbContext appDbContext, IFileService fileService, ILogger<IFileService> logger) : IBookService
{
    private readonly IAppDbContext _appDbContext = appDbContext;
    private readonly IFileService _fileService = fileService;
    private readonly ILogger<IFileService> _logger = logger;


    public async Task<ApiResponse<List<BookDto>>> GetAllBooksWithFilter(
        GetAllBooksWithFiltersRequest request,
        CancellationToken cancellationToken = default)
    {
        var query = _appDbContext.Books
            .AsNoTracking();

        if (request.CategoryId.HasValue)
        {
            query = query.Where(b =>
                b.CategoryId == request.CategoryId.Value);
        }

        if (request.PublisherId.HasValue)
        {
            query = query.Where(b =>
                b.PublisherId == request.PublisherId.Value);
        }

        var books = await query
            .Select(book => new BookDto
            {
                Id = book.Id,
                Title = book.Title,
                Description = book.Description,
                Isbn = book.ISBN,
                Price = book.Price,
                PublishYear = book.PublishYear,
                CategoryId = book.CategoryId,
                CoverImgUrl = book.CoverImgUrl,
                PublisherId = book.PublisherId,
                CanBorrow =  book.CanBorrow,
                Authors = book.BookAuthors
                    .Select(bookAuthor => new AuthorBriefDto
                    {
                        Id = bookAuthor.AuthorId,
                        FullName = bookAuthor.Author.FirstName + " " +
                                   bookAuthor.Author.LastName
                    })
                    .ToList()
            })
            .ToListAsync(cancellationToken);

        return ApiResponse<List<BookDto>>.Success(books);
    }

 
    public async Task<ApiResponse<List<BookCopyDto>>> GetAllBookCopies(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        var isBookExist = await _appDbContext.Books
            .AnyAsync(
                b => b.Id == id,
                cancellationToken);

        if (!isBookExist)
        {
            return ApiResponse<List<BookCopyDto>>.Failure(
                "The book does not exist");
        }

        var bookCopies = await _appDbContext.BookCopies
            .AsNoTracking()
            .Where(bc => bc.BookId == id)
            .Select(bc => new BookCopyDto
            {
                Id = bc.Id,
                BookId = bc.BookId,
                Notes = bc.Note,
                CopyNumber = bc.CopyNumber,
                Purchase = bc.PurchaseDate,
                Status = bc.Status
            })
            .ToListAsync(cancellationToken);

        return ApiResponse<List<BookCopyDto>>.Success(bookCopies);
    }

   
    public async Task<ApiResponse<BookDto>> GetBookById(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        var book = await _appDbContext.Books
            .AsNoTracking()
            .Select(book => new BookDto
            {
                Id = book.Id,
                Title = book.Title,
                Description = book.Description,
                Isbn = book.ISBN,
                Price = book.Price,
                PublishYear = book.PublishYear,
                CategoryId = book.CategoryId,
                PublisherId = book.PublisherId,
                CoverImgUrl = book.CoverImgUrl,
                CanBorrow =  book.CanBorrow,

                Authors = book.BookAuthors
                    .Select(bookAuthor => new AuthorBriefDto
                    {
                        Id = bookAuthor.AuthorId,
                        FullName = bookAuthor.Author.FirstName + " " +
                                   bookAuthor.Author.LastName
                    })
                    .ToList()
            })
            .FirstOrDefaultAsync(b => b.Id == id, cancellationToken);

        if (book == null)
        {
            return ApiResponse<BookDto>.Failure(
                "The book does not exist");
        }

        return ApiResponse<BookDto>.Success(book);
    }

 
    public async Task<ApiResponse<BookCopyDto>> GetBookCopyById(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        var bookCopy = await _appDbContext.BookCopies
            .AsNoTracking()
            .Select(bc => new BookCopyDto
            {
                Id = bc.Id,
                BookId = bc.BookId,
                CopyNumber = bc.CopyNumber,
                Purchase = bc.PurchaseDate,
                Status = bc.Status,
                Notes = bc.Note
            })
            .FirstOrDefaultAsync(bc => bc.Id == id, cancellationToken);

        if (bookCopy == null)
        {
            return ApiResponse<BookCopyDto>.Failure(
                "The Book Copy does not exist");
        }

        return ApiResponse<BookCopyDto>.Success(bookCopy);
    }

 
    public async Task<ApiResponse<BookDto>> CreateBook(
        CreateBookRequest request,
        CancellationToken cancellationToken = default)
    {
        // Check Category existence
        var isCategoryExist = await _appDbContext.Categories
            .AnyAsync(c => c.Id == request.CategoryId,
                cancellationToken);

        if (!isCategoryExist)
        {
            return ApiResponse<BookDto>.Failure(
                "The Category does not exist");
        }

        // Check Publisher existence
        var isPublisherExist = await _appDbContext.Publishers
            .AnyAsync(p => p.Id == request.PublisherId,
                cancellationToken);

        if (!isPublisherExist)
        {
            return ApiResponse<BookDto>.Failure(
                "The Publisher does not exist");
        }

        // Normalize ISBN
        var isbn = string.IsNullOrWhiteSpace(request.Isbn)
            ? null
            : request.Isbn.Trim();

        // Check duplicate ISBN
        if (isbn != null)
        {
            var isIsbnExist = await _appDbContext.Books
                .AnyAsync(b => b.ISBN == isbn,
                    cancellationToken);

            if (isIsbnExist)
            {
                return ApiResponse<BookDto>.Failure(
                    "The ISBN already exists");
            }
        }

        // Validate Authors existence
        var authorIds = request.AuthorsId?
            .Distinct()
            .ToList() ?? [];

        if (authorIds.Count > 0)
        {
            var existingAuthorsCount = await _appDbContext.Authors
                .CountAsync(a => authorIds.Contains(a.Id),
                    cancellationToken);

            if (existingAuthorsCount != authorIds.Count)
            {
                return ApiResponse<BookDto>.Failure(
                    "One or more Authors do not exist");
            }
        }

        // Create Book
        var book = new Book
        {
            Title = request.Title.Trim(),
            Description = request.Description?.Trim(),
            ISBN = isbn,
            PublishYear = request.PublishYear,
            Price = request.Price,
            CategoryId = request.CategoryId,
            PublisherId = request.PublisherId, 
            CanBorrow =  request.CanBorrow,
            
            CoverImgUrl = null,

            BookAuthors = new List<BookAuthor>()
        };

        // Create Book-Author relationships
        foreach (var authorId in authorIds)
        {
            book.BookAuthors.Add(new BookAuthor
            {
                BookId = book.Id,
                AuthorId = authorId
            });
        }

        _appDbContext.Books.Add(book);

        await _appDbContext.SaveChangesAsync(cancellationToken);

        // Get Created Book DTO
        var createdBook = await _appDbContext.Books
            .AsNoTracking()
            .Where(b => b.Id == book.Id)
            .Select(b => new BookDto
            {
                Id = b.Id,
                Title = b.Title,
                Description = b.Description,
                Isbn = b.ISBN,
                Price = b.Price,
                PublishYear = b.PublishYear,
                CoverImgUrl = b.CoverImgUrl,
                CategoryId = b.CategoryId,
                PublisherId = b.PublisherId,

                Authors = b.BookAuthors
                    .Select(ba => new AuthorBriefDto
                    {
                        Id = ba.AuthorId,
                        FullName = ba.Author.FirstName + " " +
                                   ba.Author.LastName
                    })
                    .ToList()
            })
            .FirstOrDefaultAsync(cancellationToken);

        return ApiResponse<BookDto>.Success(createdBook);
    }

    public async Task<ApiResponse<BookCopyDto>> CreateBookCopy(
        Guid id,
        CreateBookCopyRequest request,
        CancellationToken cancellationToken = default)
    {
        // Check Book existence
        var isBookExist = await _appDbContext.Books
            .AnyAsync(b => b.Id == id,
                cancellationToken);

        if (!isBookExist)
        {
            return ApiResponse<BookCopyDto>.Failure(
                "The Book does not exist");
        }

        var copyNumber = request.CopyNumber.Trim();

        // Check duplicate Copy Number within the same Book
        var isCopyNumberExist = await _appDbContext.BookCopies
            .AnyAsync(bc =>
                    bc.BookId == id &&
                    bc.CopyNumber == copyNumber,
                cancellationToken);

        if (isCopyNumberExist)
        {
            return ApiResponse<BookCopyDto>.Failure(
                "The Copy Number already exists for this Book");
        }

        var bookCopy = new BookCopy
        {
            BookId = id,
            PurchaseDate = request.Purchase,
            CopyNumber = copyNumber,
            Note = request.Notes?.Trim(),

            Status = BookCopyStatus.Available
        };

        _appDbContext.BookCopies.Add(bookCopy);

        await _appDbContext.SaveChangesAsync(cancellationToken);

        var result = await _appDbContext.BookCopies
            .AsNoTracking()
            .Where(bc => bc.Id == bookCopy.Id)
            .Select(bc => new BookCopyDto
            {
                Id = bc.Id,
                BookId = bc.BookId,
                CopyNumber = bc.CopyNumber,
                Purchase = bc.PurchaseDate,
                Notes = bc.Note,
                Status = bc.Status
            })
            .FirstOrDefaultAsync(cancellationToken);

        return ApiResponse<BookCopyDto>.Success(result);
    }

  
    public async Task<ApiResponse<bool>> UpdateBook(
        Guid id,
        UpdateBookRequest request,
        CancellationToken cancellationToken = default)
    {
        var book = await _appDbContext.Books
            .Include(b => b.BookAuthors)
            .FirstOrDefaultAsync(
                b => b.Id == id,
                cancellationToken);

        if (book == null)
        {
            return ApiResponse<bool>.Failure(
                "The Book does not exist");
        }

        // Check ISBN uniqueness
        if (request.Isbn.IsSet)
        {
            var isbn = string.IsNullOrWhiteSpace(request.Isbn.Value)
                ? null
                : request.Isbn.Value.Trim();

            if (isbn != null)
            {
                var isIsbnExist = await _appDbContext.Books
                    .AnyAsync(b =>
                            b.Id != id &&
                            b.ISBN == isbn,
                        cancellationToken);

                if (isIsbnExist)
                {
                    return ApiResponse<bool>.Failure(
                        "The ISBN already exists");
                }
            }

            book.ISBN = isbn;
        }

        // Check Category existence
        if (request.CategoryId.IsSet)
        {
            var categoryId = request.CategoryId.Value!.Value;

            var isCategoryExist = await _appDbContext.Categories
                .AnyAsync(c => c.Id == categoryId,
                    cancellationToken);

            if (!isCategoryExist)
            {
                return ApiResponse<bool>.Failure(
                    "The Category does not exist");
            }

            book.CategoryId = categoryId;
        }

        // Check Publisher existence
        if (request.PublisherId.IsSet)
        {
            var publisherId = request.PublisherId.Value!.Value;

            var isPublisherExist = await _appDbContext.Publishers
                .AnyAsync(p => p.Id == publisherId,
                    cancellationToken);

            if (!isPublisherExist)
            {
                return ApiResponse<bool>.Failure(
                    "The Publisher does not exist");
            }

            book.PublisherId = publisherId;
        }

        // Check Authors existence
        if (request.AuthorId.IsSet)
        {
            var authorIds = request.AuthorId.Value?
                .Distinct()
                .ToList() ?? new List<Guid>();

            if (authorIds.Count > 0)
            {
                var existingAuthorsCount =
                    await _appDbContext.Authors.CountAsync(
                        a => authorIds.Contains(a.Id),
                        cancellationToken);

                if (existingAuthorsCount != authorIds.Count)
                {
                    return ApiResponse<bool>.Failure(
                        "One or more Authors do not exist");
                }
            }

            // Update Book-Author relationships
            book.BookAuthors.Clear();

            foreach (var authorId in authorIds)
            {
                book.BookAuthors.Add(new BookAuthor
                {
                    BookId = book.Id,
                    AuthorId = authorId
                });
            }
        }

        // Apply scalar property changes
        if (request.Title.IsSet)
        {
            book.Title = request.Title.Value!.Trim();
        }

        if (request.Description.IsSet)
        {
            book.Description =
                request.Description.Value?.Trim() ?? string.Empty;
        }

        if (request.PublishYear.IsSet)
        {
            book.PublishYear = request.PublishYear.Value;
        }

        if (request.Price.IsSet)
        {
            book.Price = request.Price.Value!.Value;
        }

        if (request.CanBorrow.IsSet)
        {
            book.CanBorrow = request.CanBorrow.Value ?? false;
        }
      
        // image
        string? coverImgUrl = null;
        var oldImgUrl = book.CoverImgUrl;
        if (request.CoverImgFile is { IsSet: true, Value: not null })
        {
            try
            {
                coverImgUrl = await _fileService.SaveAsync(request.CoverImgFile.Value, "Books",
                    cancellationToken: cancellationToken);

                book.CoverImgUrl = coverImgUrl;
            }
            catch (ArgumentException ex)
            {
                if (coverImgUrl != null)
                    await _fileService.DeleteAsync(coverImgUrl);
                return ApiResponse<bool>.Failure(ex.Message);
            }
            catch (Exception ex)
            {
                if (coverImgUrl != null)
                    await _fileService.DeleteAsync(coverImgUrl);
                _logger.LogError(ex, "Failed to upload book Image for {publisherID}", id);
                return ApiResponse<bool>.Failure("The images could not be saved, try again.");
            }
        }

        // Save database changes
        try
        {
            await _appDbContext.SaveChangesAsync(cancellationToken);
            if (oldImgUrl != null)
                await _fileService.DeleteAsync(oldImgUrl);

        }
        catch (Exception ex)
        {
            if (coverImgUrl != null)
            {
                await _fileService.DeleteAsync(coverImgUrl);
            }

            _logger.LogError(ex,
                "Failed to update Book {bookId}", id);

            return ApiResponse<bool>.Failure("Failed to update Book.");
        }

        return ApiResponse<bool>.Success(true);
    }

   
    public async Task<ApiResponse<bool>> UpdateBookCopy(
        Guid id,
        UpdateBookCopyRequest request,
        CancellationToken cancellationToken = default)
    {
        var bookCopy = await _appDbContext.BookCopies
            .FirstOrDefaultAsync(
                bc => bc.Id == id,
                cancellationToken);

        if (bookCopy == null)
        {
            return ApiResponse<bool>.Failure(
                "The Book Copy does not exist");
        }

        // Determine target BookId
        var targetBookId = bookCopy.BookId;

        if (request.BookId.IsSet)
        {
            targetBookId = request.BookId.Value!.Value;

            var isBookExist = await _appDbContext.Books
                .AnyAsync(
                    b => b.Id == targetBookId,
                    cancellationToken);

            if (!isBookExist)
            {
                return ApiResponse<bool>.Failure(
                    "The Book does not exist");
            }
        }

        // Determine target CopyNumber
        var targetCopyNumber = bookCopy.CopyNumber;

        if (request.CopyNumber.IsSet)
        {
            targetCopyNumber = request.CopyNumber.Value!.Trim();
        }

        // Check duplicate CopyNumber
        if (request.BookId.IsSet || request.CopyNumber.IsSet)
        {
            var isCopyNumberExist = await _appDbContext.BookCopies
                .AnyAsync(bc =>
                        bc.Id != id &&
                        bc.BookId == targetBookId &&
                        bc.CopyNumber == targetCopyNumber,
                    cancellationToken);

            if (isCopyNumberExist)
            {
                return ApiResponse<bool>.Failure(
                    "The Copy Number already exists for this Book");
            }
        }

        // Apply Changes
        if (request.BookId.IsSet)
        {
            bookCopy.BookId = targetBookId;
        }

        if (request.CopyNumber.IsSet)
        {
            bookCopy.CopyNumber = targetCopyNumber;
        }

        if (request.Status.IsSet)
        {
            bookCopy.Status = request.Status.Value!.Value;
        }

        if (request.Purchase.IsSet)
        {
            bookCopy.PurchaseDate = request.Purchase.Value;
        }

        if (request.Notes.IsSet)
        {
            bookCopy.Note = request.Notes.Value?.Trim();
        }

        await _appDbContext.SaveChangesAsync(cancellationToken);

        return ApiResponse<bool>.Success(true);
    }

  
    public async Task<ApiResponse<bool>> DeleteBook(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        var book = await _appDbContext.Books
            .FirstOrDefaultAsync(
                b => b.Id == id,
                cancellationToken);

        if (book == null)
        {
            return ApiResponse<bool>.Failure(
                "The Book does not exist");
        }

        // Prevent deleting a Book that has active Copies
        var hasCopies = await _appDbContext.BookCopies
            .AnyAsync(
                bc => bc.BookId == id,
                cancellationToken);

        if (hasCopies)
        {
            return ApiResponse<bool>.Failure(
                "Cannot delete a Book that has registered Copies");
        }

        book.IsDeleted = true;

        await _appDbContext.SaveChangesAsync(cancellationToken);

        return ApiResponse<bool>.Success(true);
    }
    

    public async Task<ApiResponse<bool>> DeleteBookCopy(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        var bookCopy = await _appDbContext.BookCopies
            .FirstOrDefaultAsync(
                bc => bc.Id == id,
                cancellationToken);

        if (bookCopy == null)
        {
            return ApiResponse<bool>.Failure(
                "The Book Copy does not exist");
        }

        bookCopy.IsDeleted = true;

        await _appDbContext.SaveChangesAsync(cancellationToken);

        return ApiResponse<bool>.Success(true);
    }
}
