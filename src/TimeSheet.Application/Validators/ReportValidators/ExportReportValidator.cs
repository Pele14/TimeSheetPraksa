using System.Data;
using FluentValidation;
using TimeSheet.Application.Report.Queries.ExportReport;

namespace TimeSheet.Application.Validators.ReportValidators;

public class ExportReportValidator : AbstractValidator<ExportReportQuery>
{
    public ExportReportValidator()
    {
        RuleFor(x => x.Request.EndDate)
            .GreaterThanOrEqualTo(x => x.Request.StartDate)
            .When(x => x.Request.StartDate.HasValue && x.Request.EndDate.HasValue)
            .WithMessage("End date be after start date");
        RuleFor(x => x.Format)
            .IsInEnum().WithMessage("Export format must be in Excel or Pdf");
    }
}