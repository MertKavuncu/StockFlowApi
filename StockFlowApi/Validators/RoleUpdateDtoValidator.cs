using FluentValidation;
using StockFlowApi.DTOs;

namespace StockFlowApi.Validators
{
    public class RoleUpdateDtoValidator : AbstractValidator<RoleUpdateDto>
    {
        public RoleUpdateDtoValidator()
        {
            RuleFor(x => x.Role)
               .NotEmpty().WithMessage("Role is required.")
               .MaximumLength(50).WithMessage("Role cannot exceed 50 characters.");
        }
    }
}
