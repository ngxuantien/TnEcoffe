using FluentValidation;
using TnEcoffe.Application.Dtos.Identity;

namespace TnEcoffe.Application.Validators.Identity;

internal sealed class CreateStaffRequestValidator : AbstractValidator<CreateStaffRequest>
{
    public CreateStaffRequestValidator()
    {
        RuleFor(x => x.FullName).CustomerName();
        RuleFor(x => x.Email).AccountEmail();
    }
}
