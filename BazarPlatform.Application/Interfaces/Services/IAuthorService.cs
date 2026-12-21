using BazarPlatform.Application.Common;
using BazarPlatform.Application.DTOs.Author;
using BazarPlatform.Application.DTOs.Author.Requests;

namespace BazarPlatform.Application.Interfaces.Services;

public interface IAuthorService
{
    // Member & Librarian
    Task<ApiResponse<List<AuthorDto>>> GetAllAuthors(CancellationToken cancellationToken = default);
    Task<ApiResponse<AuthorDto>> GetAuthorById(Guid id, CancellationToken cancellationToken = default);
    
    // Librarian
    Task<ApiResponse<AuthorDto>> CreateAuthor(CreateAuthorRequest request, CancellationToken cancellationToken = default);
    Task<ApiResponse<bool>> UpdateAuthor(Guid id ,UpdateAuthorRequest request, CancellationToken cancellationToken =  default);
    Task<ApiResponse<bool>> DeleteAuthor(Guid id, CancellationToken cancellationToken = default);
}