using DataContext.EFCore;
using Domain.Entities.Auth;
using Domain.Interfaces.Repositories.Auth;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories.ReadRepository.Auth
{
	public class RefreshTokenReadRepository : AuthReadRepository<RefreshToken>, IRefreshTokenReadRepository
	{
		public RefreshTokenReadRepository(AuthDbContext context) : base(context) { }

		public virtual async Task<RefreshToken?> GetByTokenAsync(string refreshToken, CancellationToken token = default)
		{
			return await _dbSet.FirstOrDefaultAsync(rt => rt.Token == refreshToken, token);
		}

		public virtual async Task<RefreshToken?> GetByTokenWithUserAsync(string refreshToken, CancellationToken token = default)
		{
			return await _dbSet.Include(rt => rt.User).FirstOrDefaultAsync(rt => rt.Token == refreshToken, token);
		}
	}
}
