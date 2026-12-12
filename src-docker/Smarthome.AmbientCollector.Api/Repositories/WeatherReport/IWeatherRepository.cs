using Smarthome.Core.DomainObjects;

namespace Smarthome.AmbientCollector.Api.Repositories.WeatherReport
{
	public interface IWeatherRepository
	{
		Task<WeatherRepositoryResponse<RealtimeWeatherReport, WeatherRepositoryFailResponse>> GetRealtimeWeatherDataAsync( Location location, CancellationToken cancellationToken = default );
		Task<WeatherRepositoryResponse<ForecastWeatherReport, WeatherRepositoryFailResponse>> GetForecastWeatherDataAsync( Location location, CancellationToken cancellationToken = default );
	}
}
