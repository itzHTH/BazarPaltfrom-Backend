using BazarPlatform.Application.DTOs.Specialty.Requests;
using FluentValidation;

namespace BazarPlatform.Application.Validators.Specialty;

public class CreateSpecialtyRequestValidator : AbstractValidator<CreateSpecialtyRequest>
{

    public CreateSpecialtyRequestValidator()
    {
        RuleFor(x => x.Name).Cascade(CascadeMode.Stop)
            .NotEmpty().WithMessage("Name is required.")
            .MaximumLength(100)
            .WithMessage("Specialty name cannot exceed 100 characters")
            .Must(name => !string.IsNullOrWhiteSpace(name));
    }
    
}