using Reporting.Application.Models;
using Reporting.Application.Responses;

namespace Reporting.Application.Mappers;

public static class ReportingMapper
{
    public static ProjectSummaryResponse ToSummary(this ProjectModel p) => new()
    {
        Id = p.Id,
        Name = p.Name,
        Descripton = p.Description,
        Status = p.Status,
        ClientName = p.ClientName
    };

    public static ClientSummaryResponse ToSummary(this ClientModel c) => new()
    {
        Id = c.Id,
        Name = c.Name,
        Address = c.Address,
        City = c.City,
        Zip = c.Zip,
        Country = c.Country
    };
    public static TeamMemberSummaryResponse ToSummary(this TeamMemberModel m) => new()
    {
        id = m.Id,
        Name = m.Name,
        Email = m.Email,
        Role = m.Role,
        Status = m.Status
    };

    public static ReportItemResponse ToResponse(this ReportItemModel r) => new()
    {
        Date = r.Date,
        TeamMemberName = r.TeamMemberName,
        ClientName = r.ClientName,
        ProjectName = r.ProjectName,
        CategoryName = r.CategoryName,
        Description = r.Description,
        Time = r.Time
    };

}