using BazarPlatform.Application.DTOs.Auth;
using FluentValidation;

namespace BazarPlatform.Application.Validators.Auth;

public class LoginRequestValidator : AbstractValidator<LoginRequest>
{

    public LoginRequestValidator()
    {
     
        RuleFor(x => x.Email)
            .Cascade(CascadeMode.Stop)
            .NotEmpty().WithMessage("The Email Can Not Be Empty")
            .EmailAddress().WithMessage("The Email is Not Valid");

        RuleFor(x => x.Password)
            .Cascade(CascadeMode.Stop)
            .NotEmpty().WithMessage("The Password Can Not Be Empty")
            .MinimumLength(8).WithMessage("Password length is Should Be 8 or More")
            .MaximumLength(100).WithMessage("Password length is Long")
            .Matches(@"[A-Z]").WithMessage("Password Must Contain Uppercase At Least One")
            .Matches(@"[a-z]").WithMessage("Password MUST Contain Lowercase At Least One")
            .Matches(@"[0-9]").WithMessage("Password MUST Contain Digit At Least One")
            .Matches(@"[\!\?\*\.\@\#\$]").WithMessage("Password MUST Contain Special Character (!?*.@#$)");
    }
    
}