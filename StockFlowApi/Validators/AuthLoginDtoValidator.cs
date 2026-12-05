using FluentValidation;
using StockFlowApi.DTOs;

namespace StockFlowApi.Validators
{
    public class AuthLoginDtoValidator :AbstractValidator<AuthLoginDto>
    {
        public AuthLoginDtoValidator()
        {
            RuleFor(x => x.UserName)
                .NotEmpty().WithMessage("Username is required.")
                .MaximumLength(50).WithMessage("Username cannot exceed 50 characters.");

            RuleFor(x => x.Password)
               .NotEmpty().WithMessage("Password is required.")
               .MaximumLength(100).WithMessage("Password cannot exceed 100 characters.");
        }
    }
}
