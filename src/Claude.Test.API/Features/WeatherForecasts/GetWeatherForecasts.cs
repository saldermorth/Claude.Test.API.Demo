using Claude.Test.API.Application.WeatherForecasts.Services;
using Claude.Test.API.Contracts.WeatherForecast;
using FastEndpoints;

namespace Claude.Test.API.Features.WeatherForecasts;

public class GetWeatherForecasts : EndpointWithoutRequest<IEnumerable<WeatherForecastResponse>>
{
    public required WeatherForecastService Service { get; init; }

    public override void Configure()
    {
        Get("/weatherforecast");
        AllowAnonymous();
        Summary(s =>
        {
            s.Summary = "Get weather forecasts";
            s.Description = "Retrieves a list of weather forecasts for the next 5 days";
            s.Response<IEnumerable<WeatherForecastResponse>>(200, "List of weather forecasts");
        });
    }

    public override async Task HandleAsync(CancellationToken ct)
    {
        var result = await Service.GetAllAsync(ct);
        Response = result;
    }
}
