using Domain.Entities.Auth;

namespace Domain.Interfaces.Repositories.Auth
{
	public interface IRefreshTokenReadRepository : IReadRepository<RefreshToken>
	{
		Task<RefreshToken?> GetByTokenAsync(string refreshToken, CancellationToken token = default);
		Task<RefreshToken?> GetByTokenWithUserAsync(string refreshToken, CancellationToken token = default);

	}
}
