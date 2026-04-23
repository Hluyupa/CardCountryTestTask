using System.Text.Json.Serialization;

namespace Application.Models.Dto.TerminalImportDto;

public class CityDto
{
    [JsonPropertyName("name")]
    public string? Name { get; set; }

    [JsonPropertyName("code")]
    public string? Code { get; set; }

    [JsonPropertyName("cityID")]
    public int? CityId { get; set; }

    [JsonPropertyName("terminals")]
    public TerminalsContainerDto? Terminals { get; set; }

}