using BazarPlatform.Application.Common;
using BazarPlatform.Application.DTOs.Category;
using BazarPlatform.Application.DTOs.Specialty;
using BazarPlatform.Application.DTOs.Specialty.Requests;
using BazarPlatform.Application.Interfaces.Common;
using BazarPlatform.Application.Interfaces.Services;
using BazarPlatform.Core.Entities;
using Microsoft.EntityFrameworkCore;

namespace BazarPlatform.Application.Services;

public class SpecialtyService(IAppDbContext appDbContext) : ISpecialtyService
{
    private readonly IAppDbContext _appDbContext = appDbContext;

    public async Task<ApiResponse<List<SpecialtyDto>>> GetAllSpecialties(CancellationToken cancellationToken = default)
    {
        var specialties = await _appDbContext.Specialties.AsNoTracking().Select(specialty => new SpecialtyDto
        {
            Id =  specialty.Id,
            Name = specialty.Name
        } ).ToListAsync(cancellationToken);
       
        return ApiResponse<List<SpecialtyDto>>.Success(specialties);
    }

    public async Task<ApiResponse<SpecialtyDto>> GetSpecialtyById(Guid id, CancellationToken cancellationToken = default)
    {
        var  specialty = await _appDbContext.Specialties.AsNoTracking().Where(c => c.Id == id).Select(s => new SpecialtyDto
        {
            Id = s.Id,
            Name = s.Name
        } ).FirstOrDefaultAsync(cancellationToken);
       
        if (specialty == null)
        {
            return ApiResponse<SpecialtyDto>.Failure("Specialty not found");
        }
       
        return ApiResponse<SpecialtyDto>.Success(specialty);
    }

    public async Task<ApiResponse<SpecialtyDto>> CreateSpecialty(CreateSpecialtyRequest request, CancellationToken cancellationToken = default)
    {
      
        var name = request.Name.Trim().ToLowerInvariant();
        
        var isCategoryExist = await _appDbContext.Specialties.AnyAsync(specialty => specialty.Name == name, cancellationToken: cancellationToken);

        if (isCategoryExist)
        {
            return ApiResponse<SpecialtyDto>.Failure("The Specialty already exists");
        }

        var newSpecialty = new Specialty
        {
            Name = name
        };
       
        _appDbContext.Specialties.Add(newSpecialty);
        await _appDbContext.SaveChangesAsync(cancellationToken);

        var specialtyDto = new SpecialtyDto
        {
            Id = newSpecialty.Id,
            Name= newSpecialty.Name
        };

        return ApiResponse<SpecialtyDto>.Success(specialtyDto);
    }

    public async Task<ApiResponse<bool>> UpdateSpecialty(Guid id, UpdateSpecialtyRequest request, CancellationToken cancellationToken = default)
    {
       
        var specialty = await _appDbContext.Specialties
            .FirstOrDefaultAsync(s => s.Id == id, cancellationToken);

        if (specialty == null)
        {
            return ApiResponse<bool>.Failure("The Specialty does not exist");
        }

        var name = request.Name.Trim().ToLowerInvariant();

        // No changes required
        if (specialty.Name == name)
        {
            return ApiResponse<bool>.Success(true);
        }

        var isNewSpecialtyNameExist = await _appDbContext.Specialties
            .AnyAsync(c =>
                    c.Id != id &&
                    c.Name == name,
                cancellationToken);

        if (isNewSpecialtyNameExist)
        {
            return ApiResponse<bool>.Failure(
                "The New Name of Specialty already exists");
        }

        specialty.Name = name;

        await _appDbContext.SaveChangesAsync(cancellationToken);

        return ApiResponse<bool>.Success(true);
    }

    public async Task<ApiResponse<bool>> DeleteSpecialty(Guid id, CancellationToken cancellationToken = default)
    {
       
        var specialty = await _appDbContext.Specialties.FirstOrDefaultAsync(s => s.Id == id, cancellationToken: cancellationToken);
       
        if (specialty == null)
        {
            return ApiResponse<bool>.Failure("The Specialty does not exist");
        }
        
        var hasAuthors = await _appDbContext.Authors
            .AnyAsync(p => p.SpecialtyId == id,
                cancellationToken);

        if (hasAuthors)
        {
            return ApiResponse<bool>.Failure(
                "Cannot delete a Specialty that contains Authors");
        }
       
        specialty.IsDeleted = true;
        return await _appDbContext.SaveChangesAsync(cancellationToken) > 0 ? ApiResponse<bool>.Success(true) : ApiResponse<bool>.Failure("The Specialty Deleting failed, Try Again.");

    }
}