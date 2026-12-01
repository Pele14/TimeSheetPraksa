using System.Net;
using System.Net.Http.Json;
using Reporting.Application.Abstractions;
using Reporting.Application.Models;
using Reporting.Application.Requests;

namespace Reporting.Infrastructure.Http;

public class TimeSheetApiClient : ITimeSheetApiClient
{
    private readonly HttpClient Http;

    public TimeSheetApiClient(HttpClient http)
    {
        Http = http;
    }

    public Task<ProjectModel?> GetProjectAsync(Guid id, CancellationToken cancellationToken)
        => GetOrNullAsync<ProjectModel>($"api/Project/{id}", cancellationToken);

    public Task<ClientModel?> GetClientAsync(Guid id, CancellationToken cancellationToken)
        => GetOrNullAsync<ClientModel>($"api/Client/{id}", cancellationToken);

    public Task<TeamMemberModel?> GetTeamMemberAsync(Guid id, CancellationToken cancellationToken)
        => GetOrNullAsync<TeamMemberModel>($"api/teammembers/{id}", cancellationToken);

    public async Task<List<ProjectModel>> GetProjectsAsync(Guid? clientId, Guid? leadId, CancellationToken cancellationToken)
    {
        var query = new List<string> { "includeInactive=true" };
        if (clientId.HasValue) query.Add($"clientId={clientId}");
        if (leadId.HasValue) query.Add($"leadId={leadId}");

        var result = await Http.GetFromJsonAsync<ProjectsModel>(
            $"api/Project?{string.Join("&", query)}", cancellationToken);

        return result?.Projects ?? new List<ProjectModel>();
    }

    public async Task<ReportModel> GetReportAsync(ReportFilterRequest filter, CancellationToken cancellationToken)
    {
        var query = new List<string>();
        if (filter.TeamMemberId.HasValue) query.Add($"teamMemberId={filter.TeamMemberId}");
        if (filter.ClientId.HasValue) query.Add($"clientId={filter.ClientId}");
        if (filter.ProjectId.HasValue) query.Add($"projectId={filter.ProjectId}");
        if (filter.CategoryId.HasValue) query.Add($"categoryId={filter.CategoryId}");
        if (filter.StartDate.HasValue) query.Add($"startDate={filter.StartDate:yyyy-MM-dd}");
        if (filter.EndDate.HasValue) query.Add($"endDate={filter.EndDate:yyyy-MM-dd}");

        var url = query.Count > 0 ? $"api/Report?{string.Join("&", query)}" : "api/Report";

        return await Http.GetFromJsonAsync<ReportModel>(url, cancellationToken)
            ?? new ReportModel();
    }

    private async Task<T?> GetOrNullAsync<T>(string url, CancellationToken cancellationToken) where T : class
    {
        var response = await Http.GetAsync(url, cancellationToken);

        if (response.StatusCode == HttpStatusCode.NotFound)
            return null;

        response.EnsureSuccessStatusCode();

        return await response.Content.ReadFromJsonAsync<T>(cancellationToken);
    }
}