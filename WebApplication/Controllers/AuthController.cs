using Application.CQRS.Commands.Auth;
using Application.CQRS.Queries.Auth;
using Application.DTOs.Auth;
using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using WebApplication.Extensions;
using WebApplication.Models.Requests.Auth;

namespace WebApplication.Controllers
{
	public class AuthController : BaseApiController
	{
		public AuthController(IMediator mediator): base(mediator) { }

		[HttpPost("register")]
		public async Task<IActionResult> Register([FromBody] RegisterRequest request, CancellationToken token)
		{
			var registerCommand = new RegisterCommand(
				request.Email,
				request.Password,
				request.FirstName,
				request.LastName
				);
			var result = await _mediator.Send(registerCommand, token);
			return result.ToActionResult();

		}

		[HttpPost("login")]
		public async Task<IActionResult> Login([FromBody] LoginRequest request, CancellationToken token)
		{
			var loginQuery = new LoginCommand(
				request.Email,
				request.Password
				);
			var result = await _mediator.Send(loginQuery, token);
			return result.ToActionResult();
		}

		[HttpPost("logout")]
		public async Task<IActionResult> Logout(string refreshToken, CancellationToken token)
		{
			var logoutCommand = new LogoutCommand(refreshToken);
			var result = await _mediator.Send(logoutCommand, token);
			return result.IsSuccess ? NoContent() : BadRequest(result.Error);
		}

		[HttpPost("refresh-token")]
		public async Task<IActionResult> RefreshToken([FromBody] RefreshTokenRequest request, CancellationToken token)
		{
			var refreshTokenQuery = new RefreshTokenCommand(request.Token);
			var result = await _mediator.Send(refreshTokenQuery, token);

			return result.ToActionResult();
		}
	}
}
