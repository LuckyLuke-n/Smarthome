namespace Smarthome.AmbientCollector.Api.Repositories.WeatherReport;

public class ForecastWeatherReport
{
    public string Location { get; set; } = string.Empty;
    public double Latitude { get; set; }
    public double Longitude { get; set; }
    
    public double PrecipitationProbability { get; set; }
}