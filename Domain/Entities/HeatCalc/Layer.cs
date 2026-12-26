namespace Domain.Entities.HeatCalc
{
	public class Layer
	{
		public int Id { get; set; }

		public int MaterialId { get; set; }
		public required Material Material { get; set; }
		
		public int StructureId { get; set; }
		public required Structure Structure { get; set; }
	}
}
