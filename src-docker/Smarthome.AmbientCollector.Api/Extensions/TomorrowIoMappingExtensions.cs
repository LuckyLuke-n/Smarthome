using Smarthome.AmbientCollector.Api.Repositories.WeatherReport;
using Smarthome.AmbientCollector.Api.Repositories.WeatherReport.Api;

namespace Smarthome.AmbientCollector.Api.Extensions;

public static class TomorrowIoMappingExtensions
{
    public static RealtimeWeatherReport ToRealtimeWeatherReport(this TomorrowIoRealtimeDto tomorrowIo)
    {
        RealtimeWeatherReport realtimeWeatherReport = new()
        {
            Location = tomorrowIo.Location?.Name ?? "N/A",
            Latitude = tomorrowIo.Location?.Lat ?? 0,
            Longitude = tomorrowIo.Location?.Lon ?? 0,
            Temperature = tomorrowIo.Data?.Values?.Temperature ?? 0,
            TemperatureApparent = tomorrowIo.Data?.Values?.TemperatureApparent ?? 0,
            Humidity = tomorrowIo.Data?.Values?.Humidity ?? 0,
            RainIntensity = tomorrowIo.Data?.Values?.RainIntensity ?? 0,
            PressureSurfaceLevel = tomorrowIo.Data?.Values?.PressureSurfaceLevel ?? 0,
            PressureSeaLevel = tomorrowIo.Data?.Values?.PressureSeaLevel ?? 0,
            WindSpeed = tomorrowIo.Data?.Values?.WindSpeed ?? 0,
        };

        return realtimeWeatherReport;
    }

    public static ForecastWeatherReport ToForecastWeatherReport(this TomorrowIoForecastDto tomorrowIo)
    {
        var minutely = tomorrowIo.Timelines?.Minutely;
        double oneHourForecast = 0;
        if (minutely?.Count > 0 && minutely.All(m => m?.Values is not null))
            oneHourForecast = minutely.Max(m => m!.Values!.PrecipitationProbability) ?? 0;

        ForecastWeatherReport forecastWeatherReport = new()
        {
            Location = tomorrowIo.Location?.Name ?? "N/A",
            Latitude = tomorrowIo.Location?.Lat ?? 0,
            Longitude = tomorrowIo.Location?.Lon ?? 0,
            PrecipitationProbability = oneHourForecast,
        };

        return forecastWeatherReport;
    }
}