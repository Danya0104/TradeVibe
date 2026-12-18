using FluentValidation;
using TradeVibe.API.Dtos.Products;

namespace TradeVibe.API.Validators
{
    public class CreateProductValidator : AbstractValidator<CreateProductDto>
    {
        public CreateProductValidator()
        {
            RuleFor(x => x.CategoryId).GreaterThan(0);
            RuleFor(x => x.SKU).NotEmpty().MaximumLength(50);
            RuleFor(x => x.ProductName).NotEmpty().MaximumLength(200);
            RuleFor(x => x.Price).GreaterThan(0);
            RuleFor(x => x.DiscountPrice)
                .LessThan(x => x.Price)
                .When(x => x.DiscountPrice.HasValue)
                .WithMessage("Discount price must be less than the regular price.");
            RuleFor(x => x.StockQuantity).GreaterThanOrEqualTo(0);

            RuleForEach(x => x.Images).ChildRules(img =>
            {
                img.RuleFor(i => i.ImageUrl).NotEmpty().MaximumLength(500);
            });

            RuleForEach(x => x.Attributes).ChildRules(attr =>
            {
                attr.RuleFor(a => a.AttributeName).NotEmpty();
                attr.RuleFor(a => a.AttributeValue).NotEmpty();
            });
        }
    }
}