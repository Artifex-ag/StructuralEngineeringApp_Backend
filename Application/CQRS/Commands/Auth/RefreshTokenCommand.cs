using Application.DTOs.Auth;
using Domain.Common;
using MediatR;

namespace Application.CQRS.Commands.Auth
{
	public sealed record RefreshTokenCommand(string Token): IRequest<Result<RefreshTokenDto>> { }
}
