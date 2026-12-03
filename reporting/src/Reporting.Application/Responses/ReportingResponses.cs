namespace Reporting.Application.Responses;

public class ReportResponse
{
    public double Total { get; set; }
    public List<ReportItemResponse> Items { get; set; } = new();

}

public class ReportItemResponse
{
    public DateOnly Date { get; set; }
    public string TeamMemberName { get; set; } = string.Empty;
    public string ClientName { get; set; } = string.Empty;
    public string ProjectName { get; set; } = string.Empty;
    public string CategoryName { get; set; } = string.Empty;
    public string? Description { get; set; }
    public double Time { get; set; }
}

public class ProjectReportResponse
{
    public ProjectSummaryResponse Project { get; set; } = new();
    public ClientSummaryResponse? Client { get; set; }
    public TeamMemberSummaryResponse? Lead { get; set; }
    public List<ProjectMemberResponse> Members { get; set; } = new();
    public double TotalHours { get; set; }
}

public class ClientReportResponse
{
    public ClientSummaryResponse Client { get; set; } = new();
    public List<ProjectSummaryResponse> Projects { get; set; } = new();
}

public class LeadReportResponse
{
    public TeamMemberSummaryResponse Lead { get; set; } = new();
    public List<ProjectSummaryResponse> Projects { get; set; } = new();
}