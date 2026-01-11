using Claude.Test.API.Domain.Entities;
using Claude.Test.API.Domain.Repositories;

namespace Claude.Test.API.Infrastructure.Repositories;

public class WeatherForecastRepository : IWeatherForecastRepository
{
    private static readonly string[] Summaries =
    [
        "Freezing", "Bracing", "Chilly", "Cool", "Mild", "Warm", "Balmy", "Hot", "Sweltering", "Scorching"
    ];

    public Task<IEnumerable<WeatherForecast>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var forecasts = Enumerable.Range(1, 5).Select(index => new WeatherForecast
        {
            Date = DateTime.Now.AddDays(index),
            TemperatureC = Random.Shared.Next(-20, 55),
            Summary = Summaries[Random.Shared.Next(Summaries.Length)],
            Location = "Stockholm"
        });

        return Task.FromResult(forecasts);
    }

    public Task<WeatherForecast?> GetByDateAsync(DateTime date, CancellationToken cancellationToken = default)
    {
        var forecast = new WeatherForecast
        {
            Date = date,
            TemperatureC = Random.Shared.Next(-20, 55),
            Summary = Summaries[Random.Shared.Next(Summaries.Length)],
            Location = "Stockholm"
        };

        return Task.FromResult<WeatherForecast?>(forecast);
    }
}
