using DataContext.EFCore;
using Domain.Entities.Auth;
using Domain.Interfaces.Repositories.Auth;
using Microsoft.EntityFrameworkCore;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory.Database;

namespace Infrastructure.Repositories.ReadRepository.Auth
{
	public class UserReadRepository : AuthReadRepository<ApplicationUser>, IUserReadRepository
	{
		public UserReadRepository(AuthDbContext context) : base(context) { }

		public virtual async Task<bool> IsEmailTaken(string email, CancellationToken token)
		{
			if (string.IsNullOrWhiteSpace(email)) return false;

			var normalizedEmail = email.ToUpperInvariant();
			return await _dbSet.AnyAsync(user => user.NormalizedEmail == normalizedEmail, token);
		}

		public virtual async Task<bool> IsFullNameTaken(string firstName, string lastName, CancellationToken token)
		{
			return await _dbSet.AnyAsync(user => user.FirstName == firstName &&
												user.LastName == lastName, token);
		}
	}
}
