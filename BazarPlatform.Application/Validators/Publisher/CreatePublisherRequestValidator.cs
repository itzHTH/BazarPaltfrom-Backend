using BazarPlatform.Application.DTOs.Publisher.Requests;
using FluentValidation;

namespace BazarPlatform.Application.Validators.Publisher;

public class CreatePublisherRequestValidator : AbstractValidator<CreatePublisherRequest>
{
    public CreatePublisherRequestValidator()
    {
        RuleFor(x => x.Name).Cascade(CascadeMode.Stop)
            .NotEmpty().WithMessage("Name is required.")
            .MaximumLength(100)
            .WithMessage("Publisher name cannot exceed 100 characters")
            .Must(name => !string.IsNullOrWhiteSpace(name));
    }
    
}