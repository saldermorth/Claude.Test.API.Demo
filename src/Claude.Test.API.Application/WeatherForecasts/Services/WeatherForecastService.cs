using Claude.Test.API.Contracts.WeatherForecast;
using Claude.Test.API.Domain.Repositories;

namespace Claude.Test.API.Application.WeatherForecasts.Services;

public class WeatherForecastService
{
    private readonly IWeatherForecastRepository _repository;

    public WeatherForecastService(IWeatherForecastRepository repository)
    {
        _repository = repository;
    }

    public async Task<IEnumerable<WeatherForecastResponse>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var forecasts = await _repository.GetAllAsync(cancellationToken);

        return forecasts.Select(f => new WeatherForecastResponse
        {
            Date = f.Date,
            TemperatureC = f.TemperatureC,
            TemperatureF = f.TemperatureF,
            Summary = f.Summary,
            Location = f.Location
        });
    }
}
