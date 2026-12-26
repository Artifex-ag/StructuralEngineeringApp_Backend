using Domain.Entities.HeatCalc;
using Domain.Interfaces.Repositories;

namespace Domain.Interfaces.Repositories.HeatCalc
{
	public interface ICityWeatherDataReadRepository: IReadRepository<CityWeatherData>
	{
		Task<IReadOnlyList<CityWeatherData>> GetCityWeatherDataByIdAsync(int CityId, CancellationToken token = default);
	}
}
