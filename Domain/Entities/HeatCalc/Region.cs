namespace Domain.Entities.HeatCalc
{
	public class Region
	{
		public int Id { get; set; }
		public required string Name { get; set; }
		public required List<City> Cities { get; set; }
	}
}
