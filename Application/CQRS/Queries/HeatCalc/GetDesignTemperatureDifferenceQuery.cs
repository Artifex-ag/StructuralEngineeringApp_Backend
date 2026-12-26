using Application.DTOs.HeatCalc;
using Domain.Entities.HeatCalc;
using Domain.Enums.HeatCalc;
using MediatR;

namespace Application.CQRS.Queries.HeatCalc
{
	public sealed record GetDesignTemperatureDifferenceQuery(
		StructureType StructureType,
		int DesignTemperatureDifferenceId,
		double Temperature,
		double Humidity
	) : IRequest<double>;
}
