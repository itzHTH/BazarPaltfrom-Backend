using BazarPlatform.Application.DTOs.Category.Request;
using FluentValidation;

namespace BazarPlatform.Application.Validators.Category;

public class UpdateCategoryRequestValidator : AbstractValidator<UpdateCategoryRequest>
{
    
    public UpdateCategoryRequestValidator()
    {
        RuleFor(request => request.Title).NotEmpty().WithMessage("Title cannot be empty");
    }
    
}