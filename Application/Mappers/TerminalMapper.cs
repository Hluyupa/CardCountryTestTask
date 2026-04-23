using System.Globalization;
using Application.Models.Dto.TerminalImportDto;
using Domain.Models;
using Domain.Models.Enums;

namespace Application.Mappers;

public static class TerminalMapper
{
    public static List<Office> MapToOffices(RootDto? root)
    {
        var result = new List<Office>();

        if (root?.City is null || root.City.Count == 0)
            return result;

        foreach (var city in root.City)
        {
            if (city?.Terminals?.Terminal is null || city.Terminals.Terminal.Count == 0)
                continue;

            foreach (var terminal in city.Terminals.Terminal)
            {
                var office = MapOffice(city, terminal);
                result.Add(office);
            }
        }

        return result;
    }

    public static Office MapOffice(CityDto city, TerminalDto terminal)
    {
        var office = new Office
        {
            Code = city.Code,
            CityCode = city.CityId,
            Uuid = null,
            Type = MapOfficeType(terminal),
            CountryCode = "RU",
            Coordinates = MapCoordinates(terminal),
            AddressRegion = AddressMapper.MapAddressRegion(terminal.FullAddress),
            AddressCity = city.Name,
            AddressStreet = string.IsNullOrWhiteSpace(terminal.Address) ? 
                AddressMapper.MapAddressStreet(terminal.FullAddress) :
                terminal.Address,
            AddressHouseNumber = AddressMapper.MapAddressHouseNumber(terminal.FullAddress),
            AddressApartment = AddressMapper.MapAddressApartment(terminal.FullAddress),
            WorkTime = MapWorkTime(terminal),
            Phones = MapPhones(terminal)
        };
        
        return office;
    }
    
    public static OfficeType? MapOfficeType(TerminalDto terminal)
    {
        return terminal switch
        {
            { IsPvz: true } => OfficeType.PVZ,
            { IsOffice: true } => OfficeType.OFFICE,
            { Storage: true } => OfficeType.WAREHOUSE,
            _ => null
        };
    }
    
    public static Coordinates MapCoordinates(TerminalDto terminal)
    {
        return new Coordinates
        {
            Latitude = ParseDoubleOrDefault(terminal.Latitude),
            Longitude = ParseDoubleOrDefault(terminal.Longitude)
        };
    }
    
    public static List<Phone> MapPhones(TerminalDto terminal)
    {
        var result = new List<Phone>();

        if (terminal.Phones.Count > 0)
        {
            foreach (var phoneDto in terminal.Phones)
            {
                var phoneNumber = NormalizePhoneNumber(phoneDto.Number);

                if (string.IsNullOrWhiteSpace(phoneNumber))
                {
                    continue;
                }

                result.Add(new Phone
                {
                    PhoneNumber = phoneNumber,
                });
            }
        }

        if (result.Count == 0)
        {
            var mainPhone = NormalizePhoneNumber(terminal.MainPhone);

            if (!string.IsNullOrWhiteSpace(mainPhone))
            {
                result.Add(new Phone
                {
                    PhoneNumber = mainPhone
                });
            }
        }

        return result;
    }
    
    public static string MapWorkTime(TerminalDto terminal)
    {
        if (!string.IsNullOrWhiteSpace(terminal.CalcSchedule?.Derival))
        {
            return terminal.CalcSchedule!.Derival;
        }

        if (!string.IsNullOrWhiteSpace(terminal.CalcSchedule?.Arrival))
        {
            return terminal.CalcSchedule!.Arrival!;
        }

        if (terminal.Worktables?.Worktable is not null)
        {
            foreach (var worktable in terminal.Worktables.Worktable)
            {
                if (!string.IsNullOrWhiteSpace(worktable?.Timetable))
                {
                    return worktable.Timetable!;
                }
            }
        }

        return string.Empty;
    }
    
    private static string NormalizePhoneNumber(string? value)
    {
        return string.IsNullOrWhiteSpace(value)
            ? string.Empty
            : value.Trim();
    }

    
    private static double ParseDoubleOrDefault(string? value, double defaultValue = 0d)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            return defaultValue;
        }
           
        return double.TryParse(value, NumberStyles.Float, CultureInfo.InvariantCulture, out var result) ? 
            result :
            defaultValue;
    }
}