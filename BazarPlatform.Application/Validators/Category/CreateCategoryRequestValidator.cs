using BazarPlatform.Application.DTOs.Category.Request;
using FluentValidation;

namespace BazarPlatform.Application.Validators.Category;

public class CreateCategoryRequestValidator : AbstractValidator<CreateCategoryRequest>
{
    
    public  CreateCategoryRequestValidator()
    {
        RuleFor(request => request.Title).NotEmpty().WithMessage("Title is required");

    }
    
}