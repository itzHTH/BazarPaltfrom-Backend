using BazarPlatfrom.Api.DTOs;
using FluentValidation;

namespace BazarPlatfrom.Api.Validators;

public class UpdatePublisherFormRequestValidator : AbstractValidator<UpdatePublisherFormRequest>
{
    private const long MaxFileSizeBytes = 10 * 1024 * 1024;

    private static readonly string[] AllowedExtensions = [".jpg", ".jpeg", ".png", ".webp"];

    public UpdatePublisherFormRequestValidator()
    {
        
        RuleFor(x => x)
            .Must(request =>
                request.Name != null ||
                request.ImageFile != null)
            .WithMessage("At least one field must be provided for update.");
        
        RuleFor(x => x.Name)
            .Cascade(CascadeMode.Stop)
            .MaximumLength(100)
            .WithMessage("Publisher name cannot exceed 100 characters")
            .Must(name => !string.IsNullOrWhiteSpace(name))
            .WithMessage("Publisher name cannot be empty")
            .When(x => x.Name != null);

        RuleFor(x => x.ImageFile)
            .Cascade(CascadeMode.Stop)
            .Must(f => f!.Length > 0)
            .WithMessage("Publisher image is empty.")
            .Must(f => f!.Length <= MaxFileSizeBytes)
            .WithMessage("Publisher must not exceed 10MB.")
            .Must(HasAllowedExtension)
            .WithMessage("Publisher image format is not allowed.")
            .When(x => x.ImageFile != null);
        
       
    }

    private static bool HasAllowedExtension(IFormFile? file)
    {
        if (file is null || string.IsNullOrWhiteSpace(file.FileName))
            return false;

        var ext = Path.GetExtension(file.FileName).ToLowerInvariant();

        return AllowedExtensions.Contains(ext);
    }
}