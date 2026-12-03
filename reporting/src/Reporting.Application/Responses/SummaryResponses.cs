namespace Reporting.Application.Responses;

public class ProjectSummaryResponse
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Descripton { get; set; }
    public string Status { get; set; } = string.Empty;
    public string ClientName { get; set; } = string.Empty;

}

public class ClientSummaryResponse
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public string City { get; set; } = string.Empty;
    public string Zip { get; set; } = string.Empty;
    public string Country { get; set; } = string.Empty;
}

public class TeamMemberSummaryResponse
{
    public Guid id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Role { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
}

public class ProjectMemberResponse
{
    public Guid TeamMemberId { get; set; }
    public string Name { get; set; } = string.Empty;
    public double TotalHours { get; set; }
    public bool IsLead { get; set; }
}
