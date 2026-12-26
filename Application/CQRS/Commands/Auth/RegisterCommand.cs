using Application.DTOs.Auth;
using Domain.Common;
using MediatR;

namespace Application.CQRS.Commands.Auth
{
	public sealed record RegisterCommand(
		string Email,
		string Password,
		string FirstName,
		string LastName
		) : IRequest<Result<UserDto>> { }
}
