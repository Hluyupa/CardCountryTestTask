using System.Text.Json;
using Application.Abstract;
using Application.Abstract.Repositories;
using Application.Mappers;
using Application.Models.Dto.TerminalImportDto;
using Microsoft.Extensions.Logging;

namespace Application.Services;

public class TerminalImportService : ITerminalImportService
{
    private readonly ITerminalsJsonProvider _terminalsJsonProvider;
    private readonly IOfficeRepository _officeRepository;
    private readonly ILogger<TerminalImportService> _logger;

    public TerminalImportService(
        ITerminalsJsonProvider terminalsJsonProvider,
        IOfficeRepository officeRepository,
        ILogger<TerminalImportService> logger)
    {
        _terminalsJsonProvider = terminalsJsonProvider;
        _officeRepository = officeRepository;
        _logger = logger;
    }

    public async Task ImportAsync(CancellationToken token)
    {
        RootDto? root;

        try
        {
            await using var stream = await _terminalsJsonProvider.OpenReadAsync(token);

            var options = new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            };

            root = await JsonSerializer.DeserializeAsync<RootDto>(stream, options, token);
            var offices = TerminalMapper.MapToOffices(root);
            _logger.LogInformation("Загружено {OfficesCount} терминалов из JSON", offices.Count);
            await _officeRepository.ReloadOfficesAsync(offices, token);
        }
        catch (Exception e)
        {
            _logger.LogError("Ошибка импорта: {Exception}", e);
        }
    }
}