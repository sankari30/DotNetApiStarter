using DotNetApiStarter.Api.Models.Product;
using FluentValidation;

namespace DotNetApiStarter.Api.Models.Validators
{
    public class ProductCreateValidator : AbstractValidator<ProductDto>
    {
        public ProductCreateValidator()
        {
            RuleFor(x => x.Name)
                .NotEmpty().WithMessage("Name is required");

            RuleFor(x => x.Price)
                .GreaterThan(0).WithMessage("Price must be greater than 0");
        }
    }
}
