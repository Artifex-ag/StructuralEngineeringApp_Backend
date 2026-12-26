using Domain.Entities.Auth;
using Domain.Entities.HeatCalc;

namespace Domain.Interfaces.Repositories.Auth
{
	public interface IUserReadRepository : IReadRepository<ApplicationUser>
	{
		Task<bool> IsEmailTaken(string email, CancellationToken token = default);
		Task<bool> IsFullNameTaken(string firstName, string lastName, CancellationToken token = default);
	}
}
