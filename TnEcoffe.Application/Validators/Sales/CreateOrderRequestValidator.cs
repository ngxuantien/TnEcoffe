using FluentValidation;
using TnEcoffe.Application.Common;
using TnEcoffe.Application.Dtos.Sales;

namespace TnEcoffe.Application.Validators.Sales;

internal sealed class CreateOrderRequestValidator : AbstractValidator<CreateOrderRequest>
{
    private const int MaxItems = 100;
    private const int MaxQuantity = 99;

    public CreateOrderRequestValidator()
    {
        RuleFor(x => x.CustomerName).CustomerName();
        RuleFor(x => x.Phone).Phone();
        RuleFor(x => x.Note).MaximumLength(300).WithMessage("Ghi chú tối đa 300 ký tự.");

        RuleFor(x => x.PickupTime)
            .Must(time => VietnamTime.TryParseTime(time, out _)).WithMessage("Giờ lấy không hợp lệ.")
            .When(x => x.PickupDate is not null || x.PickupTime is not null);

        RuleFor(x => x.PickupDate)
            .NotNull().WithMessage("Vui lòng chọn ngày lấy.")
            .When(x => x.PickupTime is not null);

        RuleFor(x => x.Items)
            .Cascade(CascadeMode.Stop)
            .NotEmpty().WithMessage("Giỏ hàng đang trống.")
            .Must(items => items.Count <= MaxItems).WithMessage($"Đơn hàng tối đa {MaxItems} dòng.");

        RuleForEach(x => x.Items)
            .NotNull().WithMessage("Dòng hàng không hợp lệ.")
            .ChildRules(item =>
            {
                item.RuleFor(i => i.VariantId).NotEmpty().WithMessage("Thiếu mã size.");
                item.RuleFor(i => i.Quantity)
                    .InclusiveBetween(1, MaxQuantity).WithMessage($"Số lượng phải từ 1 đến {MaxQuantity}.");
                item.RuleFor(i => i.Note).MaximumLength(200).WithMessage("Ghi chú món tối đa 200 ký tự.");
            });
    }
}
