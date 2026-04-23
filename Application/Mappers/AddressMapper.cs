using System.Text.RegularExpressions;
using Application.Models.Dto.TerminalImportDto;

namespace Application.Mappers;

public static class AddressMapper
{
    private static readonly Regex HouseNumberRegex =
        new(@"дом\s*№?\s*([^,;]+)", RegexOptions.IgnoreCase | RegexOptions.Compiled);

    private static readonly Regex ApartmentRegex =
        new(@"(?:офис|помещение|квартира|ап\.?)\s*(\d+)", RegexOptions.IgnoreCase | RegexOptions.Compiled);

    public static string? MapAddressRegion(string? fullAddress)
    {
        return SplitAddress(fullAddress).ElementAtOrDefault(1);
    }

    public static string? MapAddressStreet(string? fullAddress)
    {
        var parts = SplitAddress(fullAddress);
        return parts.Length < 3 ? null : string.Join(", ", parts.Skip(2));
    }

    public static string? MapAddressHouseNumber(string? fullAddress)
    {
        return MatchValue(HouseNumberRegex, fullAddress, 1);
    }

    public static int? MapAddressApartment(string? fullAddress)
    {
        var value = MatchValue(ApartmentRegex, fullAddress, 1);
        return int.TryParse(value, out var result) ? result : null;
    }

    private static string[] SplitAddress(string? value)
    {
        return string.IsNullOrWhiteSpace(value)
            ? []
            : value.Split(',', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries);
    }

    private static string? MatchValue(Regex regex, string? input, int groupIndex)
    {
        if (string.IsNullOrWhiteSpace(input))
            return null;

        var match = regex.Match(input);
        return match.Success ? match.Groups[groupIndex].Value.Trim() : null;
    }
}