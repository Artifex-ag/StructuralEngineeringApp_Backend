using Application.DTOs.HeatCalc;
using MediatR;

namespace Application.CQRS.Queries.HeatCalc
{
	public sealed record GetBasicSettingsQuery : IRequest<BasicSettingsResponceDto>
	{
	}
}
