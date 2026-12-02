using TimeSheet.Infrastructure.Persistence;
using TimeSheet.Core.Repositories;
using Timesheet.Domain.Entities;
using TimeSheet.Infrastructure.Mappers;
using Microsoft.EntityFrameworkCore;
namespace TimeSheet.Infrastructure.Repositories;

public class TimeEntryRepository : ITimeEntryRepository
{
    private readonly AppDbContext _context;

    public TimeEntryRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<TimeEntryModel?> GetByIdAsync(Guid id)
    {
        var entity = await _context.TimeEntries
            .FromSql($"""
                SELECT * FROM TimeEntries
                WHERE Id = {id} AND IsDeleted = 0
            """)
            .IgnoreQueryFilters()
            .AsNoTracking()
            .FirstOrDefaultAsync();

        return entity?.MapToDomain();
    }
    public async Task AddAsync(TimeEntryModel timeEntry)
    {
        var e = timeEntry.MapToEntity();
        var now = DateTime.UtcNow;

        await _context.Database.ExecuteSqlAsync($"""
            INSERT INTO TimeEntries
                (Id, TeamMemberId, ProjectId, CategoryId, Date, Hours, Overtime, Description, IsDeleted, CreatedAt)
            VALUES
                ({e.Id}, {e.TeamMemberId}, {e.ProjectId}, {e.CategoryId}, {e.Date}, {e.Hours}, {e.Overtime}, {e.Description}, 0, {now})
        """);
    }

    public async Task UpdateAsync(TimeEntryModel timeEntry)
    {
        var e = timeEntry.MapToEntity();
        var now = DateTime.UtcNow;

        var rows = await _context.Database.ExecuteSqlAsync($"""
            UPDATE TimeEntries
            SET ProjectId = {e.ProjectId},
                CategoryId = {e.CategoryId},
                Date = {e.Date},
                Hours = {e.Hours},
                Overtime = {e.Overtime},
                Description = {e.Description},
                UpdatedAt = {now}
            WHERE Id = {e.Id} AND IsDeleted = 0
        """);
    }

    public async Task DeleteAsync(Guid id)
    {
        var now = DateTime.UtcNow;

        var rows = await _context.Database.ExecuteSqlAsync($"""
            UPDATE TimeEntries
            SET IsDeleted = 1, DeletedAt = {now}
            WHERE Id = {id} AND IsDeleted = 0
        """);

        if(rows == 0)
            throw new KeyNotFoundException("Id doesnt exist");
    }

    public async Task<List<TimeEntryModel>> GetByMemberAndDateRangeAsync(Guid teammemberId, DateOnly from, DateOnly to)
    {
        var entities=await _context.TimeEntries
            .FromSql($"""
                SELECT * FROM TimeEntries
                WHERE TeamMemberId = {teammemberId}
                    AND Date >= {from}
                    AND Date <= {to}
                    AND IsDeleted = 0
                ORDER BY Date, CreatedAt
            """)
            .IgnoreQueryFilters()
            .AsNoTracking()
            .ToListAsync();
        
        return entities.Select(te=> te.MapToDomain()).ToList();
    }
}