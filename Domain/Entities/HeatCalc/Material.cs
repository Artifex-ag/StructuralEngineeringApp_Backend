using Domain.ValueObjects.HeatCalc;

namespace Domain.Entities.HeatCalc
{
	public class Material
	{
		public int Id { get; set; }
		public bool IsStandardMaterial { get; set; }

		public required string MaterialDescription { get; set; }
		public int Density { get; set; }

		public required ThermalConductivityCoeff ThermalConductivity { get; set; }
		public required HeatAbsorptionCoeff HeatAbsorption { get; set; }

		public double WaterVaporPermeability { get; set; }

		public int? MaterialSubClassId { get; set; }
		public MaterialSubClass? MaterialSubClass { get; set; }

		public int? MaterialClassId { get; set; }
		public MaterialClass? MaterialClass { get; set; }

		public int? MaterialCategoryId { get; set; }
		public MaterialCategory? MaterialCategory { get; set; }
	}
}
