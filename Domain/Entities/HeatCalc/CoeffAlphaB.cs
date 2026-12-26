namespace Domain.Entities.HeatCalc
{
	public class CoeffAlphaB
	{
		public int Id { get; set; }
		public required string Title { get; set; }
		public double Value { get; set; }
		public bool IsWall { get; set; }
		public bool IsRoof { get; set; }
		public bool IsSlab { get; set; }
	}
}
