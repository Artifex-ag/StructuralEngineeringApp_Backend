using Domain.Common;
using MediatR;

namespace Application.CQRS.Commands.Auth
{
	public sealed record LogoutCommand(string RefreshToken) : IRequest<Result>
	{
	}
}
