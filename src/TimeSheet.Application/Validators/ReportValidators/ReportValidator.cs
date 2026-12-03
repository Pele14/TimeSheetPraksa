using FluentValidation;
using TimeSheet.Application.Report.Queries.Getreport;

namespace TimeSheet.Application.Validators.ReportValidators;

public class GetReportValidator : AbstractValidator<GetReportQuery>
{
    public GetReportValidator()
    {
        RuleFor(x => x.Request.EndDate)
        .GreaterThanOrEqualTo(x => x.Request.StartDate)
        .When(x => x.Request.StartDate.HasValue && x.Request.EndDate.HasValue)
        .WithMessage("End date must be on or after start date");


    }


}