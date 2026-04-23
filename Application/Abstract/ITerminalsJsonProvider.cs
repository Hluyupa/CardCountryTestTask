namespace Application.Abstract;

public interface ITerminalsJsonProvider
{
    Task<Stream> OpenReadAsync(CancellationToken token);
}