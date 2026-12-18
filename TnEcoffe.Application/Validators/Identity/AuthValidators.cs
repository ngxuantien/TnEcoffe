using FluentValidation;
using TnEcoffe.Application.Dtos.Identity;

namespace TnEcoffe.Application.Validators.Identity;

internal static class AccountRules
{
    public const int PasswordMinLength = 8;
    public const int PasswordMaxLength = 128;

    public static IRuleBuilderOptions<T, string> AccountEmail<T>(this IRuleBuilder<T, string> rule)
        => rule
            .Must(email => !string.IsNullOrWhiteSpace(email)).WithMessage("Vui lòng nhập email.")
            .MaximumLength(256).WithMessage("Email tối đa 256 ký tự.")
            .EmailAddress().WithMessage("Email không hợp lệ.");

    public static IRuleBuilderOptions<T, string> EnteredPassword<T>(this IRuleBuilder<T, string> rule)
        => rule
            .NotEmpty().WithMessage("Vui lòng nhập mật khẩu.")
            .MaximumLength(PasswordMaxLength).WithMessage($"Mật khẩu tối đa {PasswordMaxLength} ký tự.");

    public static IRuleBuilderOptions<T, string> NewPassword<T>(this IRuleBuilder<T, string> rule)
        => rule
            .EnteredPassword()
            .MinimumLength(PasswordMinLength).WithMessage($"Mật khẩu tối thiểu {PasswordMinLength} ký tự.");

    public static bool DiffersFromEmail(string password, string email)
        => !string.Equals(password.Trim(), email.Trim(), StringComparison.OrdinalIgnoreCase);
}

internal sealed class SetupRequestValidator : AbstractValidator<SetupRequest>
{
    public SetupRequestValidator()
    {
        RuleFor(x => x.SetupCode)
            .NotEmpty().WithMessage("Vui lòng nhập mã cài đặt.")
            .MaximumLength(20).WithMessage("Mã cài đặt không đúng.");
        RuleFor(x => x.FullName).CustomerName();
        RuleFor(x => x.Email).AccountEmail();
        RuleFor(x => x.Password)
            .NewPassword()
            .Must((request, password) => AccountRules.DiffersFromEmail(password, request.Email))
            .WithMessage("Mật khẩu không được trùng email.");
    }
}

internal sealed class LoginRequestValidator : AbstractValidator<LoginRequest>
{
    public LoginRequestValidator()
    {
        RuleFor(x => x.Email)
            .NotEmpty().WithMessage("Vui lòng nhập email.")
            .MaximumLength(256).WithMessage("Email tối đa 256 ký tự.");
        RuleFor(x => x.Password).EnteredPassword();
    }
}

internal sealed class ChangePasswordRequestValidator : AbstractValidator<ChangePasswordRequest>
{
    public ChangePasswordRequestValidator()
    {
        RuleFor(x => x.CurrentPassword).EnteredPassword();
        RuleFor(x => x.NewPassword)
            .NewPassword()
            .NotEqual(x => x.CurrentPassword).WithMessage("Mật khẩu mới phải khác mật khẩu hiện tại.");
    }
}
