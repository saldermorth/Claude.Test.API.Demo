using Claude.Test.API.Domain.Repositories;
using Claude.Test.API.Infrastructure.Repositories;
using Microsoft.Extensions.DependencyInjection;

namespace Claude.Test.API.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services)
    {
        services.AddScoped<IWeatherForecastRepository, WeatherForecastRepository>();

        return services;
    }
}
