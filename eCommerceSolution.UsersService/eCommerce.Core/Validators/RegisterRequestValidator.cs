using eCommerce.Core.DTO;
using FluentValidation;

namespace eCommerce.Core.Validators;

public class RegisterRequestValidator : AbstractValidator<RegisterRequest>
{
    public RegisterRequestValidator()
    {
        RuleFor(temp => temp.Email)
            .NotEmpty().WithMessage("Email is required")
            .EmailAddress().WithMessage("Invalid Email Address Format");
            
        RuleFor(temp => temp.Password)
            .NotEmpty().WithMessage("Password is required");
        
        RuleFor(temp => temp.PersonName)
            .NotEmpty().WithMessage("Name is required")
            .MaximumLength(50).WithMessage("Maximum length of Name is 50");
        RuleFor(temp => temp.Gender)
            
            .NotEmpty().WithMessage("Gender is required")
            .IsInEnum().WithMessage("Invalid Gender");
            
    }
}