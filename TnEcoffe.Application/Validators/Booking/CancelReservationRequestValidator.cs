using FluentValidation;
using TnEcoffe.Application.Common;
using TnEcoffe.Application.Dtos.Booking;

namespace TnEcoffe.Application.Validators.Booking;

internal sealed class CancelReservationRequestValidator : AbstractValidator<CancelReservationRequest>
{
    public CancelReservationRequestValidator()
    {
        RuleFor(x => x.Code)
            .Must(code => !string.IsNullOrWhiteSpace(code)).WithMessage("Vui lòng nhập mã đặt bàn.")
            .MaximumLength(20).WithMessage("Mã không hợp lệ.")
            .Must(PlainText.IsSingleLine).WithMessage("Mã không hợp lệ.");

        RuleFor(x => x.Phone).Phone();
    }
}
