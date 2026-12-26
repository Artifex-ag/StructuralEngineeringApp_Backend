namespace Application.DTOs.HeatCalc
{
	public class CityWeatherDataResponceDto
	{
		public int CityId { get; set; }
		public List<WeatherDataDto> WeatherData { get; set; } = new();
	}
}
