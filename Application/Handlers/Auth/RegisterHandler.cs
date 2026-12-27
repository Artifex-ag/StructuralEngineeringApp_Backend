using Application.Common.Interfaces;
using Application.CQRS.Commands.Auth;
using Application.DTOs.Auth;
using Domain.Common;
using Domain.Entities.Auth;
using Domain.Interfaces.Repositories.Auth;
using MediatR;
using Microsoft.AspNetCore.Identity;

namespace Application.Handlers.Auth
{
	public class RegisterHandler : IRequestHandler<RegisterCommand, Result<UserDto>>
	{
		private readonly UserManager<ApplicationUser> _userManager;
		private readonly IJwtGenerator _jwtGenerator;
		private readonly IUserReadRepository _userReadRepository;

		public RegisterHandler(IUserReadRepository userReadRepository, UserManager<ApplicationUser> userManager, IJwtGenerator jwtGenerator)
		{
			_userReadRepository = userReadRepository;
			_userManager = userManager;
			_jwtGenerator = jwtGenerator;
		}
		public async Task<Result<UserDto>> Handle(RegisterCommand command, CancellationToken token)
		{
			// проверяем, есть ли уже такой Email
			if (await _userReadRepository.IsEmailTaken(command.Email, token))
			{
				return Error.Conflict("User.EmailExists", "A user with this email already exists");
			}

			// проверяем, есть ли учетка с такими же FirstName и LastName
			if (await _userReadRepository.IsFullNameTaken(command.FirstName, command.LastName, token))
			{
				return Error.Conflict("User.FullNameExists", "A user with this FullName already exists");
			}

			// создаем юзера
			var user = new ApplicationUser
			{
				UserName = command.Email, // обязательное поле для заполнения
				Email = command.Email,
				FirstName = command.FirstName,
				LastName = command.LastName
			};

			// регистрируем юзера и проверяем на соответствие политикам безопасности
			var result = await _userManager.CreateAsync(user, command.Password);
			if (!result.Succeeded)
			{
				var errors = string.Join("; ", result.Errors.Select(e => e.Description));
				return Error.Validation("User.InvalidData", errors);
			}

			// добавляем роль и проверяем пользователя на указанную роль
			var roleResult = await _userManager.AddToRoleAsync(user, "User");
			if (!roleResult.Succeeded)
			{
				return Error.Failure("User.RoleAssignmentFailed", "Failed to assign default role");
			}

			// если все хорошо 
			var accessToken = _jwtGenerator.CreateToken(user);
			var refreshToken = _jwtGenerator.GenerateRefreshToken(user);

			// возвращаем контроллеру данные для claims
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
