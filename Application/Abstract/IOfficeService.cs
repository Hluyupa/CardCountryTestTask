using Application.Models.Dto;

namespace Application.Abstract;

public interface IOfficeService
{
    public Task<List<OfficeDto>> GetOfficesByCityAndRegionAsync(
        string? cityName,
        string? region,
        CancellationToken token = default);
    
    public Task<OfficeCityCodeDto> GetCityCodeByCityAndRegionAsync(
        string? cityName,
        string? region,
        CancellationToken token = default);
}