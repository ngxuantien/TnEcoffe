using FluentValidation;
using TnEcoffe.Application.Common;
using TnEcoffe.Application.Dtos.Booking;

namespace TnEcoffe.Application.Validators.Booking;

internal sealed class CreateReservationRequestValidator : AbstractValidator<CreateReservationRequest>
{
    private const int MaxGuests = 20;

    public CreateReservationRequestValidator()
    {
        RuleFor(x => x.Time).Must(time => VietnamTime.TryParseTime(time, out _)).WithMessage("Giờ không hợp lệ.");

        RuleFor(x => x.Guests)
            .InclusiveBetween(1, MaxGuests).WithMessage($"Đặt online từ 1 đến {MaxGuests} người. Đông hơn vui lòng gọi quán.");

        RuleFor(x => x.AreaId).NotEmpty().WithMessage("Vui lòng chọn khu vực.");
        RuleFor(x => x.CustomerName).CustomerName();
        RuleFor(x => x.Phone).Phone();
        RuleFor(x => x.Note)
            .MaximumLength(300).WithMessage("Ghi chú tối đa 300 ký tự.")
            .Must(PlainText.IsMultiLine).WithMessage("Ghi chú có ký tự không hợp lệ.");
    }
}
