using Domain.Entities.HeatCalc;

namespace Application.DTOs.HeatCalc
{
	public class BasicSettingsResponceDto
	{
		public required List<RegionDto> Regions { get; set; }
		public required List<CityDto> Cities { get; set; }

		public required List<BuildingTypeDto> BuildingTypes { get; set; }
		public required List<DesignTemperatureDifferenceDto> DesignTemperatureDifferences { get; set; }
		public required List<CoeffAlphaBDto> CoeffAlphaBs { get; set; }
		public required List<CoeffAlphaNDto> CoeffAlphaNs { get; set; }
		public required List<CoeffNDto> CoeffNs { get; set; }

		public required List<MaterialCategoryDto> MaterialCategories { get; set; }
		public required List<MaterialClassDto> MaterialClasses { get; set; }
		public required List<MaterialSubClassDto> MaterialSubClasses { get; set; }
		public required List<MaterialDto> Materials { get; set; }
	}
}
