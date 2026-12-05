using FluentValidation;
using StockFlowApi.DTOs;

namespace StockFlowApi.Validators
{
    public class ProductCreateDtoValidator : AbstractValidator<ProductCreateDto>
    {
        public ProductCreateDtoValidator()
        {
            RuleFor(x => x.Name)
                .NotEmpty().WithMessage("Product name is required.")
                .MaximumLength(100).WithMessage("Product name cannot exceed 100 characters.");

            RuleFor(x => x.Sku)
                .NotEmpty().WithMessage("Product SKU is required.")
                .MaximumLength(50).WithMessage("Product SKU cannot exceed 50 characters.");

            RuleFor(x=> x.Price)
                .GreaterThan(0)
                .WithMessage("Product price cannot be 0 or negative.");

            RuleFor(x => x.StockQuantity)
                .GreaterThanOrEqualTo(0)
                .WithMessage("Product stock quantity cannot be negative.");
        }
    }
}
