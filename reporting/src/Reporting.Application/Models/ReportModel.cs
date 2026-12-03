namespace Reporting.Application.Models;

public class ReportModel
{
    public double Total { get; set; }
    public List<ReportItemModel> Items { get; set; } = new();
}


public class ReportItemModel
{
    public DateOnly Date { get; set; }
    public Guid TeamMemberId { get; set; }
    public string TeamMemberName { get; set; } = string.Empty;
    public string ClientName { get; set; } = string.Empty;
    public string ProjectName { get; set; } = string.Empty;
    public string CategoryName { get; set; } = string.Empty;
    public string? Description { get; set; }
    public double Time { get; set; }
}