namespace Domain.Entities.HeatCalc
{
	public class MaterialCategory
	{
		public int Id { get; set; }
		public required string Title { get; set; }
		public List<Material>? Materials { get; set; }
	}
}
