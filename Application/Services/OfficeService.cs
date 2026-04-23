using Application.Abstract;
using Application.Abstract.Repositories;
using Application.Models.Dto;

namespace Application.Services;

public class OfficeService : IOfficeService
{
    private readonly IOfficeRepository _officeRepository;

    public OfficeService(IOfficeRepository officeRepository)
    {
        _officeRepository = officeRepository;
    }
    
    public async Task<List<OfficeDto>> GetOfficesByCityAndRegionAsync(
        string? cityName,
        string? region,
        CancellationToken token = default)
    {
        var offices = await _officeRepository.GetOfficesByCityAndRegionAsync(cityName, region, token);
        return offices.Select(office => new OfficeDto
        {
            Id = office.Id,
            Code = office.Code,
            CityCode = office.CityCode,
            Uuid = office.Uuid,
            Type = office.Type,
            CountryCode = office.CountryCode,
            AddressRegion = office.AddressRegion,
            AddressCity = office.AddressCity,
            AddressStreet = office.AddressStreet,
            AddressHouseNumber = office.AddressHouseNumber,
            AddressApartment = office.AddressApartment,
            WorkTime = office.WorkTime,
            Coordinates = new CoordinatesDto
            {
                Latitude = office.Coordinates.Latitude,
                Longitude = office.Coordinates.Longitude,
            }
        }).ToList();
    }

    public async Task<OfficeCityCodeDto> GetCityCodeByCityAndRegionAsync(
        string? cityName,
        string? region, CancellationToken token = default)
    {
        var cityCode = await _officeRepository.GetCityCodeByCityAndRegionAsync(cityName, region, token);
        return new OfficeCityCodeDto
        {
            CityCode = cityCode
        };
    }
}