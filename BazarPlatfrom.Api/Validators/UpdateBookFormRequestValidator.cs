using BazarPlatfrom.Api.DTOs;
using FluentValidation;

namespace BazarPlatfrom.Api.Validators;

public class UpdateBookFormRequestValidator
    : AbstractValidator<UpdateBookFormRequest>
{
    private const long MaxFileSizeBytes = 10 * 1024 * 1024;

    private static readonly string[] AllowedExtensions =
    [
        ".jpg", ".jpeg", ".png", ".webp"
    ];

    private readonly IHttpContextAccessor _httpContextAccessor;

    public UpdateBookFormRequestValidator(
        IHttpContextAccessor httpContextAccessor)
    {
        _httpContextAccessor = httpContextAccessor;

        
        // At least one field must be provided
        RuleFor(x => x)
            .Must(x =>
                IsProvided(nameof(x.Title)) ||
                IsProvided(nameof(x.Description)) ||
                IsProvided(nameof(x.Isbn)) ||
                IsProvided(nameof(x.PublishYear)) ||
                IsProvided(nameof(x.Price)) ||
                IsProvided(nameof(x.AuthorId)) ||
                IsProvided(nameof(x.CategoryId)) ||
                IsProvided(nameof(x.PublisherId)) ||
                IsProvided(nameof(x.ClearAuthors)) ||
                x.CoverImgFile != null)
            .WithMessage("At least one field must be provided.");
        
        // Prevent Send List With ClearAllAuthor
        RuleFor(x => x)
            .Must(x => !(x.ClearAuthors && x.AuthorId != null && x.AuthorId.Count > 0))
            .WithMessage("Cannot provide AuthorIds when ClearAuthors is true.");

        // Title
        RuleFor(x => x.Title)
            .Cascade(CascadeMode.Stop)
            .Must((request, value) =>
                !IsProvided(nameof(request.Title)) ||
                !string.IsNullOrWhiteSpace(value))
            .WithMessage("Title cannot be empty.")
            .Must((request, value) =>
                !IsProvided(nameof(request.Title)) ||
                (value != null && value.Length <= 100))
            .WithMessage("Title must not exceed 100 characters.");

        // Description (Null and empty are allowed)
        RuleFor(x => x.Description)
            .Must((request, value) =>
                !IsProvided(nameof(request.Description)) ||
                value == null ||
                value.Length <= 1000)
            .WithMessage("Description must not exceed 1000 characters.");

        // ISBN (Null and empty are allowed)
        RuleFor(x => x.Isbn)
            .Must((request, value) =>
                !IsProvided(nameof(request.Isbn)) ||
                string.IsNullOrWhiteSpace(value) ||
                value.Trim().Length <= 13)
            .WithMessage("ISBN must not exceed 13 characters.");

        // PublishYear
        RuleFor(x => x.PublishYear)
            .Must((request, value) =>
                !IsProvided(nameof(request.PublishYear)) ||
                !value.HasValue ||
                value.Value > 0)
            .WithMessage("Invalid Publish Year.");

        // Price
        RuleFor(x => x.Price)
            .Must((request, value) =>
                !IsProvided(nameof(request.Price)) ||
                (value.HasValue && value.Value >= 0))
            .WithMessage("Invalid Price.");
        
   
        // CategoryId
        RuleFor(x => x.CategoryId)
            .Must((request, value) =>
                !IsProvided(nameof(request.CategoryId)) ||
                (value.HasValue && value.Value != Guid.Empty))
            .WithMessage("Invalid CategoryId.");

        // PublisherId
        RuleFor(x => x.PublisherId)
            .Must((request, value) =>
                !IsProvided(nameof(request.PublisherId)) ||
                (value.HasValue && value.Value != Guid.Empty))
            .WithMessage("Invalid PublisherId.");

        // Authors
        // Null or empty list means removing all authors
        RuleFor(x => x.AuthorId)
            .Must((request, value) =>
                !IsProvided(nameof(request.AuthorId)) ||
                value == null ||
                value.All(id => id != Guid.Empty))
            .WithMessage("Invalid Author Id.");

        // Cover Image
        RuleFor(x => x.CoverImgFile)
            .Cascade(CascadeMode.Stop)
            .Must(file => file!.Length > 0)
            .WithMessage("Cover image is empty.")
            .Must(file => file!.Length <= MaxFileSizeBytes)
            .WithMessage("Cover must not exceed 10MB.")
            .Must(HasAllowedExtension)
            .WithMessage("Cover image format is not allowed.")
            .When(x => x.CoverImgFile != null);
    }

    // Check whether a form field was actually submitted
    private bool IsProvided(string propertyName)
    {
        var request = _httpContextAccessor.HttpContext?.Request;

        if (request == null || !request.HasFormContentType)
            return false;

        var form = request.Form;

        return form.Keys.Any(key =>
            key.Equals(
                propertyName,
                StringComparison.OrdinalIgnoreCase) ||
            key.StartsWith(
                $"{propertyName}[",
                StringComparison.OrdinalIgnoreCase));
    }

    private static bool HasAllowedExtension(IFormFile? file)
    {
        if (file == null || string.IsNullOrWhiteSpace(file.FileName))
            return false;

        var extension = Path.GetExtension(file.FileName);

        return AllowedExtensions.Contains(
            extension,
            StringComparer.OrdinalIgnoreCase);
    }
}
