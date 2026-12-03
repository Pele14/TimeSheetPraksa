using System.Data;
using FluentValidation;
using TimeSheet.Application.Requests.AuthRequests;

namespace TimeSheet.Application.Validators.AuthValidators;

public class ChangePasswordValidator : AbstractValidator<ChangePasswordRequest>
{
    public ChangePasswordValidator()
    {
        RuleFor(x => x.CurrentPassword)
            .NotEmpty().WithMessage("Current password is required");

        RuleFor(x => x.NewPassword)
            .NotEmpty().WithMessage("Password is required")
            .MinimumLength(8).WithMessage("Password must be at least 8 characters long")
            .Matches("[A-Z]").WithMessage("Password must contain at least one uppercase letter")
            .Matches("[a-z]").WithMessage("Password must contain at least one lowercase letter")
            .Matches("[0-9]").WithMessage("Password must contain at least one digit")
            .MaximumLength(50).WithMessage("Password cannot be longer then 50 characters")
            .NotEqual(x => x.CurrentPassword).WithMessage("New password must be different from the current one");
    }
}