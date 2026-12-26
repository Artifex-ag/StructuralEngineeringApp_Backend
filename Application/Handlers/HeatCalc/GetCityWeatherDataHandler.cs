using Application.CQRS.Queries.HeatCalc;
using Application.DTOs.HeatCalc;
using AutoMapper;
using MediatR;
using Domain.Interfaces.Repositories.HeatCalc;
using System.Linq;


namespace Application.Handlers.HeatCalc
{
	public class GetCityWeatherDataHandler : IRequestHandler<GetCityWeatherDataQuery, CityWeatherDataResponceDto?>
	{
		private readonly ICityWeatherDataReadRepository _cityWeatherDataReadRepository;
		private readonly IMapper _mapper;
		public GetCityWeatherDataHandler(ICityWeatherDataReadRepository cityWeatherDataReadRepository, IMapper mapper)
		{
			_cityWeatherDataReadRepository = cityWeatherDataReadRepository;
			_mapper = mapper;
		}

		public async Task<CityWeatherDataResponceDto> Handle (GetCityWeatherDataQuery query, CancellationToken token)
		{
			var cityWeatherDataList = await _cityWeatherDataReadRepository.GetCityWeatherDataByIdAsync(query.cityId, token);
			return new CityWeatherDataResponceDto
			{
				CityId = query.cityId,
				WeatherData = cityWeatherDataList.Select(data => new WeatherDataDto
				{
					CityWeatherDataId = data.Id,
					Duration = data.WeatherCondition.Duration,
					Security = data.WeatherCondition.Security,
					Temperature = data.Temperature
				}).ToList()
			};

		}
	}
}
