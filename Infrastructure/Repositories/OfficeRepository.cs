using Application.Abstract.Repositories;
using Domain.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Infrastructure.Repositories;

public class OfficeRepository : IOfficeRepository
{
    private readonly DellinDictionaryDbContext _dbContext;
    private readonly ILogger<OfficeRepository> _logger;

    public OfficeRepository(
        DellinDictionaryDbContext dbContext,
        ILogger<OfficeRepository> logger)
    {
        _dbContext = dbContext;
        _logger = logger;
    }

    public async Task<List<Office>> GetOfficesByCityAndRegionAsync(
        string? cityName,
        string? region,
        CancellationToken token = default)
    {
        var query = _dbContext.Offices
            .AsNoTracking()
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(cityName))
        {
            query = query.Where(o => o.AddressCity == cityName);
        }

        if (!string.IsNullOrWhiteSpace(region))
        {
            query = query.Where(o => o.AddressRegion == region);
        }
        
        return await query.ToListAsync(token);
    }

    public async Task<int?> GetCityCodeByCityAndRegionAsync(string? cityName, string? region, CancellationToken token = default)
    {
        var query = _dbContext.Offices
            .AsNoTracking()
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(cityName))
        {
            query = query.Where(o => o.AddressCity == cityName);
        }

        if (!string.IsNullOrWhiteSpace(region))
        {
            query = query.Where(o => o.AddressRegion == region);
        }
        
        var result = await query.Select(o => o.CityCode).FirstOrDefaultAsync(token);
        
        return result;
    }

    public async Task ReloadOfficesAsync(
        List<Office> offices,
        CancellationToken token = default)
    {
        await using var transaction = await _dbContext.Database.BeginTransactionAsync(token);
        try
        {
            var rowsToDelete = await _dbContext.Offices.CountAsync(token);
            await _dbContext.Phones.ExecuteDeleteAsync(token);
            await _dbContext.Offices.ExecuteDeleteAsync(token);
            _logger.LogInformation("Удалено {RowsToDelete} старых записей", rowsToDelete);
            
            await _dbContext.AddRangeAsync(offices, token);
            await _dbContext.SaveChangesAsync(token);

            var addedOfficesCount = await _dbContext.Offices.CountAsync(token);
            _logger.LogInformation("Сохранено {AddedOfficesCount} новых терминалов", addedOfficesCount);
            
            await transaction.CommitAsync(token);
        }
        catch (Exception e)
        {
            await transaction.RollbackAsync(token);
            throw;
        }
    }
}