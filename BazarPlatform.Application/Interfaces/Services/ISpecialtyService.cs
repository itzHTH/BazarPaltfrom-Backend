using BazarPlatform.Application.Common;
using BazarPlatform.Application.DTOs.Publisher.Requests;
using BazarPlatform.Application.DTOs.Specialty;
using BazarPlatform.Application.DTOs.Specialty.Requests;

namespace BazarPlatform.Application.Interfaces.Services;

public interface ISpecialtyService
{
    // Member & Librarian
    Task<ApiResponse<List<SpecialtyDto>>> GetAllSpecialties(CancellationToken cancellationToken = default);
    Task<ApiResponse<SpecialtyDto>> GetSpecialtyById(Guid id, CancellationToken cancellationToken = default);
    
    // Librarian
    Task<ApiResponse<SpecialtyDto>> CreateSpecialty(CreateSpecialtyRequest request, CancellationToken cancellationToken = default);
    Task<ApiResponse<bool>> UpdateSpecialty(Guid id ,UpdateSpecialtyRequest request, CancellationToken cancellationToken =  default);
    Task<ApiResponse<bool>> DeleteSpecialty(Guid id, CancellationToken cancellationToken = default);
}