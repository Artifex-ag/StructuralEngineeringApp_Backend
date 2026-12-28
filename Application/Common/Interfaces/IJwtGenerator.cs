using Domain.Entities.Auth;

namespace Application.Common.Interfaces
{
	public interface IJwtGenerator
	{
		string CreateToken(ApplicationUser user, IList<string>? roles = null);
		RefreshToken GenerateRefreshToken(ApplicationUser user);
	}
}
