namespace Application.DTOs.HeatCalc
{
	public class BuildingTypeDto
	{
		public int Id { get; set; }
		public required string Title { get; set; }
		public int Temperature { get; set; }
		public int Humidity { get; set; }
	}
}
