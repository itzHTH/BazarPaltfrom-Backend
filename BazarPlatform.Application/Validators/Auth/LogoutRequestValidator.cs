using BazarPlatform.Application.DTOs.Auth;
using FluentValidation;

namespace BazarPlatform.Application.Validators.Auth;

public class LogoutRequestValidator : AbstractValidator<LogoutRequest>
{

   public LogoutRequestValidator()
    {
        
        RuleFor(x => x.RefreshToken).NotEmpty().WithMessage("The RefreshToken Can Not Be Empty");
        
    }
    
}