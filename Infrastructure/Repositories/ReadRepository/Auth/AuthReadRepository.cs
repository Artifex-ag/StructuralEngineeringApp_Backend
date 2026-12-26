using DataContext.EFCore;

namespace Infrastructure.Repositories.ReadRepository.Auth
{
	public class AuthReadRepository<T> : ReadRepository<T, AuthDbContext> where T : class
	{
		protected AuthReadRepository(AuthDbContext context) : base(context) { }
	}
}
