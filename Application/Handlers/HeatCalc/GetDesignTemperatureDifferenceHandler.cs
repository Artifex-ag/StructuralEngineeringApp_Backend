using Application.CQRS.Queries.HeatCalc;
using Application.DTOs.HeatCalc;
using Application.Helpers;
using AutoMapper;
using Domain.Entities.HeatCalc;
using Domain.Enums.HeatCalc;
using Domain.Interfaces.Repositories.HeatCalc;
using MediatR;
using NCalc;

namespace Application.Handlers.HeatCalc
{
	public class GetDesignTemperatureDifferenceHandler : IRequestHandler<GetDesignTemperatureDifferenceQuery, double>
	{
		private readonly IDesignTemperatureDifferenceReadRepository _designTemperatureDifferenceReadRepository;
		private readonly IDewPointTemperatureReadRepository _dewPointTemperatureReadRepository;
		private readonly IMapper _mapper;
		public GetDesignTemperatureDifferenceHandler(IDesignTemperatureDifferenceReadRepository designTemperatureDifferenceReadRepository,
													IDewPointTemperatureReadRepository dewPointTemperatureReadRepository,
													IMapper mapper)
		{
			_designTemperatureDifferenceReadRepository = designTemperatureDifferenceReadRepository;
			_dewPointTemperatureReadRepository = dewPointTemperatureReadRepository;
			_mapper = mapper;
		}

		public async Task<double> Handle(GetDesignTemperatureDifferenceQuery query, CancellationToken token)
		{
			// находим в БД объект с данными расчетного перепада температур
			var designTemperatureDifferenceData = await _designTemperatureDifferenceReadRepository.GetByIdAsync(query.DesignTemperatureDifferenceId, token);

			// извлекаем из объекта с данными расчетного перепада температур значение перепада в зависимости от типа конструкции
			string formulaFromDb = query.StructureType switch
			{
				StructureType.Wall => designTemperatureDifferenceData.WallValue.ToString(),
				StructureType.Roof => designTemperatureDifferenceData.RoofValue.ToString(),
				StructureType.Slab => designTemperatureDifferenceData.SlabValue.ToString(),
				_ => throw new ArgumentOutOfRangeException(nameof(query.StructureType), $"Неподдерживаемый тип конструкции: {query.StructureType}")
			};

			// берем из запроса данные нормативной температуры помещения и влажности
			double roomTemperature = query.Temperature;
			double roomHumidity = query.Humidity;

			// получаем температуру точки росы по данным нормативной температуры помещения и влажности
			double dewPointTemperature = await this.CalculateDewPointTemperature(roomTemperature, roomHumidity, token);
			// приводим к числу значение температуры точки росы либо вычисляем по формуле, полученной из БД
			double designTemperatureDifference = CalculateTemperature(formulaFromDb, roomTemperature, dewPointTemperature);
			
			return designTemperatureDifference;
		}

		// метод приведения к числовому значению либо вычисление температуры точки росы по формуле из БД
		public double CalculateTemperature(string formulaFromDb, double tv, double tp)
		{
			// пытаемся запарсить, если у нас числовое значение
			if(double.TryParse(formulaFromDb, out var staticValue)) return staticValue;

			// создаем объект выражения, чтобы прочитать текстовую формулу
			var expression = new Expression(formulaFromDb);
			// маппим переменные из запроса в парсер формул
			expression.Parameters["t_v"] = tv;
			expression.Parameters["t_p"] = tp;

			// вычисляем формулу
			double calculatedValue = Convert.ToDouble(expression.Evaluate());

			return calculatedValue;
		}

		public async Task<double> CalculateDewPointTemperature(double temperature, double humidity, CancellationToken token)
		{
			// чекаем, есть ли остаток от деления для определения типа числа как int или double
			bool IsTempInt = temperature % 1 == 0;
			bool IsHumInt = humidity % 1 == 0;
			bool IsHumMultOfFive = (humidity/5) % 1 == 0;
			
			// объявляем переменную температуры точки росы для дальнейших вычислений
			double dewPointTemperature;

			// если у нас оба целых числа
			if(IsTempInt && IsHumInt && IsHumMultOfFive)
			{
				var dewPointData = await _dewPointTemperatureReadRepository.GetDewPointTemperatureSimple(temperature, humidity, token);
				dewPointTemperature = dewPointData.DewPoint;
			}
			// если у нас только температура - дробное число, вычисляем по линейной интерполяции относительно температуры помещения
			else if (!IsTempInt && IsHumInt && IsHumMultOfFive)
			{
				var dewPointDataList = await _dewPointTemperatureReadRepository.GetDewPointTemperatureLinearInterpolByTemperature(temperature, humidity, token);

				double fx1 = dewPointDataList[0].DewPoint;
				double fx2 = dewPointDataList[1].DewPoint;
				double x1 = dewPointDataList[0].Temperature;
				double x2 = dewPointDataList[1].Temperature;

				dewPointTemperature = InterpolationUtils.LinearInterpolation(fx1, fx2, temperature, x1, x2);
			}
			// если у нас только влажнось - дробное число, вычисляем по линейной интерполяции относительно влажности помещения
			else if (IsTempInt && (!IsHumInt || !IsHumMultOfFive))
			{
				var dewPointDataList = await _dewPointTemperatureReadRepository.GetDewPointTemperatureLinearInterpolByHumidity(temperature, humidity, token);

				double fx1 = dewPointDataList[0].DewPoint;
				double fx2 = dewPointDataList[1].DewPoint;
				double x1 = dewPointDataList[0].Humidity;
				double x2 = dewPointDataList[1].Humidity;

				dewPointTemperature = InterpolationUtils.LinearInterpolation(fx1, fx2, humidity, x1, x2);
			}
			// если у нас что температура, что влажность - дробные числа, вычисляем по двойной интерполяции
			else
			{
				var dewPointDataList = await _dewPointTemperatureReadRepository.GetDewPointTemperatureBilinearInterpol(temperature, humidity, token);

				double fx1y1 = dewPointDataList[0].DewPoint;
				double fx2y1 = dewPointDataList[1].DewPoint;
				double fx1y2 = dewPointDataList[2].DewPoint;
				double fx2y2 = dewPointDataList[3].DewPoint;
				double x1 = dewPointDataList[0].Humidity;
				double x2 = dewPointDataList[1].Humidity;
				double y1 = dewPointDataList[0].Temperature;
				double y2 = dewPointDataList[2].Temperature;

				dewPointTemperature = InterpolationUtils.BilinearInterpolation(fx1y1, fx2y1, fx1y2, fx2y2, humidity, x1, x2, temperature, y1, y2);
			}

			return dewPointTemperature;
		}
	}
}
