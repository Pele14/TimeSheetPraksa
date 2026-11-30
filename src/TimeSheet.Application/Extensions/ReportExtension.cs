using TimeSheet.Application.Requests.RepostRequest;
using TimeSheet.Core.Reports;

namespace TimeSheet.Application.Extensions;

public static class ReportMapper
{
        public static ReportFilter ToFilter(this GetReportRequest request) => new()
        {
            TeamMemberId=request.TeamMemberid,
            ClientId=request.ClientId,
            ProjectId=request.ProjectId,
            CategoryId=request.CategoryId,
            StartDate=request.StartDate,
            EndDate=request.EndDate
        };
    }
