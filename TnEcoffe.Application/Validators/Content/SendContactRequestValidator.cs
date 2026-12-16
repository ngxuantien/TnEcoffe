using FluentValidation;
using TnEcoffe.Application.Dtos.Content;

namespace TnEcoffe.Application.Validators.Content;

internal sealed class SendContactRequestValidator : AbstractValidator<SendContactRequest>
{
    public SendContactRequestValidator()
    {
        RuleFor(x => x.Name).CustomerName();
        RuleFor(x => x.Phone).Phone();

        RuleFor(x => x.Email)
            .EmailAddress().WithMessage("Email không hợp lệ.")
            .MaximumLength(254).WithMessage("Email quá dài.")
            .When(x => !string.IsNullOrWhiteSpace(x.Email));

        RuleFor(x => x.Topic).IsInEnum().WithMessage("Chủ đề không hợp lệ.");

        RuleFor(x => x.Message)
            .Must(m => !string.IsNullOrWhiteSpace(m)).WithMessage("Vui lòng nhập nội dung.")
            .MaximumLength(2000).WithMessage("Nội dung tối đa 2000 ký tự.");
    }
}
