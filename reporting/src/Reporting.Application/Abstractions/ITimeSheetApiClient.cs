
using Reporting.Application.Models;
using Reporting.Application.Requests;

namespace Reporting.Application.Abstractions;

public interface ITimeSheetApiClient
{
    Task<ProjectModel?> GetProjectAsync(Guid id, CancellationToken cancellationToken);
    Task<ClientModel?> GetClientAsync(Guid id, CancellationToken cancellationToken);
    Task<TeamMemberModel?> GetTeamMemberAsync(Guid id, CancellationToken cancellationToken);
    Task<List<ProjectModel>> GetProjectsAsync(Guid? clientId, Guid? leadId, CancellationToken cancellationToken);
    Task<ReportModel> GetReportAsync(ReportFilterRequest request, CancellationToken cancellationToken);

}