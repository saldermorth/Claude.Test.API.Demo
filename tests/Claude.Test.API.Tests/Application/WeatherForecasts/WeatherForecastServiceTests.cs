using Claude.Test.API.Application.WeatherForecasts.Services;
using Claude.Test.API.Domain.Entities;
using Claude.Test.API.Domain.Repositories;
using FluentAssertions;
using NSubstitute;

namespace Claude.Test.API.Tests.Application.WeatherForecasts;

public class WeatherForecastServiceTests
{
    private readonly IWeatherForecastRepository _repository;
    private readonly WeatherForecastService _service;

    public WeatherForecastServiceTests()
    {
        _repository = Substitute.For<IWeatherForecastRepository>();
        _service = new WeatherForecastService(_repository);
    }

    [Fact]
    public async Task GetAllAsync_ShouldReturnMappedForecasts()
    {
        // Arrange
        var forecasts = new List<WeatherForecast>
        {
            new() { Date = DateTime.Now, TemperatureC = 20, Summary = "Warm", Location = "Stockholm" },
            new() { Date = DateTime.Now.AddDays(1), TemperatureC = 15, Summary = "Mild", Location = "Stockholm" }
        };
        _repository.GetAllAsync(Arg.Any<CancellationToken>()).Returns(forecasts);

        // Act
        var result = await _service.GetAllAsync(CancellationToken.None);

        // Assert
        result.Should().HaveCount(2);
        result.Should().AllSatisfy(r =>
        {
            r.Summary.Should().NotBeNullOrEmpty();
            r.Location.Should().NotBeNullOrEmpty();
        });
    }

    [Fact]
    public async Task GetAllAsync_ShouldCallRepositoryOnce()
    {
        // Arrange
        var forecasts = new List<WeatherForecast>();
        _repository.GetAllAsync(Arg.Any<CancellationToken>()).Returns(forecasts);

        // Act
        await _service.GetAllAsync(CancellationToken.None);

        // Assert
        await _repository.Received(1).GetAllAsync(Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task GetAllAsync_ShouldMapTemperatureCorrectly()
    {
        // Arrange
        var forecasts = new List<WeatherForecast>
        {
            new() { Date = DateTime.Now, TemperatureC = 0, Summary = "Freezing", Location = "Stockholm" }
        };
        _repository.GetAllAsync(Arg.Any<CancellationToken>()).Returns(forecasts);

        // Act
        var result = await _service.GetAllAsync(CancellationToken.None);

        // Assert
        var forecast = result.First();
        forecast.TemperatureC.Should().Be(0);
        forecast.TemperatureF.Should().Be(32); // 0°C = 32°F
    }
}
