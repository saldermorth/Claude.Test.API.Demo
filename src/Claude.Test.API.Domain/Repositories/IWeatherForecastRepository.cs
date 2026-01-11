using Claude.Test.API.Domain.Entities;

namespace Claude.Test.API.Domain.Repositories;

public interface IWeatherForecastRepository
{
    Task<IEnumerable<WeatherForecast>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<WeatherForecast?> GetByDateAsync(DateTime date, CancellationToken cancellationToken = default);
}
