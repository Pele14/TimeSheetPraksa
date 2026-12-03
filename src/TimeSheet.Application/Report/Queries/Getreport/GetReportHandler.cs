
using MediatR;
using TimeSheet.Application.Extensions;
using TimeSheet.Application.Report.Queries.Getreport;
using TimeSheet.Application.Responses.RepostResponses;
using TimeSheet.Core.Reports;
using TimeSheet.Core.Repositories;

public class GetReportHandler : IRequestHandler<GetReportQuery, ReportResponse>
{
    private readonly IReportRepository ReportRepository;

    public GetReportHandler(IReportRepository reportRepository)
    {
        ReportRepository = reportRepository;
    }
    public async Task<ReportResponse> Handle(GetReportQuery query, CancellationToken cancellationToken)
    {
        var request = query.Request;


        var items = await ReportRepository.GetReportAsync(request.ToFilter());

        return new ReportResponse
        {
            Total = items.Sum(i => i.Time),
            Items = items.Select(i => new ReportItemResponse
            {
                Date = i.Date,
                TeamMemberName = i.TeamMemberName,
                ClientName = i.ClientName,
                ProjectName = i.ProjectName,
                CategoryName = i.CategoryName,
                Description = i.Description,
                Time = i.Time,
                TeamMemberId = i.TeamMemberId
            }).ToList()
        };
    }
}