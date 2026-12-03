using System.Data;
using FluentValidation;
using TimeSheet.Application.TeamMember.Commands.UpdateTeamMember;

namespace TimeSheet.Application.Validators.TeamMemberValidators;

public class UpdateTeamMemberValidator : AbstractValidator<UpdateTeamMemberCommand>
{
    public UpdateTeamMemberValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty().WithMessage("Team member id is required");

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

        RuleFor(x => x.Request.HoursPerWeek)
            .InclusiveBetween(1, 60).WithMessage("Hours per week must be between 1 and 60");

        RuleFor(x => x.Request.Role)
            .IsInEnum().WithMessage("Role is not valid");

        RuleFor(x => x.Request.Status)
            .IsInEnum().WithMessage("Status is not valid");
    }


}