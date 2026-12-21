using BazarPlatform.Application.Common;
using BazarPlatform.Application.DTOs.Author;
using BazarPlatform.Application.DTOs.Author.Requests;
using BazarPlatform.Application.Interfaces.Common;
using BazarPlatform.Application.Interfaces.Services;
using BazarPlatform.Core.Entities;
using Microsoft.EntityFrameworkCore;

namespace BazarPlatform.Application.Services;

public class AuthorService(IAppDbContext appDbContext) : IAuthorService
{
    private readonly IAppDbContext _appDbContext = appDbContext;
    
    public async Task<ApiResponse<List<AuthorDto>>> GetAllAuthors(CancellationToken cancellationToken = default)
    {
        var  authors = await _appDbContext.Authors.AsNoTracking().Select(author => new AuthorDto
        {
            Id =  author.Id,
            FirstName = author.FirstName,
            LastName = author.LastName,
            Bio =  author.Bio,
            SpecialtyId =  author.SpecialtyId,
        } ).ToListAsync(cancellationToken);
       
        return ApiResponse<List<AuthorDto>>.Success(authors);
    }

    public async Task<ApiResponse<AuthorDto>> GetAuthorById(Guid id, CancellationToken cancellationToken = default)
    {
        var  author = await _appDbContext.Authors.AsNoTracking().Where(a => a.Id == id).Select(author => new AuthorDto
        {
            Id = author.Id,
            FirstName = author.FirstName,
            LastName = author.LastName,
            Bio = author.Bio,
            SpecialtyId = author.SpecialtyId,
        } ).FirstOrDefaultAsync(cancellationToken);
       
        if (author == null)
        {
            return ApiResponse<AuthorDto>.Failure("Author not found");
        }
       
        return ApiResponse<AuthorDto>.Success(author);
    }

    public async Task<ApiResponse<AuthorDto>> CreateAuthor(CreateAuthorRequest request, CancellationToken cancellationToken = default)
    {
        var firstName = request.FirstName.Trim();
        var lastname = request.LastName.Trim();
        var bio = request.Bio?.Trim();

        if (request.SpecialtyId != null)
        {
            var isSpecialtyExist = await _appDbContext.Specialties.AnyAsync(s => s.Id == request.SpecialtyId, cancellationToken);
            if (!isSpecialtyExist)
            {
                return ApiResponse<AuthorDto>.Failure("The Specialty not found");
            }
        }

        var newAuthor = new Author
        {
            FirstName = firstName,
            LastName = lastname,
            Bio =  bio,
            SpecialtyId = request.SpecialtyId,
        };
       
        _appDbContext.Authors.Add(newAuthor);
        await _appDbContext.SaveChangesAsync(cancellationToken);

        var authorDto = new AuthorDto
        {
            Id = newAuthor.Id,
           FirstName =  newAuthor.FirstName,
           LastName =  newAuthor.LastName,
           Bio =  newAuthor.Bio,
           SpecialtyId = newAuthor.SpecialtyId,
        };

        return ApiResponse<AuthorDto>.Success(authorDto);
    }

    public async Task<ApiResponse<bool>> UpdateAuthor(Guid id, UpdateAuthorRequest request, CancellationToken cancellationToken = default)
    {
      
        var author = await _appDbContext.Authors
            .FirstOrDefaultAsync(a => a.Id == id, cancellationToken);

        if (author == null)
        {
            return ApiResponse<bool>.Failure("The Author does not exist");
        }
        
        // 1. Validate Specialty if it was provided
        if (request.SpecialtyId is { IsSet: true, Value: not null })
        {
            var specialtyId = request.SpecialtyId.Value.Value;

            var isSpecialtyExist = await _appDbContext.Specialties
                .AnyAsync(
                    s => s.Id == specialtyId,
                    cancellationToken);

            if (!isSpecialtyExist)
            {
                return ApiResponse<bool>.Failure(
                    "The Specialty not found");
            }
        }

        
        // 2. Update FirstName only if provided
        if (request.FirstName.IsSet)
        {
            var firstName = request.FirstName.Value?.Trim();

            if (string.IsNullOrWhiteSpace(firstName))
            {
                return ApiResponse<bool>.Failure(
                    "FirstName cannot be empty");
            }

            author.FirstName = firstName;
        }

        // 3. Update LastName only if provided
        if (request.LastName.IsSet)
        {
            var lastName = request.LastName.Value?.Trim();

            if (string.IsNullOrWhiteSpace(lastName))
            {
                return ApiResponse<bool>.Failure(
                    "LastName cannot be empty");
            }

            author.LastName = lastName;
        }
        
        // 4. Update or clear Bio
        if (request.Bio.IsSet)
        {
            var bio = request.Bio.Value?.Trim();

            author.Bio = string.IsNullOrWhiteSpace(bio)
                ? null
                : bio;
        }

        // 5. Update or remove Specialty relationship
        if (request.SpecialtyId.IsSet)
        {
            author.SpecialtyId = request.SpecialtyId.Value;
        }
        
        
        await _appDbContext.SaveChangesAsync(cancellationToken);

        return ApiResponse<bool>.Success(true);
    }

    public async Task<ApiResponse<bool>> DeleteAuthor(Guid id, CancellationToken cancellationToken = default)
    {
        var author = await _appDbContext.Authors.FirstOrDefaultAsync(a => a.Id == id, cancellationToken: cancellationToken);
       
        if (author == null)
        {
            return ApiResponse<bool>.Failure("The Author does not exist");
        }
        
        var hasBooks = await _appDbContext.BookAuthors
            .AnyAsync(p => p.AuthorId == id,
                cancellationToken);

        if (hasBooks)
        {
            return ApiResponse<bool>.Failure(
                "Cannot delete a Author that Has Books");
        }
       
        author.IsDeleted = true;
        return await _appDbContext.SaveChangesAsync(cancellationToken) > 0 ? ApiResponse<bool>.Success(true) : ApiResponse<bool>.Failure("The Author Deleting failed, Try Again.");

    }
}