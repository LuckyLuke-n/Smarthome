using Smarthome.AmbientCollector.Api.Extensions;
using Smarthome.AmbientCollector.Api.Repositories.WeatherReport.Api;

namespace Smarthome.AmbientCollector.Test;

public class WeatherApiMappingTests
{
        [Fact]
    public void ToForecastWeatherReport_ReturnsMaximumPrecipitationProbability()
    {
        var dto = new TomorrowIoForecastDto
        {
            Timelines = new TomorrowIoForecastTimelines
            {
                Minutely =
                [
                    new TomorrowIoForecastTimeline { Values = new TomorrowIoForecastValues { PrecipitationProbability = 12.5 } },
                    new TomorrowIoForecastTimeline { Values = new TomorrowIoForecastValues { PrecipitationProbability = 47.8 } },
                    new TomorrowIoForecastTimeline { Values = new TomorrowIoForecastValues { PrecipitationProbability = 20 } },
                ]
            }
        };

        var report = dto.ToForecastWeatherReport();

        Assert.Equal(47.8, report.PrecipitationProbability);
    }

    [Theory]
    [InlineData(false, false)]
    [InlineData(true, false)]
    [InlineData(false, true)]
    public void ToForecastWeatherReport_MissingMinutelyDataDefaultsPrecipitationProbabilityToZero(bool nullTimelines, bool nullMinutely)
    {
        var dto = new TomorrowIoForecastDto
        {
            Timelines = nullTimelines
                ? null
                : new TomorrowIoForecastTimelines
                {
                    Minutely = nullMinutely ? null : [],
                }
        };

        var report = dto.ToForecastWeatherReport();

        Assert.Equal(0, report.PrecipitationProbability);
    }

    [Fact]
    public void ToForecastWeatherReport_NullValuesEntryDefaultsPrecipitationProbabilityToZero()
    {
        var dto = new TomorrowIoForecastDto
        {
            Timelines = new TomorrowIoForecastTimelines
            {
                Minutely =
                [
                    new TomorrowIoForecastTimeline { Values = new TomorrowIoForecastValues { PrecipitationProbability = 47.8 } },
                    new TomorrowIoForecastTimeline { Values = null },
                ]
            }
        };

        var report = dto.ToForecastWeatherReport();

        Assert.Equal(0, report.PrecipitationProbability);
    }

    [Fact]
    public void ToForecastWeatherReport_NullTimelineEntryDefaultsPrecipitationProbabilityToZero()
    {
        var dto = new TomorrowIoForecastDto
        {
            Timelines = new TomorrowIoForecastTimelines
            {
                Minutely =
                [
                    new TomorrowIoForecastTimeline { Values = new TomorrowIoForecastValues { PrecipitationProbability = 47.8 } },
                    null!,
                ]
            }
        };

        var report = dto.ToForecastWeatherReport();

        Assert.Equal(0, report.PrecipitationProbability);
    }

    [Fact]
    public void ToForecastWeatherReport_IgnoresNullPrecipitationPercentagesWhenFindingMaximum()
    {
        var dto = new TomorrowIoForecastDto
        {
            Timelines = new TomorrowIoForecastTimelines
            {
                Minutely =
                [
                    new TomorrowIoForecastTimeline { Values = new TomorrowIoForecastValues { PrecipitationProbability = null } },
                    new TomorrowIoForecastTimeline { Values = new TomorrowIoForecastValues { PrecipitationProbability = 47.8 } },
                ]
            }
        };

        var report = dto.ToForecastWeatherReport();

        Assert.Equal(47.8, report.PrecipitationProbability);
    }

    [Fact]
    public void ToForecastWeatherReport_AllPrecipitationPercentagesNullDefaultsToZero()
    {
        var dto = new TomorrowIoForecastDto
        {
            Timelines = new TomorrowIoForecastTimelines
            {
                Minutely =
                [
                    new TomorrowIoForecastTimeline { Values = new TomorrowIoForecastValues { PrecipitationProbability = null } },
                    new TomorrowIoForecastTimeline { Values = new TomorrowIoForecastValues { PrecipitationProbability = null } },
                ]
            }
        };

        var report = dto.ToForecastWeatherReport();

        Assert.Equal(0, report.PrecipitationProbability);
    }

}