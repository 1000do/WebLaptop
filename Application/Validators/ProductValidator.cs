using Application.Common.DTOs;
using FluentValidation;

namespace Application.Validators;
public class CreateProductValidator : AbstractValidator<ProductCreateDto>
{
    public CreateProductValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty();

        RuleFor(x => x.Price)
            .GreaterThan(0);
    }
}
