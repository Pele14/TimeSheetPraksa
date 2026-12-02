using TimeSheet.Infrastructure.Persistence;
using TimeSheet.Core.Repositories;
using Timesheet.Domain.Entities;
using TimeSheet.Infrastructure.Mappers;
using Microsoft.EntityFrameworkCore;
using TimeSheet.Infrastructure.Configurations;
using DocumentFormat.OpenXml.Spreadsheet;
namespace TimeSheet.Infrastructure.Repositories;

public class ClientRepository : IClientRepository
{
    private readonly AppDbContext _context;

    public ClientRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<ClientModel?> GetByIdAsync(Guid id)
    {
        var entity = await _context.Clients
                .FromSql($"""
                    SELECT * FROM Clients
                    WHERE Id = {id} AND IsDeleted = 0
                """)
                .IgnoreQueryFilters()
                .AsNoTracking()
                .FirstOrDefaultAsync();
       
        return entity?.MapToDomain();
    }

    public async Task<IEnumerable<ClientModel>> GetAllAsync()
    {
        var entities = await _context.Clients
            .FromSql($"""
                SELECT * FROM Clients
                WHERE IsDeleted = 0
                ORDER BY Name
            """)
            .IgnoreQueryFilters()
            .AsNoTracking()
            .ToListAsync();
        return entities.Select(e => e.MapToDomain()).ToList();
    }

    public async Task AddAsync(ClientModel client)
    {
        var e = client.MapToEntity();
        var now = DateTime.UtcNow;

        await _context.Database.ExecuteSqlAsync($"""
        
            INSERT INTO Clients
                (Id, Name, Address, City, Zip, Country, IsDeleted, CreatedAt)
            VALUES
                ({e.Id}, {e.Name}, {e.Address}, {e.City}, {e.Zip}, {e.Country}, 0, {now})
        """);
    }

    public async Task UpdateAsync(ClientModel client)
    {
        var e = client.MapToEntity();
        var now = DateTime.UtcNow;

        var rows = await _context.Database.ExecuteSqlAsync($"""
            UPDATE Clients
            SET Name = {e.Name},
                Address = {e.Address},
                City = {e.City},
                Zip = {e.Zip},
                Country = {e.Country},
                UpdatedAt = {now}
            WHERE Id = {e.Id} AND IsDeleted = 0
        """);

        if(rows == 0)
           throw new KeyNotFoundException($"Client {client.Id} doesnt exist.");
    }

    public async Task DeleteAsync(Guid id)
    {
        var now = DateTime.UtcNow;

        await using var transaction = await _context.Database.BeginTransactionAsync();

        var rows = await _context.Database.ExecuteSqlAsync($"""
        
            UPDATE Clients
            SET IsDeleted = 1, DeletedAt = {now}
            WHERE Id = {id} AND IsDeleted = 0
        """);

        if(rows == 0)
            throw new KeyNotFoundException("Id doesnt exist");

        await _context.Database.ExecuteSqlAsync($"""
            UPDATE TimeEntries
            SET IsDeleted = 1, DeletedAt = {now}
            WHERE IsDeleted = 0
            AND ProjectId IN (SELECT id FROM Projects WHERE ClientId = {id})
        """);

        await _context.Database.ExecuteSqlAsync($"""
            UPDATE Projects
            SET IsDeleted = 1, DeletedAt = {now}
            WHERE IsDeleted = 0 AND ClientId = {id}
        """);

        await transaction.CommitAsync();
    }
    public async Task<bool> ExistsByNameAsync(string name)
    {
        var normalized = name.Trim().ToLower();
        return await _context.Database
            .SqlQuery<bool>($"""
                SELECT EXISTS(
                    SELECT 1 FROM Clients
                    WHERE lower(Name) = {normalized} AND IsDeleted = 0
                    ) AS "Value"
            """)
            .SingleAsync();
    }

}