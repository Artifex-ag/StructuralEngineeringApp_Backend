using Dapper;
using DataContext.EFCore;
using DataContext.Extensions;
using Domain.Interfaces.Repositories;
using Domain.Entities.HeatCalc;
using Microsoft.EntityFrameworkCore;
using Domain.Interfaces.Repositories.HeatCalc;
using Application.DTOs.HeatCalc;


namespace Infrastructure.Repositories.ReadRepository.HeatCalc
{
	public class CityWeatherDataReadRepository: HeatCalcReadRepository<CityWeatherData>, ICityWeatherDataReadRepository
	{
		public CityWeatherDataReadRepository(HeatCalcDbContext context) : base(context)
		{
		}

		public async Task<IReadOnlyList<CityWeatherData>> GetCityWeatherDataByIdAsync(int CityId, CancellationToken token = default)
		{
			return await _context.CityWeatherData
				.Include(cwd => cwd.WeatherCondition)
				.Where(cwd => cwd.CityId == CityId)
				.ToListAsync(token);
		}
	}
}
