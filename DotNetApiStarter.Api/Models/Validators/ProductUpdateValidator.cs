using DotNetApiStarter.Api.Models.Product;
using FluentValidation;

namespace DotNetApiStarter.Api.Models.Validators
{
    public class ProductUpdateValidator : AbstractValidator<ProductDto>
    {
        public ProductUpdateValidator()
        {
            RuleFor(x => x.Name)
                .NotEmpty().WithMessage("Name is required");

            RuleFor(x => x.Price)
                .GreaterThan(0).WithMessage("Price must be greater than 0");
        }
    }
}
