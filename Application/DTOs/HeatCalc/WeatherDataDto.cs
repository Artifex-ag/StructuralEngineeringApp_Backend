using Domain.Enums.HeatCalc;

namespace Application.DTOs.HeatCalc
{
	public class WeatherDataDto
	{
		public int CityWeatherDataId { get; set; }
		public DurationType Duration { get; set; }
		public double Security { get; set; }
		public int Temperature { get; set; }
	}
}
