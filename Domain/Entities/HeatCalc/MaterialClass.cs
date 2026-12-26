namespace Domain.Entities.HeatCalc
{
	public class MaterialClass
	{
		public int Id { get; set; }
		public required string Title { get; set; }
		public List<MaterialSubClass>? MaterialSubClasses { get; set; }
		public List<Material>? Materials { get; set; }
	}
}
