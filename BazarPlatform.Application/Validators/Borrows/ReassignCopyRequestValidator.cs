using BazarPlatform.Application.DTOs.Borrow.requests;
using BazarPlatform.Core.Enums;
using FluentValidation;

namespace BazarPlatform.Application.Validators.Borrows;

public class ReassignCopyRequestValidator : AbstractValidator<ReassignCopyRequest>
{

    public ReassignCopyRequestValidator()
    {
        RuleFor(x=>x.NotesForBorrow).Cascade(CascadeMode.Stop)
            .NotEmpty().WithMessage("Notes is required")
            .MaximumLength(500).WithMessage("Notes must not exceed 500 characters");

        RuleFor(x => x.OldCopyStatus)
            .NotEmpty().WithMessage("OldCopyStatus is required")
            .Must(s =>
                s == BookCopyStatus.Damaged ||
                s == BookCopyStatus.Lost)
            .WithMessage("OldCopyStatus must be Damaged or Lost Only");

    }
    
}