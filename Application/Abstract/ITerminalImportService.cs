namespace Application.Abstract;

public interface ITerminalImportService
{
    public Task ImportAsync(CancellationToken token);
}