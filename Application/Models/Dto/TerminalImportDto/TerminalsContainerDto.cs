using System.Text.Json.Serialization;

namespace Application.Models.Dto.TerminalImportDto;

public class TerminalsContainerDto
{
    [JsonPropertyName("terminal")]
    public List<TerminalDto> Terminal { get; set; } = [];
}