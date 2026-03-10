using FluentValidation;
using AltioraPizza.Application.DTOs.Orders;

namespace AltioraPizza.Application.Validators.Orders;

public class OrderRequestValidator : AbstractValidator<OrderRequest>
{
    public OrderRequestValidator()
    {
        RuleFor(x => x.CustomerId)
            .GreaterThan(0).WithMessage("A valid Customer ID is required");

        RuleFor(x => x.IdempotencyKey)
            .NotEmpty().WithMessage("Idempotency key is required to prevent duplciate order.")
            .MaximumLength(100);

        RuleFor(x => x.Items)
            .NotEmpty().WithMessage("An order must contain at least one item");

        //Rule For each item in the collection
        RuleForEach(x => x.Items).ChildRules(item =>
        {
            item.RuleFor(i => i.PizzaId)
                .GreaterThan(0).WithMessage("Invalid Pizza Id");
            item.RuleFor(i => i.Quantity)
                .InclusiveBetween(1, 10).WithMessage("Quantity per pizza must be between 1 and 10");
        });
    }
}