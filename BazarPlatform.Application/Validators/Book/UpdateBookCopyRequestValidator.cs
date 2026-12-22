using BazarPlatform.Application.DTOs.Book.Requests;
using BazarPlatform.Core.Enums;
using FluentValidation;

namespace BazarPlatform.Application.Validators.Book;

public class UpdateBookCopyRequestValidator
    : AbstractValidator<UpdateBookCopyRequest>
{
    public UpdateBookCopyRequestValidator()
    {
        // At least one field must be provided
        RuleFor(x => x)
            .Must(x =>
                x.BookId.IsSet ||
                x.Status.IsSet ||
                x.CopyNumber.IsSet ||
                x.Purchase.IsSet ||
                x.Notes.IsSet)
            .WithMessage("At least one field must be provided.");

        // BookId
        RuleFor(x => x.BookId)
            .Must(x =>
                !x.IsSet ||
                (x.Value.HasValue &&
                 x.Value.Value != Guid.Empty))
            .WithMessage("Invalid BookId.");

        // Status
        RuleFor(x => x.Status)
            .Must(x =>
                !x.IsSet ||
                (x.Value.HasValue &&
                 Enum.IsDefined(typeof(BookCopyStatus), x.Value.Value)))
            .WithMessage("Invalid Book Copy Status.");

        // CopyNumber
        RuleFor(x => x.CopyNumber)
            .Must(x =>
                !x.IsSet ||
                !string.IsNullOrWhiteSpace(x.Value))
            .WithMessage("Copy Number cannot be empty.");

        // Purchase
        // Null is allowed to clear the purchase date.
        RuleFor(x => x.Purchase)
            .Must(x =>
                !x.IsSet ||
                !x.Value.HasValue ||
                x.Value.Value != default)
            .WithMessage("Invalid Purchase Date.");

        RuleFor(x => x.Notes)
            .Must(x => !x.IsSet || x.Value?.Length <= 500)
            .WithMessage("Notes must not exceed 500 characters.");
    }
}