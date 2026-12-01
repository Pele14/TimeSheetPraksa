using Reporting.Application.Requests;
using Reporting.Application.Responses;

namespace Reporting.Application.Services;

public interface IReportingService
{
    Task<ReportResponse> GetReportAsync(ReportFilterRequest filter, CancellationToken cancellationToken);
    Task<ProjectReportResponse> GetProjectReportAsync(Guid projectId, CancellationToken cancellationToken);
    Task<ClientReportResponse> GetClientReportAsync(Guid clientId, CancellationToken cancellationToken);
    Task<LeadReportResponse> GetLeadReportAsync(Guid leadId, CancellationToken cancellationToken);

}