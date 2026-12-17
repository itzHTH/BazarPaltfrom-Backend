using BazarPlatform.Application.DTOs.Auth;
using FluentValidation;

namespace BazarPlatform.Application.Validators.Auth;

public class RegisterRequestValidator : AbstractValidator<RegisterRequest>
{
    
    public RegisterRequestValidator()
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
        
        RuleFor(x => x.ConfirmPassword)
            .Cascade(CascadeMode.Stop)
            .NotEmpty().WithMessage("The Confirm Password Can Not Be Empty")
            .Equal(x => x.Password).WithMessage("The Passwords Does Not Match");

        RuleFor(x => x.Firstname).NotEmpty().WithMessage("The First Name Can Not Be Empty");
        RuleFor(x => x.Lastname).NotEmpty().WithMessage("The Last Name Can Not Be Empty");

        RuleFor(x => x.PhoneNumber)
            .Cascade(CascadeMode.Stop)
            .NotEmpty().WithMessage("The Phone Number Can Not Be Empty")
            .Matches(@"^07[5-9]\d{8}$").WithMessage("The Phone Number is Not Valid");

    }
}