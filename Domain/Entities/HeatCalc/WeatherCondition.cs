using Domain.Enums.HeatCalc;

namespace Domain.Entities.HeatCalc
{
	public class WeatherCondition
	{
		public int Id { get; set; }
		public DurationType Duration { get; set; }
		public double Security { get; set; }

		public List<City> Cities { get; set; }
		public List<CityWeatherData> CityWeatherData { get; set; }
	}
}
