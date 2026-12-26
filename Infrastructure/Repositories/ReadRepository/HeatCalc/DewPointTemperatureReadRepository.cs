using DataContext.EFCore;
using Domain.Entities.HeatCalc;
using Domain.Interfaces.Repositories.HeatCalc;
using Microsoft.EntityFrameworkCore;
using System.Numerics;

namespace Infrastructure.Repositories.ReadRepository.HeatCalc
{
	public class DewPointTemperatureReadRepository : HeatCalcReadRepository<DewPointTemperature>, IDewPointTemperatureReadRepository
	{
		public DewPointTemperatureReadRepository(HeatCalcDbContext context ) : base(context) { }
		public async Task<DewPointTemperature> GetDewPointTemperatureSimple(double temperature, double humidity, CancellationToken token = default)
		{
			var dewPointData = await _dbSet
				.AsNoTracking()
				.FirstOrDefaultAsync(dpt => dpt.Temperature == temperature && dpt.Humidity == humidity, token);

			if (dewPointData == null)
			{
				throw new KeyNotFoundException($"Точка с параметрами T:{temperature}, H:{humidity} не найдена в таблице.");
			}

			return dewPointData;
		}
		public async Task<List<DewPointTemperature>> GetDewPointTemperatureLinearInterpolByTemperature(double temperature, double humidity, CancellationToken token = default)
		{
			var dewPointDataList = await _dbSet
				.AsNoTracking()
				.Where(dpt => (dpt.Temperature == Math.Floor(temperature) || dpt.Temperature == Math.Ceiling(temperature)) &&
								dpt.Humidity == humidity)
				.OrderBy(dpt => dpt.Temperature)
				.ToListAsync(token);

			if (dewPointDataList.Count < 2)
			{
				throw new InvalidOperationException("Недостаточно опорных точек в БД для проведения интерполяции по температуре.");
			}

			return dewPointDataList;
		}
		public async Task<List<DewPointTemperature>> GetDewPointTemperatureLinearInterpolByHumidity(double temperature, double humidity, CancellationToken token = default)
		{
			var dewPointDataList = await _dbSet
				.AsNoTracking()
				.Where(dpt => (dpt.Humidity == Math.Truncate(humidity/5)*5 || dpt.Humidity == Math.Truncate(humidity/5+1)*5) &&
								dpt.Temperature == temperature)
				.OrderBy(dpt => dpt.Humidity)
				.ToListAsync(token);

			if (dewPointDataList.Count < 2)
			{
				throw new InvalidOperationException("Недостаточно опорных точек в БД для проведения интерполяции по влажности.");
			}

			return dewPointDataList;
		}
		public async Task<List<DewPointTemperature>> GetDewPointTemperatureBilinearInterpol(double temperature, double humidity, CancellationToken token = default)
		{
			var dewPointDataList = await _dbSet
				.AsNoTracking()
				.Where(dpt => (dpt.Temperature == Math.Floor(temperature) || dpt.Temperature == Math.Ceiling(temperature)) &&
								(dpt.Humidity == Math.Truncate(humidity / 5) * 5 || dpt.Humidity == Math.Truncate(humidity / 5 + 1) * 5))
				.OrderBy(dpt => dpt.Temperature)
				.ThenBy(dpt => dpt.Humidity)
				.ToListAsync(token);

			if (dewPointDataList.Count < 4)
			{
				throw new InvalidOperationException("В базе данных отсутствует сетка точек 2x2, необходимая для билинейной интерполяции.");
			}

			return dewPointDataList;
		}

	}
}
