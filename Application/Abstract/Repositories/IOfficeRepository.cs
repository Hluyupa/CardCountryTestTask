using Domain.Models;

namespace Application.Abstract.Repositories;

public interface IOfficeRepository
{
    public Task<List<Office>> GetOfficesByCityAndRegionAsync(
        string? cityName,
        string? region,
        CancellationToken token = default);
    
    public Task<int?> GetCityCodeByCityAndRegionAsync(
        string? cityName,
        string? region,
        CancellationToken token = default);
    
    public Task ReloadOfficesAsync(
        List<Office> offices,
        CancellationToken token = default);
}