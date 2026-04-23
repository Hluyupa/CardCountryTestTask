using Application.Abstract;

namespace task.Services.FileProviders;

public class TerminalsJsonProvider : ITerminalsJsonProvider
{
    private readonly IWebHostEnvironment _environment;

    public TerminalsJsonProvider(IWebHostEnvironment environment)
    {
        _environment = environment;
    }
    
    public Task<Stream> OpenReadAsync(CancellationToken token)
    {
        var path = Path.Combine(_environment.ContentRootPath, "files", "terminals.json");

        if (!File.Exists(path))
        {
            throw new FileNotFoundException($"File is not found: {path}");
        }
        
        return Task.FromResult<Stream>(File.OpenRead(path));
    }
}