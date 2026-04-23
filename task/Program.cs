using System.Reflection;
using Application.Abstract;
using Application.Abstract.Repositories;
using Application.Services;
using Infrastructure;
using Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using task;
using task.Logging;
using task.Options;
using task.Services.FileProviders;

var builder = WebApplication.CreateBuilder(args);

builder.Logging.ClearProviders();

builder.Logging.AddConsole(options =>
{
    options.FormatterName = "utc-custom";
});

builder.Logging.AddConsoleFormatter<UtcConsoleFormatter, UtcConsoleFormatterOptions>(options =>
{
    options.TimestampFormat = "yyyy-MM-ddTHH:mm:ss.fffZ";
    options.UseUtcTimestamp = true;
});

builder.Services.AddDbContext<DellinDictionaryDbContext>(options =>
{
    options.UseNpgsql(builder.Configuration.GetConnectionString("Default"));
    options.UseSnakeCaseNamingConvention();
    options.EnableSensitiveDataLogging();
});

builder.Services.AddControllers();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    var xmlFile = $"{Assembly.GetExecutingAssembly().GetName().Name}.xml";
    var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);

    if (File.Exists(xmlPath))
    {
        options.IncludeXmlComments(xmlPath);
    }
});

builder.Services.Configure<TerminalImportOptions>(
    builder.Configuration.GetSection("TerminalImport"));

builder.Services.AddScoped<IOfficeRepository, OfficeRepository>();

builder.Services.AddScoped<IOfficeService, OfficeService>();
builder.Services.AddScoped<ITerminalsJsonProvider, TerminalsJsonProvider>();
builder.Services.AddScoped<ITerminalImportService, TerminalImportService>();

builder.Services.AddSingleton(TimeProvider.System);
builder.Services.AddHostedService<Worker>();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var dbContext = scope.ServiceProvider.GetRequiredService<DellinDictionaryDbContext>();
    await dbContext.Database.MigrateAsync();
}

app.UseSwagger();
app.UseSwaggerUI(options =>
{
    options.SwaggerEndpoint("/swagger/v1/swagger.json", "My API V1");
    options.RoutePrefix = string.Empty;
});

app.UseRouting();
app.MapControllers();
app.Run();