using FluentValidation;
using TnEcoffe.Application.Dtos.Common;

namespace TnEcoffe.Application.Validators.Common;

internal sealed class LookupRequestValidator : AbstractValidator<LookupRequest>
{
    public LookupRequestValidator()
    {
        RuleFor(x => x.Code)
            .Must(code => !string.IsNullOrWhiteSpace(code)).WithMessage("Vui lòng nhập mã.")
            .MaximumLength(20).WithMessage("Mã không hợp lệ.");

        RuleFor(x => x.Phone).Phone();
    }
}
