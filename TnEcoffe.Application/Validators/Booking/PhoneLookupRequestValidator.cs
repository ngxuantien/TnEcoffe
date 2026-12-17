using FluentValidation;
using TnEcoffe.Application.Dtos.Booking;

namespace TnEcoffe.Application.Validators.Booking;

internal sealed class PhoneLookupRequestValidator : AbstractValidator<PhoneLookupRequest>
{
    public PhoneLookupRequestValidator() => RuleFor(x => x.Phone).Phone();
}
