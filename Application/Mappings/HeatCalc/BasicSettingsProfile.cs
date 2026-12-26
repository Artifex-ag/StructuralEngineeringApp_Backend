using Application.DTOs.HeatCalc;
using Domain.Entities.HeatCalc;
using AutoMapper;
using Domain.ValueObjects.HeatCalc;


namespace Application.Mappings.HeatCalc
{
	public sealed class BasicSettingsProfile : Profile
	{
		public BasicSettingsProfile() 
		{
			// d - destination, то есть это Dto (последний тип дженерика)
			// o - options, или параметр для добавления настроек маппинга
			// s - source, или источник данных, т.е. первый тип дженерика
			CreateMap<Region, RegionDto>()
				.ForMember(d => d.Id, o => o.MapFrom(s => s.Id))
				.ForMember(d => d.Name, o => o.MapFrom(s => s.Name));
			
			CreateMap<City, CityDto>()
				.ForMember(d => d.Id, o => o.MapFrom(s => s.Id))
				.ForMember(d => d.Name, o => o.MapFrom(s => s.Name))
				.ForMember(d => d.RegionId, o => o.MapFrom(s => s.RegionId));

			CreateMap<BuildingType, BuildingTypeDto>()
				.ForMember(d => d.Id, o => o.MapFrom(s => s.Id))
				.ForMember(d => d.Title, o => o.MapFrom(s => s.Title))
				.ForMember(d => d.Temperature, o => o.MapFrom(s => s.Temperature))
				.ForMember(d => d.Humidity, o => o.MapFrom(s => s.Humidity));

			CreateMap<DesignTemperatureDifference, DesignTemperatureDifferenceDto>()
				.ForMember(d => d.Id, o => o.MapFrom(s => s.Id))
				.ForMember(d => d.Title, o => o.MapFrom(s => s.Title));

			CreateMap<CoeffAlphaB, CoeffAlphaBDto>()
				.ForMember(d => d.Id, o => o.MapFrom(s => s.Id))
				.ForMember(d => d.Title, o => o.MapFrom(s => s.Title))
				.ForMember(d => d.Value, o => o.MapFrom(s => s.Value))
				.ForMember(d => d.IsWall, o => o.MapFrom(s => s.IsWall))
				.ForMember(d => d.IsRoof, o => o.MapFrom(s => s.IsRoof))
				.ForMember(d => d.IsSlab, o => o.MapFrom(s => s.IsSlab));
			
			CreateMap<CoeffAlphaN, CoeffAlphaNDto>()
				.ForMember(d => d.Id, o => o.MapFrom(s => s.Id))
				.ForMember(d => d.Title, o => o.MapFrom(s => s.Title))
				.ForMember(d => d.Value, o => o.MapFrom(s => s.Value))
				.ForMember(d => d.IsWall, o => o.MapFrom(s => s.IsWall))
				.ForMember(d => d.IsRoof, o => o.MapFrom(s => s.IsRoof))
				.ForMember(d => d.IsSlab, o => o.MapFrom(s => s.IsSlab));
			
			CreateMap<CoeffN, CoeffNDto>()
				.ForMember(d => d.Id, o => o.MapFrom(s => s.Id))
				.ForMember(d => d.Title, o => o.MapFrom(s => s.Title))
				.ForMember(d => d.Value, o => o.MapFrom(s => s.Value))
				.ForMember(d => d.IsWall, o => o.MapFrom(s => s.IsWall))
				.ForMember(d => d.IsRoof, o => o.MapFrom(s => s.IsRoof))
				.ForMember(d => d.IsSlab, o => o.MapFrom(s => s.IsSlab));

			CreateMap<MaterialCategory, MaterialCategoryDto>()
				.ForMember(d => d.Id, o => o.MapFrom(s => s.Id))
				.ForMember(d => d.Title, o => o.MapFrom(s => s.Title));

			CreateMap<MaterialClass, MaterialClassDto>()
				.ForMember(d => d.Id, o => o.MapFrom(s => s.Id))
				.ForMember(d => d.Title, o => o.MapFrom(s => s.Title));

			CreateMap<MaterialSubClass, MaterialSubClassDto>()
				.ForMember(d => d.Id, o => o.MapFrom(s => s.Id))
				.ForMember(d => d.Title, o => o.MapFrom(s => s.Title))
				.ForMember(d => d.MaterialClassId, o => o.MapFrom(s => s.MaterialClassId));

			CreateMap<Material, MaterialDto>()
				.ForMember(d => d.Id, o => o.MapFrom(s => s.Id))
				.ForMember(d => d.IsStandardMaterial, o => o.MapFrom(s => s.IsStandardMaterial))
				.ForMember(d => d.MaterialDescription, o => o.MapFrom(s => s.MaterialDescription))
				.ForMember(d => d.Density, o => o.MapFrom(s => s.Density))
				.ForMember(d => d.ThermalConductivity, o => o.MapFrom(s => s.ThermalConductivity))
				.ForMember(d => d.HeatAbsorption, o => o.MapFrom(s => s.HeatAbsorption))
				.ForMember(d => d.WaterVaporPermeability, o => o.MapFrom(s => s.WaterVaporPermeability))
				.ForMember(d => d.MaterialSubClassId, o => o.MapFrom(s => s.MaterialSubClassId))
				.ForMember(d => d.MaterialClassId, o => o.MapFrom(s => s.MaterialClassId))
				.ForMember(d => d.MaterialCategoryId, o => o.MapFrom(s => s.MaterialCategoryId));

			// Настрйка маппинга для свойств с Value Objects
			CreateMap<ThermalConductivityCoeff, ThermalConductivityCoeffDto>()
				.ForMember(d => d.A, o => o.MapFrom(s => s.A))
				.ForMember(d => d.B, o => o.MapFrom(s => s.B));

			CreateMap<HeatAbsorptionCoeff, HeatAbsorptionCoeffDto>()
				.ForMember(d => d.A, o => o.MapFrom(s => s.A))
				.ForMember(d => d.B, o => o.MapFrom(s => s.B));
			
		}
	}
}
