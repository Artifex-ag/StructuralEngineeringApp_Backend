namespace Domain.Entities.HeatCalc
{
	public class BuildingType
	{
		public int Id { get; set; }
		public required string Title { get; set; }
		public int Temperature { get; set; }
		public int Humidity { get; set; }
	}
}
