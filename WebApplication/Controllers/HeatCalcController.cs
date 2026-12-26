using Microsoft.AspNetCore.Mvc;
using MediatR;
using Application.CQRS.Queries.HeatCalc;
using Application.DTOs.HeatCalc;
using WebApplication.Models.Requests.HeatCalc;
using Microsoft.AspNetCore.Authorization;

namespace WebApplication.Controllers
{
	[Authorize]
	public class HeatCalcController : BaseApiController
	{

		public HeatCalcController(IMediator mediator): base(mediator) {	}

		[HttpGet("basicsettings")]
		public async Task<ActionResult<BasicSettingsResponceDto>> GetBasicSettings(CancellationToken token)
		{
			var regionsAndCities = await _mediator.Send(new GetBasicSettingsQuery(), token);
			return Ok(regionsAndCities);
		}

		[HttpGet("city/{cityId:int}")]
		public async Task<ActionResult<CityWeatherDataResponceDto>> GetCityWeatherData([FromRoute] int cityId, CancellationToken token)
		{
			var CityWeatherData = await _mediator.Send(new GetCityWeatherDataQuery(cityId), token);
			return Ok(CityWeatherData);
		}

		[HttpGet("design_temperature_difference")]
		public async Task<ActionResult<DesignTemperatureDifferenceResponceDto>> GetDesignTemperatureDifference([FromQuery] DesignTemperatureDifferenceRequest request, CancellationToken token)
		{
			var query = new GetDesignTemperatureDifferenceQuery(
				request.StructureType,
				request.DesignTemperatureDifferenceId,
				request.Temperature,
				request.Humidity
				);
			var value = await _mediator.Send(query, token);
			return Ok(new { DesignTemperatureDifferenceValue = value });
		}
	}
}
