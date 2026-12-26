using Domain.Entities.HeatCalc;

namespace Domain.Interfaces.Repositories.HeatCalc
{
	public interface IDewPointTemperatureReadRepository: IReadRepository<DewPointTemperature>
	{
		Task<DewPointTemperature> GetDewPointTemperatureSimple(double temperature, double humidity, CancellationToken token = default);
		Task<List<DewPointTemperature>> GetDewPointTemperatureLinearInterpolByTemperature(double temperature, double humidity, CancellationToken token = default);
		Task<List<DewPointTemperature>> GetDewPointTemperatureLinearInterpolByHumidity(double temperature, double humidity, CancellationToken token = default);
		Task<List<DewPointTemperature>> GetDewPointTemperatureBilinearInterpol(double temperature, double humidity, CancellationToken token = default);
	}
}
