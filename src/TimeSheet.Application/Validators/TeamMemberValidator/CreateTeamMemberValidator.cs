using FluentValidation;
using TimeSheet.Application.TeamMember.Commands.CreateTeamMember;

namespace TimeSheet.Application.Validators.TeamMemberValidators;

public class CreateTeamMemberValidator : AbstractValidator<CreateTeamMemberCommand>
{
    public CreateTeamMemberValidator()
    {
        RuleFor(x => x.Request.Name)
            .NotEmpty().WithMessage("Name is required")
            .MaximumLength(50).WithMessage("Name cannot be longer than 50 characters");

        RuleFor(x => x.Request.Username)
            .NotEmpty().WithMessage("Username is required")
            .Length(3, 50).WithMessage("Username must be between 3 and 50 characters")
            .Matches(@" ^[a-zA-Z0-9._]+$").WithMessage("Username can only contain letters, digits, '.' and '_'");

        RuleFor(x => x.Request.Email)
            .NotEmpty().WithMessage("Email is required")
            .EmailAddress().WithMessage("Email is not valid")
            .MaximumLength(100).WithMessage("Email cannot be longer then 100 Characters");

        RuleFor(x => x.Request.Password)
            .NotEmpty().WithMessage("Password is required")
            .MinimumLength(8).WithMessage("Password must be at least 8 characters long")
            .Matches("[A-Z]").WithMessage("Password must contain at least one uppercase letter")
            .Matches("[a-z]").WithMessage("Password must contain at least one lowercase letter")
            .Matches("[0-9]").WithMessage("Password must contain at least one digit")
            .MaximumLength(50).WithMessage("Password cannot be longer then 50 characters");

        RuleFor(x => x.Request.HoursPerWeek)
            .InclusiveBetween(1, 60).WithMessage("Hours per week must be between 1 and 60");

        RuleFor(x => x.Request.Role)
            .IsInEnum().WithMessage("Role is not valid");

        RuleFor(x => x.Request.Status)
            .IsInEnum().WithMessage("Status is not valid");
    }


}