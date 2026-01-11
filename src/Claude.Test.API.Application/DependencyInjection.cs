using Claude.Test.API.Application.WeatherForecasts.Services;
using Microsoft.Extensions.DependencyInjection;

namespace Claude.Test.API.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<WeatherForecastService>();

        return services;
    }
}
