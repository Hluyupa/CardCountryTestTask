using System.Text.Json.Serialization;

namespace Application.Models.Dto.TerminalImportDto;

public class PhoneDto
{
    [JsonPropertyName("number")]
    public string? Number { get; set; }

    [JsonPropertyName("comment")]
    public string? Comment { get; set; }

    [JsonPropertyName("primary")]
    public bool Primary { get; set; }
}