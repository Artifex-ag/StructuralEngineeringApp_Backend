using Domain.Enums.HeatCalc;

namespace Domain.Entities.HeatCalc
{
	public class Structure
	{
		public int Id { get; set; }
		public required string ProjectName { get; set; }
		public required string StructureName { get; set; }
		public StructureType StructureType { get; set; }
		public DateOnly CreationDate { get; set; }

		public int? RegionId { get; set; }
		public Region? Region { get; set; }

		public int? CityId { get; set; }
		public City? City { get; set; }

		public int? BuildingTypeId { get; set; }
		public BuildingType? BuildingType { get; set; }

		public int? CoeffAlphaBId { get; set; }
		public CoeffAlphaB? CoeffAlphaB { get; set; }

		public int? CoeffAlphaNId { get; set; }
		public CoeffAlphaN? CoeffAlphaN { get; set; }

		public int? CoeffNId { get; set; }
		public CoeffN? CoeffN { get; set; }

		public int? DesignTemperatureDifferenceId { get; set; }
		public DesignTemperatureDifference? DesignTemperatureDifference { get; set; }

		public List<Layer>? Layers { get; set; }

	}
}
