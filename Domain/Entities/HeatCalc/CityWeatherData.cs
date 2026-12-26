namespace Domain.Entities.HeatCalc
{
	public class CityWeatherData
	{
		public int Id { get; set; }

		public int CityId { get; set; }
		public required City City { get; set; }

		public int WeatherConditionId { get; set; }
		public required WeatherCondition WeatherCondition { get; set; }

		public int Temperature { get; set; }
	}
}
