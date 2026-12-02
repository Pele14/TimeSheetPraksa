using Microsoft.EntityFrameworkCore;
using Timesheet.Domain.Entities;
using TimeSheet.Infrastructure.Persistence;
using TimeSheet.Core.Repositories;
using TimeSheet.Infrastructure.Mappers;
using DocumentFormat.OpenXml.Drawing;


namespace TimeSheet.Infrastructure.Repositories;

public class TeamMemberRepository : ITeamMemberRepository
{
    private readonly AppDbContext _context;

    public TeamMemberRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<TeamMemberModel?> GetByIdAsync(Guid id)
    {
        var entity = await _context.TeamMembers
            .FromSql($"SELECT * FROM TeamMembers WHERE Id = {id} AND IsDeleted = 0")
            .IgnoreQueryFilters()
            .AsNoTracking()
            .FirstOrDefaultAsync();
        return entity?.MapToDomain();
    }

    public async Task<IEnumerable<TeamMemberModel>> GetAllAsync()
    {
        var entities = await _context.TeamMembers
            .FromSql($"SELECT * FROM TeamMembers WHERE IsDeleted = 0 ORDER BY Name")
            .IgnoreQueryFilters()
            .AsNoTracking()
            .ToListAsync();
        return entities.Select(e => e.MapToDomain()).ToList();
    }

    public async Task AddAsync(TeamMemberModel teamMember)
    {
        var e = teamMember.MapToEntity();
        var now  = DateTime.UtcNow;
        await _context.Database.ExecuteSqlAsync($"""
            INSERT INTO TeamMembers
                (Id, Name, Username, Email, PasswordHash, HoursPerWeek, Role, Status, IsDeleted, CreatedAt)
            VALUES
                ({e.Id}, {e.Name}, {e.Username}, {e.Email}, {e.PasswordHash}, {e.HoursPerWeek}, {e.Role.ToString()}, {e.Status.ToString()}, 0, {now})
            """);
    }

    public async Task UpdateAsync(TeamMemberModel teamMember)
    {
        var e = teamMember.MapToEntity();
        var now = DateTime.UtcNow;

        var rows= await _context.Database.ExecuteSqlAsync($"""
            UPDATE TeamMembers
            SET Name = {e.Name},
                Username = {e.Username},
                Email = {e.Email},
                HoursPerWeek = {e.HoursPerWeek},
                Role = {e.Role.ToString()},
                Status = {e.Status.ToString()},
                UpdatedAt = {now}
            WHERE Id = {e.Id} AND IsDeleted = 0
        """);     
          
        if (rows == 0)
            throw new KeyNotFoundException($"Team member{teamMember.Id} doesnt exist.");
    }

    public async Task DeleteAsync(Guid id)
    {
        var now = DateTime.UtcNow;

        await using var transaction = await _context.Database.BeginTransactionAsync();

        var rows = await _context.Database.ExecuteSqlAsync($"""
            UPDATE TeamMembers
            Set IsDeleted = 1, DeletedAt = {now}
            WHERE Id = {id} AND IsDeleted = 0
        """);
        if(rows == 0)
            throw new KeyNotFoundException("Id doesnt exist");
        
        await _context.Database.ExecuteSqlAsync($"""
            UPDATE TimeENtries
            SET IsDeleted = 1, DeletedAt = {now}
            WHERE TeamMemberId = {id} AND IsDeleted = 0
        """);

        await transaction.CommitAsync();
    }
    public async Task<TeamMemberModel?> GetByEmailAsync(string email)
    {
        var normalized = email.Trim().ToLowerInvariant();
        var entity = await _context.TeamMembers
            .FromSql($"SELECT * FROM TeamMembers Where Email = {normalized} AND IsDeleted = 0")
            .AsNoTracking()
            .FirstOrDefaultAsync();

        return entity?.MapToDomain();

    }
    public async Task<bool> ExistsByEmailAsync(string email)
    {
        var normalized = email.Trim().ToLowerInvariant();

        return await _context.Database
            .SqlQuery<bool>($""" 
                    SELECT EXISTS(
                        SELECT 1 FROM TeamMembers
                        WHERE lower(Email) = {normalized} AND IsDeleted = 0
                        ) AS "Value"  
                    """)
          .SingleAsync();
    }

    public async Task UpdatePasswordAsync(Guid id, string passwordHash)
    {
        var now = DateTime.UtcNow;

        var rows = await _context.Database.ExecuteSqlAsync($"""
            UPDATE TeamMembers
            SET PasswordHash = {passwordHash}, UpdatedAt = {now}
            WHERE Id = {id} AND IsDeleted = 0
        """);

        if(rows == 0)
            throw new KeyNotFoundException("Team member is not found");
    }
}

