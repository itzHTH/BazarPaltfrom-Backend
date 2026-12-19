using BazarPlatform.Application.Common;
using BazarPlatform.Application.DTOs.Category;
using BazarPlatform.Application.DTOs.Category.Request;
using BazarPlatform.Application.Interfaces.Common;
using BazarPlatform.Application.Interfaces.Services;
using BazarPlatform.Core.Entities;
using Microsoft.EntityFrameworkCore;

namespace BazarPlatform.Application.Services;

public class CategoryService(IAppDbContext appDbContext) : ICategoryService
{
    private readonly IAppDbContext _appDbContext = appDbContext;

    public async Task<ApiResponse<List<CategoryDto>>> GetAllCategories(CancellationToken cancellationToken = default)
    {
       var  categories = await _appDbContext.Categories.AsNoTracking().Select(category => new CategoryDto
       {
           Id =  category.Id,
           Title = category.Title
       } ).ToListAsync(cancellationToken);
       
       return ApiResponse<List<CategoryDto>>.Success(categories);
    }

    public async Task<ApiResponse<CategoryDto>> GetCategoryById(Guid id, CancellationToken cancellationToken = default)
    {
       var  category = await _appDbContext.Categories.AsNoTracking().Where(c => c.Id == id).Select(category => new CategoryDto
       {
           Id = category.Id,
           Title = category.Title
       } ).FirstOrDefaultAsync(cancellationToken);
       
       if (category == null)
       {
           return ApiResponse<CategoryDto>.Failure("Category not found");
       }
       
       return ApiResponse<CategoryDto>.Success(category);
    }

    // Store Titles In Lowercase 
    public async Task<ApiResponse<CategoryDto>> CreateCategory(CreateCategoryRequest request, CancellationToken cancellationToken = default)
    {
        var title = request.Title.Trim().ToLowerInvariant();
        
       var isCategoryExist = await _appDbContext.Categories.AnyAsync(category => category.Title == title, cancellationToken: cancellationToken);

       if (isCategoryExist)
       {
           return ApiResponse<CategoryDto>.Failure("The Category already exists");
       }

       var newCategory = new Category
       {
           Title = title
       };
       
       _appDbContext.Categories.Add(newCategory);
       await _appDbContext.SaveChangesAsync(cancellationToken);

       var categoryDto = new CategoryDto
       {
           Id = newCategory.Id,
           Title = newCategory.Title
       };

       return ApiResponse<CategoryDto>.Success(categoryDto);
    }

    public async Task<ApiResponse<bool>> UpdateCategory(Guid id, UpdateCategoryRequest request, CancellationToken cancellationToken = default)
    {
        
            var category = await _appDbContext.Categories
                .FirstOrDefaultAsync(c => c.Id == id, cancellationToken);

            if (category == null)
            {
                return ApiResponse<bool>.Failure("The Category does not exist");
            }

            var title = request.Title.Trim().ToLowerInvariant();

            // No changes required
            if (category.Title == title)
            {
                return ApiResponse<bool>.Success(true);
            }

            var isNewCategoryNameExist = await _appDbContext.Categories
                .AnyAsync(c =>
                        c.Id != id &&
                        c.Title == title,
                    cancellationToken);

            if (isNewCategoryNameExist)
            {
                return ApiResponse<bool>.Failure(
                    "The New Name of Category already exists");
            }

            category.Title = title;

            await _appDbContext.SaveChangesAsync(cancellationToken);

            return ApiResponse<bool>.Success(true);
    }

    public async Task<ApiResponse<bool>> DeleteCategory(Guid id, CancellationToken cancellationToken = default)
    {
        var category = await _appDbContext.Categories.FirstOrDefaultAsync(c => c.Id == id, cancellationToken: cancellationToken);
       
        if (category == null)
        {
            return ApiResponse<bool>.Failure("The Category does not exist");
        }
        
        var hasBooks = await _appDbContext.Books
            .AnyAsync(p => p.CategoryId == id,
                cancellationToken);

        if (hasBooks)
        {
            return ApiResponse<bool>.Failure(
                "Cannot delete a category that contains Books");
        }
       
        category.IsDeleted = true;
        return await _appDbContext.SaveChangesAsync(cancellationToken) > 0 ? ApiResponse<bool>.Success(true) : ApiResponse<bool>.Failure("The Category Deleting failed, Try Again.");

    }
}