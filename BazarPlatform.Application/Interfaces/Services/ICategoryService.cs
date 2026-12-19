using BazarPlatform.Application.Common;
using BazarPlatform.Application.DTOs.Category;
using BazarPlatform.Application.DTOs.Category.Request;

namespace BazarPlatform.Application.Interfaces.Services;

public interface ICategoryService
{
    // Member & Librarian
    Task<ApiResponse<List<CategoryDto>>> GetAllCategories(CancellationToken cancellationToken = default);
    Task<ApiResponse<CategoryDto>> GetCategoryById(Guid id, CancellationToken cancellationToken = default);
    
    // Librarian
    Task<ApiResponse<CategoryDto>> CreateCategory(CreateCategoryRequest request, CancellationToken cancellationToken = default);
    Task<ApiResponse<bool>> UpdateCategory(Guid id ,UpdateCategoryRequest request, CancellationToken cancellationToken =  default);
    Task<ApiResponse<bool>> DeleteCategory(Guid id, CancellationToken cancellationToken = default);
    
}