using FluentValidation;
using System;
using System.Collections.Generic;
using System.Text;
using TnEcoffe.Application.Dtos.Cart;

namespace TnEcoffe.Application.Validators.Cart;

internal class CartQuoteRequestValidator : AbstractValidator<CartQuoteRequest>
{
    private const int MaxItems = 100;
    private const int MaxQuantity = 99;

    public CartQuoteRequestValidator()
    {
        RuleFor(x => x.Items)
            .Cascade(CascadeMode.Stop)
            .NotEmpty().WithMessage("Giỏ hàng đang trống")
            .Must(item => item.Count <= MaxItems).WithMessage($"Giỏ hàng tối đa {MaxItems} dòng");

        RuleForEach(x => x.Items)
            .NotNull().WithMessage("Dòng giỏ hàng không hợp lệ.")
            .ChildRules(item =>
            {
                item.RuleFor(i => i.VariantId)
                    .NotEmpty().WithMessage("Thiếu mã size.");

                item.RuleFor(i => i.Quantity)
                    .InclusiveBetween(1, MaxQuantity).WithMessage($"Số lượng phải từ 1 đến {MaxQuantity}.");
            });
    }
}
