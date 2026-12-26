using Application.CQRS.Queries.HeatCalc;
using Application.DTOs.HeatCalc;
using Domain.Entities.HeatCalc;
using AutoMapper;
using MediatR;
using Domain.Interfaces.Repositories.HeatCalc;


namespace Application.Handlers.HeatCalc
{
	public class GetBasicSettingsHandler : IRequestHandler<GetBasicSettingsQuery, BasicSettingsResponceDto?>
	{
		private readonly IRegionsReadRepository _regionsReadRepository;
		private readonly ICitiesReadRepository _cityReadRepository;
		private readonly IBuildingTypeReadRepository _buildingTypeReadRepository;
		private readonly IDesignTemperatureDifferenceReadRepository _designTemperatureDifferenceReadRepository;
		private readonly ICoeffAlphaBReadRepository _coeffAlphaBReadRepository;
		private readonly ICoeffAlphaNReadRepository _coeffAlphaNReadRepository;
		private readonly ICoeffNReadRepository _coeffNReadRepository;
		private readonly IMaterialCategoriesReadRepository _materialCategoriesReadRepository;
		private readonly IMaterialClassesReadRepository _materialClassesReadRepository;
		private readonly IMaterialSubClassesReadRepository _materialSubClassesReadRepository;
		private readonly IMaterialsReadRepository _materialsReadRepository;
		private readonly IMapper _mapper;

		public GetBasicSettingsHandler(IRegionsReadRepository regionsReadRepository,
											ICitiesReadRepository citiesReadRepository,
											IBuildingTypeReadRepository buildingTypeReadRepository,
											IDesignTemperatureDifferenceReadRepository designTemperatureDifferenceReadRepository,
											ICoeffAlphaBReadRepository coeffAlphaBReadRepository,
											ICoeffAlphaNReadRepository coeffAlphaNReadRepository,
											ICoeffNReadRepository coeffNReadRepository,
											IMaterialCategoriesReadRepository materialCategoriesReadRepository,
											IMaterialClassesReadRepository materialClassesReadRepository,
											IMaterialSubClassesReadRepository materialSubClassesReadRepository,
											IMaterialsReadRepository materialMaterialsReadRepository,
											IMapper mapper)
		{
			_regionsReadRepository = regionsReadRepository;
			_cityReadRepository = citiesReadRepository;
			_buildingTypeReadRepository = buildingTypeReadRepository;
			_designTemperatureDifferenceReadRepository = designTemperatureDifferenceReadRepository;
			_coeffAlphaBReadRepository = coeffAlphaBReadRepository;
			_coeffAlphaNReadRepository = coeffAlphaNReadRepository;
			_coeffNReadRepository = coeffNReadRepository;
			_materialCategoriesReadRepository = materialCategoriesReadRepository;
			_materialClassesReadRepository = materialClassesReadRepository;
			_materialSubClassesReadRepository = materialSubClassesReadRepository;
			_materialsReadRepository = materialMaterialsReadRepository;
			_mapper = mapper;
		}

		public async Task<BasicSettingsResponceDto?> Handle(GetBasicSettingsQuery query, CancellationToken token)
		{
			var regionList = await _regionsReadRepository.GetAllAsync(token);
			var cityList = await _cityReadRepository.GetAllAsync(token);
			var buildingTypeList = await _buildingTypeReadRepository.GetAllAsync(token);
			var designTempDifferenceList = await _designTemperatureDifferenceReadRepository.GetAllAsync(token);
			var coeffAlphaBList = await _coeffAlphaBReadRepository.GetAllAsync(token);
			var coeffAlphaNList = await _coeffAlphaNReadRepository.GetAllAsync(token);
			var coeffNList = await _coeffNReadRepository.GetAllAsync(token);
			var materialCategoryList = await _materialCategoriesReadRepository.GetAllAsync(token);
			var materialClassList = await _materialClassesReadRepository.GetAllAsync(token);
			var materialSubClassList = await _materialSubClassesReadRepository.GetAllAsync(token);
			var materialList = await _materialsReadRepository.GetAllAsync(token);

			return new BasicSettingsResponceDto
			{
				Regions = (List<RegionDto>)_mapper.Map<IEnumerable<RegionDto>>(regionList),
				Cities = (List<CityDto>)_mapper.Map<IEnumerable<CityDto>>(cityList),
				BuildingTypes = (List<BuildingTypeDto>)_mapper.Map<IEnumerable<BuildingTypeDto>>(buildingTypeList),
				DesignTemperatureDifferences = (List<DesignTemperatureDifferenceDto>)_mapper.Map<IEnumerable<DesignTemperatureDifferenceDto>>(designTempDifferenceList),
				CoeffAlphaBs = (List<CoeffAlphaBDto>)_mapper.Map<IEnumerable<CoeffAlphaBDto>>(coeffAlphaBList),
				CoeffAlphaNs = (List<CoeffAlphaNDto>)_mapper.Map<IEnumerable<CoeffAlphaNDto>>(coeffAlphaNList),
				CoeffNs = (List<CoeffNDto>)_mapper.Map<IEnumerable<CoeffNDto>>(coeffNList),
				MaterialCategories = (List<MaterialCategoryDto>)_mapper.Map<IEnumerable<MaterialCategoryDto>>(materialCategoryList),
				MaterialClasses = (List<MaterialClassDto>)_mapper.Map<IEnumerable<MaterialClassDto>>(materialClassList),
				MaterialSubClasses = (List<MaterialSubClassDto>)_mapper.Map<IEnumerable<MaterialSubClassDto>>(materialSubClassList),
				Materials = (List<MaterialDto>)_mapper.Map<IEnumerable<MaterialDto>>(materialList)
			}; 
		}
	}
}
