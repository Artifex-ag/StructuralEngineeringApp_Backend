using Application.DTOs.Auth;
using Domain.Common;
using MediatR;

namespace Application.CQRS.Queries.Auth
{
	public sealed record LoginQuery(
		string Email,
		string Password
		) : IRequest<Result<UserDto>> { }
}
