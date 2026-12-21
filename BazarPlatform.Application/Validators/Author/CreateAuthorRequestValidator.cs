using BazarPlatform.Application.DTOs.Author.Requests;
using FluentValidation;

namespace BazarPlatform.Application.Validators.Author;

public class CreateAuthorRequestValidator : AbstractValidator<CreateAuthorRequest>
{

    public CreateAuthorRequestValidator()
    {
        RuleFor(x => x.FirstName).Cascade(CascadeMode.Stop).NotEmpty().WithMessage("First name is required")
            .MaximumLength(100).WithMessage("First name cannot exceed 100 characters");
        RuleFor(x => x.LastName).Cascade(CascadeMode.Stop).NotEmpty().WithMessage("Last name is required")
            .MaximumLength(100).WithMessage("Last name cannot exceed 100 characters");
        
        RuleFor(x => x.Bio).Cascade(CascadeMode.Stop)
            .MaximumLength(500).WithMessage("Bio cannot exceed 500 characters");

        
    }
    
}