namespace Application.DTOs.HeatCalc
{
	public class MaterialSubClassDto
	{
		public int Id { get; set; }
		public required string Title { get; set; }

		public int MaterialClassId { get; set; }
	}
}
