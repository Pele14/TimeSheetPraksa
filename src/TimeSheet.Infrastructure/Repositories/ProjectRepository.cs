using TimeSheet.Infrastructure.Persistence;
using TimeSheet.Core.Repositories;
using Timesheet.Domain.Entities;
using TimeSheet.Infrastructure.Mappers;
using Microsoft.EntityFrameworkCore;
using Timesheet.Infrastructure.DBEntities;
using TimeSheet.Infrastructure.Configurations;
using System.Linq.Expressions;
namespace TimeSheet.Infrastructure.Repositories;

public class ProjectRepository : IProjectRepository
{
    private readonly AppDbContext _context;
    private const int ActiveStatus = (int)ProjectStatus.Active;
    public ProjectRepository(AppDbContext context)
    {
        _context = context;
    }
    public async Task<ProjectModel?> GetByIdAsync(Guid id, bool includeInactive = false)
    {
        var entity = await _context.Projects
            .FromSql($"""
                SELECT * FROM Projects
                WHERE Id = {id}
                AND IsDeleted = 0
                AND ({includeInactive} = 1 OR ProjectStatus = {ActiveStatus})
            """)
            .IgnoreQueryFilters()
            .AsNoTracking()
            .FirstOrDefaultAsync();

        return entity?.MapToDomain();
    }

    public async Task<IEnumerable<ProjectModel>> GetAllAsync(bool includeInactive = false, Guid? clientId = null, Guid? leadId = null)
    {
        var entities = await _context.Projects
            .FromSql($"""
                SELECT * FROM Projects
                WHERE IsDeleted = 0
                 AND ({includeInactive} = 1 OR ProjectStatus = {ActiveStatus})
                 AND ({clientId} IS NULL OR ClientId = {clientId})
                 AND ({leadId} IS NULL OR TeamMemberId = {leadId})
                ORDER BY Name
            """)
            .IgnoreQueryFilters()
            .AsNoTracking()
            .ToListAsync();

        return entities.Select(e => e.MapToDomain()).ToList();
    }

    public async Task AddAsync(ProjectModel project)
    {
        var e = project.MapToEntity();
        var now = DateTime.UtcNow;

        await _context.Database.ExecuteSqlAsync($"""
            INSERT INTO Projects
                (Id, Name, Description, ProjectStatus, ClientId, TeamMemberId, IsDeleted, CreatedAt)
            VALUES
                ({e.Id}, {e.Name}, {e.Description}, {(int)e.ProjectStatus}, {e.ClientId}, {e.TeamMemberId}, 0, {now})
        """);
    }

    public async Task UpdateAsync(ProjectModel project)
    {
        var e = project.MapToEntity();
        var now = DateTime.UtcNow;

        var rows = await _context.Database.ExecuteSqlAsync($"""
            UPDATE Projects
            SET Name = {e.Name},
                Description = {e.Description},
                ProjectStatus = {(int)e.ProjectStatus},
                ClientId = {e.ClientId},
                TeamMemberId = {e.TeamMemberId},
                UpdatedAt = {now}
            WHERE Id = {e.Id} AND IsDeleted = 0
       """);

        if (rows == 0)
            throw new KeyNotFoundException($"Project {project.Id} doesnt exist");
    }

    public async Task DeleteAsync(Guid id)
    {
        var now = DateTime.UtcNow;

        await using var transacton = await _context.Database.BeginTransactionAsync();

        var rows = await _context.Database.ExecuteSqlAsync($"""
            UPDATE Projects
            SET IsDeleted = 1, DeletedAt = {now}
            WHERE Id = {id} AND IsDeleted = 0
        """);

        if (rows == 0)
            throw new KeyNotFoundException("Id doesnt exist");

        await _context.Database.ExecuteSqlAsync($""""
            UPDATE TimeEntries
            SET IsDeleted = 1, DeletedAt = {now}
            Where ProjectId = {id} AND IsDeleted = 0
        """");

        await transacton.CommitAsync();
    }
    public async Task<bool> ExistsByNameAsync(string name)
    {
        var normalized = name.Trim().ToLower();
        return await _context.Database
            .SqlQuery<bool>($"""
                SELECT EXISTS(
                    SELECT 1 FROM Projects
                    WHERE lower(Name) = {normalized} AND IsDeleted = 0
                ) AS "Value"
            """)
            .SingleAsync();

    }

}