using Microsoft.AspNetCore.Identity;

namespace Domain.Entities.Auth
{
	public class ApplicationUser: IdentityUser
	{
		public string FirstName { get; set; }
		public string LastName { get; set; }
		public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
		public List<RefreshToken> RefreshTokens { get; set; } = new List<RefreshToken>();
	}
}
