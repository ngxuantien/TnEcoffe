using FluentValidation;
using TnEcoffe.Application.Common;

namespace TnEcoffe.Application.Validators;

internal static class CustomerRules
{
    public static IRuleBuilderOptions<T, string> CustomerName<T>(this IRuleBuilder<T, string> rule)
        => rule
            .Must(name => !string.IsNullOrWhiteSpace(name)).WithMessage("Vui lòng nhập họ tên.")
            .MaximumLength(100).WithMessage("Họ tên tối đa 100 ký tự.")
            .Must(PlainText.IsSingleLine).WithMessage("Họ tên có ký tự không hợp lệ.");

    public static IRuleBuilderOptions<T, string> Phone<T>(this IRuleBuilder<T, string> rule)
        => rule.Must(PhoneNumber.IsValid).WithMessage("Số điện thoại gồm 10 số, bắt đầu bằng 0.");
}
