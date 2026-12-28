using Application.DTOs.Auth;
using Domain.Common;
using MediatR;

namespace Application.CQRS.Commands.Auth
{
	public sealed record LoginCommand(
		string Email,
		string Password
		) : IRequest<Result<UserDto>> { }
}
