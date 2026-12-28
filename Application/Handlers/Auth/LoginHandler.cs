using Application.Common.Interfaces;
using Application.CQRS.Commands.Auth;
using Application.DTOs.Auth;
using Domain.Common;
using Domain.Entities.Auth;
using MediatR;
using Microsoft.AspNetCore.Identity;


namespace Application.Handlers.Auth
{
	public class LoginHandler : IRequestHandler<LoginCommand, Result<UserDto>>
	{
		private readonly UserManager<ApplicationUser> _userManager;
		private readonly SignInManager<ApplicationUser> _signInManager;
		private readonly IJwtGenerator _jwtGenerator;

		public LoginHandler(UserManager<ApplicationUser> userManager,
							SignInManager<ApplicationUser> signInManager,
							IJwtGenerator jwtGenerator)
		{
			_userManager = userManager;
			_signInManager = signInManager;
			_jwtGenerator = jwtGenerator;
		}

		public async Task<Result<UserDto>> Handle(LoginCommand query, CancellationToken token)
		{
			// проверяем на наличие юзера по email
			var user = await _userManager.FindByEmailAsync(query.Email);
			if (user is null)
			{
				return Error.Unauthorized("Auth.InvalidCredentials", "Invalid email or password");
			}

			// пробуем зайти по email и password
			var result = await _signInManager.CheckPasswordSignInAsync(
				user, query.Password, lockoutOnFailure: true); // lockoutOnFailure: true задает ограниченное число попыток аутентификации

			if (result.IsLockedOut)
			{
				return Error.Unauthorized("Auth.LockedOut", "Account is temporarily locked due to multiple failed login attempts");
			}

			if (result.IsNotAllowed)
			{
				return Error.Unauthorized("Auth.NotAllowed", "Sign-in is not allowed. Please confirm your email");
			}

			if (!result.Succeeded)
			{
				return Error.Unauthorized("Auth.NotAllowed", "Sign-in is not allowed. Please confirm your email");
			}

			// если все хорошо 
			var accessToken = _jwtGenerator.CreateToken(user);
			var refreshToken = _jwtGenerator.GenerateRefreshToken(user);

			// Save refresh token to user
			user.RefreshTokens.Add(refreshToken);
			await _userManager.UpdateAsync(user);

			// возвращаем контроллеру данные для Json-ответа клиенту
			return new UserDto
			{
				FirstName = user.FirstName,
				LastName = user.LastName,
				AccessToken = accessToken,
				RefreshToken = refreshToken.Token,
				UserName = user.UserName,
				Image = null
			};
		}
	}
}
