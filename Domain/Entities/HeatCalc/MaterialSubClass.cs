namespace Domain.Entities.HeatCalc
{
	public class MaterialSubClass
	{
		public int Id { get; set; }
		public required string Title { get; set; }

		public int MaterialClassId { get; set; }
		public MaterialClass? MaterialClass { get; set; }

		public List<Material>? Materials { get; set; }
	}
}
