using System.Net;
using System.Net.Http.Json;
using Claude.Test.API.Contracts.WeatherForecast;
using FluentAssertions;
using Microsoft.AspNetCore.Mvc.Testing;

namespace Claude.Test.API.Tests.Features.WeatherForecasts;

public class GetWeatherForecastsTests : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly HttpClient _client;

    public GetWeatherForecastsTests(WebApplicationFactory<Program> factory)
    {
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task GetWeatherForecasts_ShouldReturnOk()
    {
        // Act
        var response = await _client.GetAsync("/weatherforecast");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
    }

    [Fact]
    public async Task GetWeatherForecasts_ShouldReturnListOfForecasts()
    {
        // Act
        var response = await _client.GetAsync("/weatherforecast");
        var forecasts = await response.Content.ReadFromJsonAsync<List<WeatherForecastResponse>>();

        // Assert
        forecasts.Should().NotBeNull();
        forecasts.Should().HaveCount(5);
    }

    [Fact]
    public async Task GetWeatherForecasts_ShouldReturnForecastsWithRequiredProperties()
    {
        // Act
        var response = await _client.GetAsync("/weatherforecast");
        var forecasts = await response.Content.ReadFromJsonAsync<List<WeatherForecastResponse>>();

        // Assert
        forecasts.Should().NotBeNull();
        forecasts.Should().AllSatisfy(forecast =>
        {
            forecast.Date.Should().BeAfter(DateTime.Now.AddDays(-1));
            forecast.TemperatureC.Should().BeInRange(-20, 55);
            forecast.TemperatureF.Should().NotBe(0);
            forecast.Summary.Should().NotBeNullOrEmpty();
            forecast.Location.Should().NotBeNullOrEmpty();
        });
    }

    [Fact]
    public async Task GetWeatherForecasts_ShouldReturnForecastsWithCorrectTemperatureConversion()
    {
        // Act
        var response = await _client.GetAsync("/weatherforecast");
        var forecasts = await response.Content.ReadFromJsonAsync<List<WeatherForecastResponse>>();

        // Assert
        forecasts.Should().NotBeNull();
        forecasts.Should().AllSatisfy(forecast =>
        {
            var expectedF = 32 + (int)(forecast.TemperatureC / 0.5556);
            forecast.TemperatureF.Should().Be(expectedF);
        });
    }
}
