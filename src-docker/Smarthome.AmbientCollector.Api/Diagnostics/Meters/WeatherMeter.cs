using System.Diagnostics.Metrics;
using Smarthome.AmbientCollector.Api.Repositories.WeatherReport;

namespace Smarthome.AmbientCollector.Api.Diagnostics.Meters
{
	public static class WeatherMeter
	{
		public static string Name => "WeatherData.Api";
		private static readonly Meter Meter = new( Name, "1.0" );
		private static readonly Gauge<double> TemperatureGauge;
		private static readonly Gauge<double> TemperatureApparentGauge;
		private static readonly Gauge<double> HumidityGauge;
		private static readonly Gauge<double> RainIntensityGauge;
		private static readonly Gauge<double> PressureGauge;
		private static readonly Gauge<double> WindSpeedGauge;
		private static readonly Gauge<double> OneHourPrecipitationProbability;

		static WeatherMeter()
		{
			// Initialize the meters
			TemperatureGauge = Meter.CreateGauge<double>( "ambient.weather.current.temperature", "Cel", "Current temperature in Celsius" );
			TemperatureApparentGauge = Meter.CreateGauge<double>( "ambient.weather.current.temperature_apparent", "Cel", "Apparent temperature in Celsius" );
			HumidityGauge = Meter.CreateGauge<double>( "ambient.weather.current.humidity", "%", "Current humidity in %" );
			PressureGauge = Meter.CreateGauge<double>( "ambient.weather.current.pressure", "hPa", "Current ambient pressure in hPa" );
			RainIntensityGauge = Meter.CreateGauge<double>( "ambient.weather.current.rain_intensity", "mm/h", "Rain intensity in mm per hour." );
			WindSpeedGauge = Meter.CreateGauge<double>( "ambient.weather.current.wind_speed", "m/s", "Wind speed in meter per second." );
			OneHourPrecipitationProbability = Meter.CreateGauge<double>( "ambient.weather.hourly.precipitation_probability", "%", "One hour precipitation probability in %" );
		}

		public static void UpdateRealtimeWeather( RealtimeWeatherReport realtimeWeatherReport, string location )
		{
			var tags = new KeyValuePair<string, object?>[]
			{
				new("location", location),
			};
			TemperatureGauge.Record( realtimeWeatherReport.Temperature, tags );
			TemperatureApparentGauge.Record( realtimeWeatherReport.TemperatureApparent, tags );
			HumidityGauge.Record( realtimeWeatherReport.Humidity, tags );
			PressureGauge.Record( realtimeWeatherReport.PressureSeaLevel, tags );
			RainIntensityGauge.Record( realtimeWeatherReport.RainIntensity, tags );
			WindSpeedGauge.Record( realtimeWeatherReport.WindSpeed, tags );
		}

		public static void UpdateForecastWeather(ForecastWeatherReport forecastWeatherReport, string location)
		{
			var tags = new KeyValuePair<string, object?>[]
			{
				new("location", location),
			};
			
			OneHourPrecipitationProbability.Record( forecastWeatherReport.PrecipitationProbability, tags );
		}
	}
}
