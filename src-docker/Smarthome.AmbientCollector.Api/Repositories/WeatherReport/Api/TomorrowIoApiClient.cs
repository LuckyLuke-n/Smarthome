using Microsoft.Extensions.Options;
using System.Net;
using System.Text.Json;
using System.Text.Json.Serialization;
using Smarthome.AmbientCollector.Api.Extensions;

namespace Smarthome.AmbientCollector.Api.Repositories.WeatherReport.Api
{
	public class TomorrowIoApiClient : IWeatherRepository
	{
		private WeatherApiConfiguration WeatherApiConfiguration { get; }
		private IHttpClientFactory HttpClientFactory { get; }
		private ILogger<TomorrowIoApiClient> Logger { get; }

		public TomorrowIoApiClient( IOptions<WeatherApiConfiguration> weatherApiOptions, IHttpClientFactory httpClientFactory, ILogger<TomorrowIoApiClient> logger )
		{
			WeatherApiConfiguration = weatherApiOptions.Value;
			HttpClientFactory = httpClientFactory;
			Logger = logger;

			if ( string.IsNullOrEmpty( WeatherApiConfiguration.EndpointRealtime ) )
				Logger.LogWarning( "Weather api configuration realtime url not set." );
			
			if ( string.IsNullOrEmpty( WeatherApiConfiguration.EndpointForecast ) )
				Logger.LogWarning( "Weather api configuration forecast url not set." );

			if ( string.IsNullOrEmpty( WeatherApiConfiguration.ApiKey ) )
				Logger.LogWarning( "Weather api key not set." );
		}

		public async Task<WeatherRepositoryResponse<RealtimeWeatherReport, WeatherRepositoryFailResponse>> GetRealtimeWeatherDataAsync( Core.DomainObjects.Location location, CancellationToken cancellationToken )
		{
			var client = HttpClientFactory.CreateClient();
			client.BaseAddress = new Uri( WeatherApiConfiguration.EndpointRealtime );


			HttpResponseMessage response;
			try
			{
				response = await client.GetAsync( $"?location={location.City}&apikey={WeatherApiConfiguration.ApiKey}", cancellationToken ).ConfigureAwait( false );
			}
			catch (Exception e)
			{
				Logger.LogError( e, "Error while calling tomorrow.io api." );
				return WeatherRepositoryResponse<RealtimeWeatherReport, WeatherRepositoryFailResponse>.CreateFail( new() { StatusCode = HttpStatusCode.InternalServerError, Message = e.Message } );
			}
			
			if ( !response.IsSuccessStatusCode )
			{
				string errorContent = await response.Content.ReadAsStringAsync( cancellationToken ).ConfigureAwait( false );
				return WeatherRepositoryResponse<RealtimeWeatherReport, WeatherRepositoryFailResponse>.CreateFail( new() { StatusCode = response?.StatusCode ?? HttpStatusCode.InternalServerError, Message = errorContent } );
			}

			var content = await response.Content.ReadAsStringAsync( cancellationToken ).ConfigureAwait( false );

			TomorrowIoRealtimeDto? dto = null;
			try
			{
				JsonSerializerOptions options = new()
				{
					PropertyNameCaseInsensitive = true,
					UnmappedMemberHandling = JsonUnmappedMemberHandling.Skip
				};
				dto = JsonSerializer.Deserialize<TomorrowIoRealtimeDto>( content, options );
			}
			catch ( JsonException ex )
			{
				Logger.LogWarning( ex, "Could no deserialize result from tomorrow.io api." );
			}

			if ( dto is null )
				return WeatherRepositoryResponse<RealtimeWeatherReport, WeatherRepositoryFailResponse>.CreateFail( new() { StatusCode = HttpStatusCode.InternalServerError, Message = "Could no deserialize result from tomorrow.io api." } );

			var weatherReport = dto.ToRealtimeWeatherReport();

			return WeatherRepositoryResponse<RealtimeWeatherReport, WeatherRepositoryFailResponse>.CreateSuccess( weatherReport );
		}

		public async Task<WeatherRepositoryResponse<ForecastWeatherReport, WeatherRepositoryFailResponse>> GetForecastWeatherDataAsync(Core.DomainObjects.Location location, CancellationToken cancellationToken = default)
		{
			var client = HttpClientFactory.CreateClient();
			client.BaseAddress = new Uri( WeatherApiConfiguration.EndpointForecast );


			HttpResponseMessage response;
			try
			{
				response = await client.GetAsync( $"?location={location.City}&apikey={WeatherApiConfiguration.ApiKey}", cancellationToken ).ConfigureAwait( false );
			}
			catch (Exception e)
			{
				Logger.LogError( e, "Error while calling tomorrow.io api." );
				return WeatherRepositoryResponse<ForecastWeatherReport, WeatherRepositoryFailResponse>.CreateFail( new() { StatusCode = HttpStatusCode.InternalServerError, Message = e.Message } );
			}
			
			if ( !response.IsSuccessStatusCode )
			{
				string errorContent = await response.Content.ReadAsStringAsync( cancellationToken ).ConfigureAwait( false );
				return WeatherRepositoryResponse<ForecastWeatherReport, WeatherRepositoryFailResponse>.CreateFail( new() { StatusCode = response?.StatusCode ?? HttpStatusCode.InternalServerError, Message = errorContent } );
			}

			var content = await response.Content.ReadAsStringAsync( cancellationToken ).ConfigureAwait( false );

			TomorrowIoForecastDto? dto = null;
			try
			{
				JsonSerializerOptions options = new()
				{
					PropertyNameCaseInsensitive = true,
					UnmappedMemberHandling = JsonUnmappedMemberHandling.Skip
				};
				dto = JsonSerializer.Deserialize<TomorrowIoForecastDto>( content, options );
			}
			catch ( JsonException ex )
			{
				Logger.LogWarning( ex, "Could no deserialize result from tomorrow.io api." );
			}

			if ( dto is null )
				return WeatherRepositoryResponse<ForecastWeatherReport, WeatherRepositoryFailResponse>.CreateFail( new() { StatusCode = HttpStatusCode.InternalServerError, Message = "Could no deserialize result from tomorrow.io api." } );

			var weatherReport = dto.ToForecastWeatherReport();

			return WeatherRepositoryResponse<ForecastWeatherReport, WeatherRepositoryFailResponse>.CreateSuccess( weatherReport );
		}
	}
}
