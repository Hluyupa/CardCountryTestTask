using System.Text.Json.Serialization;

namespace Application.Models.Dto.TerminalImportDto;

public class WorktableDto
{
    [JsonPropertyName("timetable")]
    public string? Timetable { get; set; }
}