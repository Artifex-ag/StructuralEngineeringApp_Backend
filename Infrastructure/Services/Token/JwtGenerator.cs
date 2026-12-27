using Application.Common.Interfaces;
using Domain.Entities.Auth;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;

namespace Infrastructure.Services.Token
{
	public class JwtGenerator : IJwtGenerator
	{
		private readonly SymmetricSecurityKey _key;
		private readonly string _issuer;
		private readonly string _audience;

		public JwtGenerator(IConfiguration config)
		{
			_key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(config["Jwt:Key"]!));
			_issuer = config["Jwt:Issuer"]!;
			_audience = config["Jwt:Audience"]!;
		}

		public string CreateToken(ApplicationUser user, IList<string>? roles = null)
		{
			// создаем словарь, который будет содержать данные для клейсов
			var claims = new Dictionary<string, object>
			{
				[JwtRegisteredClaimNames.Sub] = user.Id, // уникальный идентификатор для юзера или сущности
				[JwtRegisteredClaimNames.Email] = user.Email!, // мдентификатор через Уьфшд
				[JwtRegisteredClaimNames.Jti] = Guid.NewGuid().ToString(), // уникальный идентификатор для самого токена
			};

			// добавляем клейм ролей в словарь, если нам это нужно
			if (roles is { Count: > 0 })
			{
				claims[ClaimTypes.Role] = roles; // можно передать сразу список ролей!
			}

			// создаем объект креденшалс - то есть учетные данные
			var creds = new SigningCredentials(_key, SecurityAlgorithms.HmacSha256);
			
			// создаем объект-контейнер информации для создания токена
			var tokenDescriptor = new SecurityTokenDescriptor
			{
				Issuer = _issuer,
				Audience = _audience,
				Claims = claims,
				Expires = DateTime.UtcNow.AddMinutes(30),
				SigningCredentials = creds
			};

			// создаем токен
			var handler = new JsonWebTokenHandler();
			return handler.CreateToken(tokenDescriptor);
		}

		public RefreshToken GenerateRefreshToken(ApplicationUser user)
		{
			return new RefreshToken
			{
				Token = Convert.ToBase64String(RandomNumberGenerator.GetBytes(64)),
				User = user,
				ExpiryDate = DateTime.UtcNow.AddMinutes(30)
			};
		}
	}
}
