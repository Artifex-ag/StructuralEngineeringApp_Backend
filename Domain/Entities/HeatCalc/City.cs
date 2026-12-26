namespace Domain.Entities.HeatCalc
{
	public class City
	{
		public int Id { get; set; }
		public required string Name { get; set; }

		public int RegionId { get; set; }
		public required Region Region { get; set; }

		public List<WeatherCondition> WeatherConditions { get; set; }
		public List<CityWeatherData> CityWeatherData { get; set; }
	}
}
