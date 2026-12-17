using BazarPlatfrom.Api.DTOs;
using FluentValidation;

namespace BazarPlatfrom.Api.Validators;

public class UploadIdFormRequestValidator : AbstractValidator<UploadIdFormRequest>
{
    private const long MaxFileSizeBytes = 10 * 1024 * 1024;
    private static readonly string[] AllowedExtensions = [".jpg", ".jpeg", ".png", ".webp",];

    public UploadIdFormRequestValidator()
    {
        RuleFor(x => x.IdFront)
            .Cascade(CascadeMode.Stop)
            .NotNull().WithMessage("Front ID image is required.")
            .Must(f => f!.Length > 0).WithMessage("Front ID image is empty.")
            .Must(f => f!.Length <= MaxFileSizeBytes).WithMessage("Front ID image must not exceed 10MB.")
            .Must(HasAllowedExtension).WithMessage("Front ID image format is not allowed.");

        RuleFor(x => x.IdBack)
            .Cascade(CascadeMode.Stop)
            .NotNull().WithMessage("Back ID image is required.")
            .Must(f => f!.Length > 0).WithMessage("Back ID image is empty.")
            .Must(f => f!.Length <= MaxFileSizeBytes).WithMessage("Back ID image must not exceed 10MB.")
            .Must(HasAllowedExtension).WithMessage("Back ID image format is not allowed.");
    }

    private static bool HasAllowedExtension(IFormFile? file)
    {
        if (file is null || string.IsNullOrWhiteSpace(file.FileName))
            return false;

        var ext = Path.GetExtension(file.FileName).ToLowerInvariant();
        return AllowedExtensions.Contains(ext);
    }
}