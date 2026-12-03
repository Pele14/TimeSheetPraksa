using System.Net.Quic;
using Microsoft.EntityFrameworkCore;
using TimeSheet.Core.Reports;
using TimeSheet.Core.Repositories;
using TimeSheet.Infrastructure.Configurations;
using TimeSheet.Infrastructure.Persistence;

namespace TimeSheet.Infrastructure.Repositories;

public class ReportRepository : IReportRepository
{
    private readonly AppDbContext _context;

    public ReportRepository(AppDbContext context)
    {
        _context = context;

    }

    public async Task<List<ReportItem>> GetReportAsync(ReportFilter filter)
    {
        return await _context.Database
            .SqlQuery<ReportItem>($"""
                SELECT
                    te.Date   AS Date,
                    tm.Id   AS TeamMemberId,
                    tm.Name  AS TeamMemberName,
                    c.Name  AS ClientName,
                    p.Name  AS ProjectName,
                    cat.Name  AS CategoryName,
                    te.Description  As Description,
                    te.Hours + COALESCE(te.Overtime, 0)   AS TIME
                FROM TimeENtries te
                INNER JOIN Projects  p  ON  te.ProjectId = p.Id
                INNER JOIN Clients  c  ON  p.ClientId = c.Id
                INNER JOIN Categories   cat  ON  te.CategoryId = cat.Id
                INNER JOIN TeamMembers tm   ON  te.TeamMemberId = tm.Id
                WHERE te.IsDeleted = 0
                    AND p.IsDeleted = 0
                    AND c.IsDeleted = 0
                    AND cat.IsDeleted = 0
                    AND tm.IsDeleted = 0
                    AND ({filter.TeamMemberId} IS NULL OR te.TeamMemberId = {filter.TeamMemberId})
                    AND ({filter.ClientId}  IS NULL OR p.ClientId = {filter.ClientId})
                    AND ({filter.ProjectId} IS NULL OR te.ProjectId = {filter.ProjectId})
                    AND ({filter.CategoryId} IS NULL OR te.CategoryId = {filter.CategoryId})
                    AND ({filter.StartDate} IS NULL OR te.Date >= {filter.StartDate})
                    AND ({filter.EndDate} IS NULL OR te.Date <= {filter.EndDate})
                ORDER BY te.Date, tm.Name
            """)
            .ToListAsync();
    }
}