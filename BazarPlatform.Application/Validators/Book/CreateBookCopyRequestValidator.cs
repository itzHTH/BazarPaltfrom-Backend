using BazarPlatform.Application.DTOs.Book.Requests;
using FluentValidation;

namespace BazarPlatform.Application.Validators.Book;

public class CreateBookCopyRequestValidator
    : AbstractValidator<CreateBookCopyRequest>
{
    public CreateBookCopyRequestValidator()
    {
        
        RuleFor(x => x.CopyNumber)
            .Must(x => !string.IsNullOrWhiteSpace(x))
            .WithMessage("Copy Number is required.");

        RuleFor(x => x.Purchase)
            .Must(date => date != default)
            .WithMessage("Purchase Date is required.");

           RuleFor(x => x.Notes)
            .MaximumLength(500)
            .WithMessage("Notes must not exceed 500 characters.");

    }
}