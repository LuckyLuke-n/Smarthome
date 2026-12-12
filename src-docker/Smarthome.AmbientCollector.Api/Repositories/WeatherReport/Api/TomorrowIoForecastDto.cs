namespace Smarthome.AmbientCollector.Api.Repositories.WeatherReport.Api;

public class TomorrowIoForecastDto
{
    public TomorrowIoForecastTimelines? Timelines { get; set; }
    public Location? Location { get; set; }
}

public class TomorrowIoForecastTimelines
{
    public List<TomorrowIoForecastTimeline>? Minutely { get; set; }
    public List<TomorrowIoForecastTimeline>? Hourly { get; set; }
    public List<TomorrowIoDailyForecastTimeline>? Daily { get; set; }
}

public class TomorrowIoForecastTimeline
{
    public DateTime Time { get; set; }
    public TomorrowIoForecastValues? Values { get; set; }
}

public class TomorrowIoForecastValues
{
    public double? AltimeterSetting { get; set; }
    public double? CloudBase { get; set; }
    public double? CloudCeiling { get; set; }
    public double? CloudCover { get; set; }
    public double? DewPoint { get; set; }
    public double? Evapotranspiration { get; set; }
    public double? FreezingRainIntensity { get; set; }
    public double? Humidity { get; set; }
    public double? IceAccumulation { get; set; }
    public double? IceAccumulationLwe { get; set; }
    public double? PrecipitationProbability { get; set; }
    public double? PressureSeaLevel { get; set; }
    public double? PressureSurfaceLevel { get; set; }
    public double? RainAccumulation { get; set; }
    public double? RainIntensity { get; set; }
    public double? SleetAccumulation { get; set; }
    public double? SleetAccumulationLwe { get; set; }
    public double? SleetIntensity { get; set; }
    public double? SnowAccumulation { get; set; }
    public double? SnowAccumulationLwe { get; set; }
    public double? SnowDepth { get; set; }
    public double? SnowIntensity { get; set; }
    public double? Temperature { get; set; }
    public double? TemperatureApparent { get; set; }
    public double? UvHealthConcern { get; set; }
    public double? UvIndex { get; set; }
    public double? Visibility { get; set; }
    public double? WeatherCode { get; set; }
    public double? WindDirection { get; set; }
    public double? WindGust { get; set; }
    public double? WindSpeed { get; set; }
}

public class TomorrowIoDailyForecastTimeline
{
    public DateTime Time { get; set; }
    public TomorrowIoDailyForecastValues? Values { get; set; }
}

