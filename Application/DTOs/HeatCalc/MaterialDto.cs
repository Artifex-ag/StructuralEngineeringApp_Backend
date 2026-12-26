namespace Application.DTOs.HeatCalc
{
	public class MaterialDto
	{
		public int Id { get; set; }
		public bool IsStandardMaterial { get; set; }

		public required string MaterialDescription { get; set; }
		public int Density { get; set; }

		public required ThermalConductivityCoeffDto ThermalConductivity { get; set; }
		public required HeatAbsorptionCoeffDto HeatAbsorption { get; set; }

		public double WaterVaporPermeability { get; set; }

		public int? MaterialSubClassId { get; set; }

		public int? MaterialClassId { get; set; }

		public int? MaterialCategoryId { get; set; }
	}
}
