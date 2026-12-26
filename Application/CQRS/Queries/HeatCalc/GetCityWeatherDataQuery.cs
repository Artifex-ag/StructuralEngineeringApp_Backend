using Application.DTOs.HeatCalc;
using MediatR;

namespace Application.CQRS.Queries.HeatCalc
{
	public sealed record GetCityWeatherDataQuery(int cityId) : IRequest<CityWeatherDataResponceDto>
	{
	}
}