public class TomorrowIoDailyForecastValues
{
    public double? AltimeterSettingAvg { get; set; }
    public double? AltimeterSettingMax { get; set; }
    public double? AltimeterSettingMin { get; set; }
    public double? CloudBaseAvg { get; set; }
    public double? CloudBaseMax { get; set; }
    public double? CloudBaseMin { get; set; }
    public double? CloudCeilingAvg { get; set; }
    public double? CloudCeilingMax { get; set; }
    public double? CloudCeilingMin { get; set; }
    public double? CloudCoverAvg { get; set; }
    public double? CloudCoverMax { get; set; }
    public double? CloudCoverMin { get; set; }
    public double? DewPointAvg { get; set; }
    public double? DewPointMax { get; set; }
    public double? DewPointMin { get; set; }
    public double? EvapotranspirationAvg { get; set; }
    public double? EvapotranspirationMax { get; set; }
    public double? EvapotranspirationMin { get; set; }
    public double? EvapotranspirationSum { get; set; }
    public double? FreezingRainIntensityAvg { get; set; }
    public double? FreezingRainIntensityMax { get; set; }
    public double? FreezingRainIntensityMin { get; set; }
    public double? HumidityAvg { get; set; }
    public double? HumidityMax { get; set; }
    public double? HumidityMin { get; set; }
    public double? IceAccumulationAvg { get; set; }
    public double? IceAccumulationMax { get; set; }
    public double? IceAccumulationMin { get; set; }
    public double? IceAccumulationSum { get; set; }
    public double? IceAccumulationLweAvg { get; set; }
    public double? IceAccumulationLweMax { get; set; }
    public double? IceAccumulationLweMin { get; set; }
    public double? IceAccumulationLweSum { get; set; }
    public DateTime? MoonriseTime { get; set; }
    public DateTime? MoonsetTime { get; set; }
    public double? PrecipitationProbabilityAvg { get; set; }
    public double? PrecipitationProbabilityMax { get; set; }
    public double? PrecipitationProbabilityMin { get; set; }
    public double? PressureSeaLevelAvg { get; set; }
    public double? PressureSeaLevelMax { get; set; }
    public double? PressureSeaLevelMin { get; set; }
    public double? PressureSurfaceLevelAvg { get; set; }
    public double? PressureSurfaceLevelMax { get; set; }
    public double? PressureSurfaceLevelMin { get; set; }
    public double? RainAccumulationAvg { get; set; }
    public double? RainAccumulationMax { get; set; }
    public double? RainAccumulationMin { get; set; }
    public double? RainAccumulationSum { get; set; }
    public double? RainIntensityAvg { get; set; }
    public double? RainIntensityMax { get; set; }
    public double? RainIntensityMin { get; set; }
    public double? SleetAccumulationAvg { get; set; }
    public double? SleetAccumulationMax { get; set; }
    public double? SleetAccumulationMin { get; set; }
    public double? SleetAccumulationSum { get; set; }
    public double? SleetAccumulationLweAvg { get; set; }
    public double? SleetAccumulationLweMax { get; set; }
    public double? SleetAccumulationLweMin { get; set; }
    public double? SleetAccumulationLweSum { get; set; }
    public double? SleetIntensityAvg { get; set; }
    public double? SleetIntensityMax { get; set; }
    public double? SleetIntensityMin { get; set; }
    public double? SnowAccumulationAvg { get; set; }
    public double? SnowAccumulationMax { get; set; }
    public double? SnowAccumulationMin { get; set; }
    public double? SnowAccumulationSum { get; set; }
    public double? SnowAccumulationLweAvg { get; set; }
    public double? SnowAccumulationLweMax { get; set; }
    public double? SnowAccumulationLweMin { get; set; }
    public double? SnowAccumulationLweSum { get; set; }
    public double? SnowDepthAvg { get; set; }
    public double? SnowDepthMax { get; set; }
    public double? SnowDepthMin { get; set; }
    public double? SnowDepthSum { get; set; }
    public double? SnowIntensityAvg { get; set; }
    public double? SnowIntensityMax { get; set; }
    public double? SnowIntensityMin { get; set; }
    public DateTime? SunriseTime { get; set; }
    public DateTime? SunsetTime { get; set; }
    public double? TemperatureApparentAvg { get; set; }
    public double? TemperatureApparentMax { get; set; }
    public double? TemperatureApparentMin { get; set; }
    public double? TemperatureAvg { get; set; }
    public double? TemperatureMax { get; set; }
    public double? TemperatureMin { get; set; }
    public double? UvHealthConcernAvg { get; set; }
    public double? UvHealthConcernMax { get; set; }
    public double? UvHealthConcernMin { get; set; }
    public double? UvIndexAvg { get; set; }
    public double? UvIndexMax { get; set; }
    public double? UvIndexMin { get; set; }
    public double? VisibilityAvg { get; set; }
    public double? VisibilityMax { get; set; }
    public double? VisibilityMin { get; set; }
    public double? WeatherCodeAvg { get; set; }
    public double? WeatherCodeMax { get; set; }
    public double? WeatherCodeMin { get; set; }
    public double? WindDirectionAvg { get; set; }
    public double? WindDirectionMax { get; set; }
    public double? WindDirectionMin { get; set; }
    public double? WindGustAvg { get; set; }
    public double? WindGustMax { get; set; }
    public double? WindGustMin { get; set; }
    public double? WindSpeedAvg { get; set; }
    public double? WindSpeedMax { get; set; }
    public double? WindSpeedMin { get; set; }
}