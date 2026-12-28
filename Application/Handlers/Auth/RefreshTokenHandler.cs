using Application.Common.Interfaces;
using Application.CQRS.Commands.Auth;
using Application.DTOs.Auth;
using Domain.Common;
using Domain.Entities.Auth;
using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace Application.Handlers.Auth
{
	public class RefreshTokenHandler : IRequestHandler<RefreshTokenCommand, Result<RefreshTokenDto>>
	{
		private readonly UserManager<ApplicationUser> _userManager;
		private readonly IJwtGenerator _jwtGenerator;

		public RefreshTokenHandler(UserManager<ApplicationUser> userManager,
							IJwtGenerator jwtGenerator)
		{
			_userManager = userManager;
			_jwtGenerator = jwtGenerator;
		}

		public async Task<Result<RefreshTokenDto>> Handle(RefreshTokenCommand command, CancellationToken token)
		{
			var user = await _userManager.Users
										.SingleOrDefaultAsync(u => u.RefreshTokens
										.Any(t => t.Token == command.Token &&
										t.ExpiryDate > DateTime.UtcNow));
			if (user == null) return Error.NotFound("Auth.NotAllowed", "Invalid token");

			var newAccessToken = _jwtGenerator.CreateToken(user);
			var newRefreshToken = _jwtGenerator.GenerateRefreshToken(user);

			// Remove old refresh token
			user.RefreshTokens.RemoveAll(t => t.Token == command.Token);
			// Add new refresh token
			user.RefreshTokens.Add(newRefreshToken);
			await _userManager.UpdateAsync(user);

			return new RefreshTokenDto
			{
				accessToken = newAccessToken,
				refreshToken = newRefreshToken.Token
			};
		}	
	}
}
