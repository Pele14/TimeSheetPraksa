using FluentValidation;
using TimeSheet.Application.Client.Commands.CreateClient;
using TimeSheet.Application.TimeEntry.Commands.CreateTimeEntry;

namespace TimeSheet.Application.Validators.TimeEntryValidators;


public class CreateTimeEntryValidator : AbstractValidator<CreateTimeEntryCommand>
{
    public CreateTimeEntryValidator()
    {
        RuleFor(x => x.Request.Date)
            .NotEmpty().WithMessage("Date is required")
            .LessThanOrEqualTo(_ => DateOnly.FromDateTime(DateTime.Today))
            .WithMessage("Date cannot be in the future");

        RuleFor(x => x.Request.Hours)
            .GreaterThan(0).WithMessage("Hours must be greater than 0")
            .LessThanOrEqualTo(8).WithMessage("Hours cannot be greater than 8");

        RuleFor(x => x.Request.Overtime)
            .GreaterThanOrEqualTo(0).WithMessage("Overtime cannot be negative")
            .When(x => x.Request.Overtime.HasValue);

        RuleFor(x => x.Request)
        .Must(r => r.Hours + (r.Overtime ?? 0) <= 24)
        .WithMessage("Hours and overtime together cannot exceed 24");

        RuleFor(x => x.Request.Description)
            .MinimumLength(500).WithMessage("Description cannot be longer then 500 characters");

        RuleFor(x => x.Request.ProjectId)
            .NotEmpty().WithMessage("Project is required");

        RuleFor(x => x.Request.CategoryId)
            .NotEmpty().WithMessage("Category is required");

    }


}