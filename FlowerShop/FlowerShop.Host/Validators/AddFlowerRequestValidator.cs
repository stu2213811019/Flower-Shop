using FlowerShop.Models.Requests;
using FluentValidation;

namespace FlowerShop.Host.Validators
{
    public class AddFlowerRequestValidator : AbstractValidator<AddFlowerRequest>
    {
        public AddFlowerRequestValidator()
        {
            RuleFor(x => x.Name)
                .NotEmpty()
                .MinimumLength(2)
                .MaximumLength(50);

            RuleFor(x => x.Color)
                .NotEmpty()
                .MinimumLength(3)
                .MaximumLength(30);

            RuleFor(x => x.BasePrice)
                .GreaterThan(0);

            RuleFor(x => x.QuantityInStock)
                .GreaterThanOrEqualTo(0);
        }
    }
}
