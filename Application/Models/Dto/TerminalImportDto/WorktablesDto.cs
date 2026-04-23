using System.Text.Json.Serialization;

namespace Application.Models.Dto.TerminalImportDto;

public class WorktablesDto
{
    [JsonPropertyName("worktable")]
    public List<WorktableDto> Worktable { get; set; } = [];
}