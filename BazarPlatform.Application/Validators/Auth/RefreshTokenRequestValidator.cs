using BazarPlatform.Application.DTOs.Auth;
using FluentValidation;

namespace BazarPlatform.Application.Validators.Auth;

public class RefreshTokenRequestValidator : AbstractValidator<RefreshTokenRequest>
{

    public RefreshTokenRequestValidator()
    {
        RuleFor(x => x.RefreshToken).NotEmpty().WithMessage("The RefreshToken Can Not Be Empty");

    }
    
}