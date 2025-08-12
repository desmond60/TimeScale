using TimescaleApp.Services;
using TimescaleApp.Validators;

namespace TimescaleApp.Extention;

public static class AddAppService
{
    public static IServiceCollection AddAppServices(this IServiceCollection services)
    {
        services.AddScoped<ICsvService, CsvService>();
        services.AddScoped<ICsvValidator, CsvValidator>();
        services.AddScoped<IResultsService, ResultsService>();

        return services;
    }
}
