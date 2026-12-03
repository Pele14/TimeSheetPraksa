using Reporting.Application.Abstractions;
using Reporting.Application.Exceptions;
using Reporting.Application.Mappers;
using Reporting.Application.Requests;
using Reporting.Application.Responses;

namespace Reporting.Application.Services;

public class ReportingService : IReportingService
{
    private readonly ITimeSheetApiClient TimeSheetApi;

    public ReportingService(ITimeSheetApiClient timeSheetApi)
    {
        TimeSheetApi = timeSheetApi;
    }

    public async Task<ClientReportResponse> GetClientReportAsync(Guid clientId, CancellationToken cancellationToken)
    {
        var client = await TimeSheetApi.GetClientAsync(clientId, cancellationToken)
            ?? throw new NotFoundException("Client not found");

        var projects = await TimeSheetApi.GetProjectsAsync(clientId, null, cancellationToken);

        return new ClientReportResponse
        {
            Client = client.ToSummary(),
            Projects = projects.Select(p => p.ToSummary()).ToList()
        };
    }

    public async Task<LeadReportResponse> GetLeadReportAsync(Guid leadId, CancellationToken cancellationToken)
    {
        var lead = await TimeSheetApi.GetTeamMemberAsync(leadId, cancellationToken)
            ?? throw new NotFoundException("Team member not found");

        var projects = await TimeSheetApi.GetProjectsAsync(null, leadId, cancellationToken);

        return new LeadReportResponse
        {
            Lead = lead.ToSummary(),
            Projects = projects.Select(p => p.ToSummary()).ToList()
        };
    }

    public async Task<ProjectReportResponse> GetProjectReportAsync(Guid projectId, CancellationToken cancellationToken)
    {
        var project = await TimeSheetApi.GetProjectAsync(projectId, cancellationToken)
            ?? throw new NotFoundException("ProjectNotFound");
        var client = await TimeSheetApi.GetClientAsync(project.ClientId, cancellationToken);
        var lead = await TimeSheetApi.GetTeamMemberAsync(project.LeadId, cancellationToken);
        var report = await TimeSheetApi.GetReportAsync(new ReportFilterRequest { ProjectId = projectId }, cancellationToken);
        var members = report.Items
            .GroupBy(i => new { i.TeamMemberId, i.TeamMemberName })
            .Select(g => new ProjectMemberResponse
            {
                TeamMemberId = g.Key.TeamMemberId,
                Name = g.Key.TeamMemberName,
                TotalHours = g.Sum(i => i.Time),
                IsLead = g.Key.TeamMemberId == project.LeadId
            })
            .OrderByDescending(m => m.IsLead)
            .ThenBy(m => m.Name)
            .ToList();

        if (lead is not null && members.All(m => !m.IsLead))
        {
            members.Insert(0, new ProjectMemberResponse
            {
                TeamMemberId = lead.Id,
                Name = lead.Name,
                TotalHours = 0,
                IsLead = true
            });

        }

        return new ProjectReportResponse
        {
            Project = project.ToSummary(),
            Client = client?.ToSummary(),
            Lead = lead?.ToSummary(),
            Members = members,
            TotalHours = report.Total

        };
    }

    public async Task<ReportResponse> GetReportAsync(ReportFilterRequest filter, CancellationToken cancellationToken)
    {
        var report = await TimeSheetApi.GetReportAsync(filter, cancellationToken);

        return new ReportResponse
        {
            Total = report.Total,
            Items = report.Items.Select(r => r.ToResponse()).ToList()
        };
    }
}