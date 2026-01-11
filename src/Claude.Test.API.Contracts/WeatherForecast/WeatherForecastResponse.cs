namespace Claude.Test.API.Contracts.WeatherForecast;

public class WeatherForecastResponse
{
    public DateTime Date { get; set; }
    public int TemperatureC { get; set; }
    public int TemperatureF { get; set; }
    public string? Summary { get; set; }
    public string? Location { get; set; }
}
