using FluentValidation;
using ECommerceAPI.Common.DTOs.Order;

namespace ECommerceAPI.BLL.Validators.Order;

public class PlaceOrderValidator : AbstractValidator<PlaceOrderDto>
{
    public PlaceOrderValidator()
    {
        RuleFor(x => x.ShippingAddress)
            .NotEmpty().WithMessage("Shipping address is required when placing an order.")
            .MaximumLength(500).WithMessage("Shipping address must not exceed 500 characters.");
    }
}
