using FluentValidation;
using ProductManagement.Application.Commands.Products;

namespace ProductManagement.Application.Validators.Products;

public class CreateProductCommandValidator
    : AbstractValidator<CreateProductCommand>
{
    public CreateProductCommandValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty()
            .WithMessage("Product name is required.")
            .MinimumLength(3)
            .WithMessage("Product name must contain at least 3 characters.")
            .MaximumLength(100)
            .WithMessage("Product name cannot exceed 100 characters.")
            .Must(name => !name.Equals(
                "Forbidden",
                StringComparison.OrdinalIgnoreCase))
            .WithMessage("This product name is not allowed.");

        RuleFor(x => x.Description)
            .MaximumLength(500)
            .WithMessage("Description cannot exceed 500 characters.");

        RuleFor(x => x.Price)
            .GreaterThan(0)
            .WithMessage("Price must be greater than zero.");

        RuleFor(x => x.StockQuantity)
            .GreaterThanOrEqualTo(0)
            .WithMessage("Stock quantity cannot be negative.");
    }
}

