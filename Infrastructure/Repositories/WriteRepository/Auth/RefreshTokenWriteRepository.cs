using DataContext.EFCore;
using Domain.Entities.Auth;
using Domain.Interfaces.Repositories.Auth;

namespace Infrastructure.Repositories.WriteRepository.Auth
{
	public class RefreshTokenWriteRepository : AuthWriteRepository<RefreshToken>, IRefreshTokenWriteRepository
	{
		public RefreshTokenWriteRepository(AuthDbContext context) : base(context) { }
	}
}
