using FluentValidation;
using TimeSheet.Application.TimeEntry.Queries.GetMonthTimeEntries;

namespace TimeSheet.Application.Validators.TimeEntryValidators;

public class GetTimeEntriesSummaryValidator : AbstractValidator<GetTimeEntriesSummaryQuery>
{
    public GetTimeEntriesSummaryValidator()
    {
        RuleFor(x => x.Request.From)
            .NotEmpty().WithMessage("From os required");
        RuleFor(x => x.Request.To)

            .NotEmpty().WithMessage("To is required")
            .GreaterThanOrEqualTo(x => x.Request.From).WithMessage("TO cannot be before From");

        RuleFor(x => x.Request)
            .Must(r => r.To.DayNumber - r.From.DayNumber <= 42)
            .WithMessage("Pariod canno be longer than 42 days");

    }

}