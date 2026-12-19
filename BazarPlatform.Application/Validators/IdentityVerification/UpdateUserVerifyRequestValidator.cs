using BazarPlatform.Application.DTOs.IdentityVerification.Requests;
using FluentValidation;

namespace BazarPlatform.Application.Validators.IdentityVerification;

public class UpdateUserVerifyRequestValidator : AbstractValidator<UpdateUserVerifyRequest>
{
    public UpdateUserVerifyRequestValidator()
    {
        RuleFor(x => x.VerificationId).NotEmpty().WithMessage("VerificationId is required");
        RuleFor(x => x.VerificationStatus)
            .IsInEnum()
            .WithMessage("Invalid VerificationStatus");
        
    }
}