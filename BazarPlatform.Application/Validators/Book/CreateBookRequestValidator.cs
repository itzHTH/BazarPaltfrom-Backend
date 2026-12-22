using BazarPlatform.Application.DTOs.Book.Requests;
using FluentValidation;

namespace BazarPlatform.Application.Validators.Book;

public class CreateBookRequestValidator
    : AbstractValidator<CreateBookRequest>
{
    public CreateBookRequestValidator()
    {
        RuleFor(x => x.Title)
            .NotEmpty()
            .WithMessage("Title is required.");

        RuleFor(x => x.Description)
            .NotNull()
            .WithMessage("Description cannot be null.");

        RuleFor(x => x.Price)
            .Cascade(CascadeMode.Stop)
            .NotEmpty()
            .WithMessage("Price cannot be empty.")
            .GreaterThanOrEqualTo(0)
            .WithMessage("Price cannot be negative.");

        RuleFor(x => x.PublishYear)
            .Cascade(CascadeMode.Stop)
            .Must(year => !year.HasValue || year.Value > 0)
            .WithMessage("Invalid Publish Year.");
        
        RuleFor(x => x.CanBorrow)
            .NotEmpty()
            .WithMessage("CanBorrow is required.");

        RuleFor(x => x.CategoryId)
            .NotEmpty()
            .WithMessage("CategoryId is required.");

        RuleFor(x => x.PublisherId)
            .NotEmpty()
            .WithMessage("PublisherId is required.");

        RuleFor(x => x.AuthorsId)
            .NotNull()
            .WithMessage("Authors list cannot be null.");

        RuleForEach(x => x.AuthorsId)
            .NotEqual(Guid.Empty)
            .WithMessage("Invalid Author Id.")
            .When(x => x.AuthorsId is not null);

     
    }
}