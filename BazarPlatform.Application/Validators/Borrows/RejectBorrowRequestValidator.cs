using BazarPlatform.Application.DTOs.Borrow.requests;
using BazarPlatform.Core.Enums;
using FluentValidation;

namespace BazarPlatform.Application.Validators.Borrows;

public class RejectBorrowRequestValidator : AbstractValidator<RejectBorrowRequest>
{
    public  RejectBorrowRequestValidator()
    {

        RuleFor(x=>x.Notes).Cascade(CascadeMode.Stop)
            .NotEmpty().WithMessage("Notes is required")
            .MaximumLength(500).WithMessage("Notes must not exceed 500 characters");

        RuleFor(x => x.NewCopyStatus)
            .Must(s =>
                s == null ||
                s == BookCopyStatus.Available ||
                s == BookCopyStatus.Damaged ||
                s == BookCopyStatus.Lost)
            .WithMessage("NewCopyStatus must be Available, Damaged or Lost");

    }
}