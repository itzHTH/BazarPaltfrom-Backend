using BazarPlatform.Application.Common;
using BazarPlatform.Application.DTOs.Book;
using BazarPlatform.Application.DTOs.Book.Requests;

namespace BazarPlatform.Application.Interfaces.Services;

public interface IBookService
{
    // Member & Librarian
    Task<ApiResponse<List<BookDto>>> GetAllBooksWithFilter(GetAllBooksWithFiltersRequest request,CancellationToken cancellationToken = default);
    Task<ApiResponse<List<BookCopyDto>>> GetAllBookCopies(Guid id,CancellationToken cancellationToken = default);
    Task<ApiResponse<BookDto>> GetBookById(Guid id, CancellationToken cancellationToken = default);
    Task<ApiResponse<BookCopyDto>> GetBookCopyById(Guid id, CancellationToken cancellationToken = default);
    
    // Librarian
    Task<ApiResponse<BookDto>> CreateBook(CreateBookRequest request, CancellationToken cancellationToken = default);
    Task<ApiResponse<BookCopyDto>> CreateBookCopy(Guid id,CreateBookCopyRequest request, CancellationToken cancellationToken = default);
    Task<ApiResponse<bool>> UpdateBook(Guid id ,UpdateBookRequest request, CancellationToken cancellationToken =  default);
    Task<ApiResponse<bool>> UpdateBookCopy(Guid id ,UpdateBookCopyRequest request, CancellationToken cancellationToken =  default);
    Task<ApiResponse<bool>> DeleteBook(Guid id, CancellationToken cancellationToken = default);
    Task<ApiResponse<bool>> DeleteBookCopy(Guid id, CancellationToken cancellationToken = default);

}