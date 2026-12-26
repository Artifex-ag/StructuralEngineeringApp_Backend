namespace Domain.Entities.HeatCalc
{
	public class DesignTemperatureDifference
	{
		public int Id { get; set; }
		public required string Title { get; set; }
		public string WallValue { get; set; }
		public string RoofValue { get; set; }
		public string SlabValue { get; set; }
	}
}
