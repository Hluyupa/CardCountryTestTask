using System.Text.Json.Serialization;

namespace Application.Models.Dto.TerminalImportDto;

public class RootDto
{
    [JsonPropertyName("city")]
    public List<CityDto> City { get; set; } = [];
}