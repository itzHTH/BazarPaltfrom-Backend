using BazarPlatform.Application.DTOs.Author.Requests;
using FluentValidation;

namespace BazarPlatform.Application.Validators.Author;

public class UpdateAuthorRequestValidator : AbstractValidator<UpdateAuthorRequest>
{
    public  UpdateAuthorRequestValidator()
    {
     
        RuleFor(x => x)
            .Cascade(CascadeMode.Stop) 
            .Must(x =>
                x.FirstName.IsSet ||
                x.LastName.IsSet ||
                x.Bio.IsSet ||
                x.SpecialtyId.IsSet)
            .WithMessage("At least one field must be provided.");

        // FirstName cannot be null or empty when provided
        RuleFor(x => x.FirstName)
            .Cascade(CascadeMode.Stop)
            .Must(x =>
                !x.IsSet ||
                !string.IsNullOrWhiteSpace(x.Value))
            .WithMessage("FirstName cannot be empty.")
            .Must(x =>
                !x.IsSet ||
                (x.Value != null && x.Value.Length <= 100))
            .WithMessage("FirstName must not exceed 100 characters.");

        // LastName
        RuleFor(x => x.LastName)
            .Cascade(CascadeMode.Stop)
            .Must(x =>
                !x.IsSet ||
                !string.IsNullOrWhiteSpace(x.Value))
            .WithMessage("LastName cannot be empty.")
            .Must(x =>
                !x.IsSet ||
                (x.Value != null && x.Value.Length <= 100))
            .WithMessage("LastName must not exceed 100 characters.");

        // Bio
        RuleFor(x => x.Bio)
            .Must(x =>
                !x.IsSet ||
                x.Value == null ||
                x.Value.Length <= 100)
            .WithMessage("Bio must not exceed 100 characters.");

        // SpecialtyId
        RuleFor(x => x.SpecialtyId)
            .Must(x =>
                !x.IsSet ||
                x.Value is null ||
                x.Value != Guid.Empty)
            .WithMessage("Invalid SpecialtyId.");
    }
}