using Application.Common.Interfaces;
using Domain.Entities.Auth;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace DataContext.EFCore
{
	public class AuthDbContext: IdentityDbContext<ApplicationUser>, IAuthDbContext
	{
		public AuthDbContext(DbContextOptions<AuthDbContext> options) : base(options)
		{
		}
		protected override void OnModelCreating(ModelBuilder modelBuilder)
		{
			base.OnModelCreating(modelBuilder);
			// connect to appropriate schema in DB that contains appropriate tables
			modelBuilder.HasDefaultSchema("auth");

			// Custom configurations for Identity tables
			modelBuilder.Entity<ApplicationUser>(entity =>
			{
				entity.ToTable(name: "Users");
			});
			modelBuilder.Entity<IdentityRole>(entity =>
			{
				entity.ToTable(name: "Roles");
			});
		}
		
		public DbSet<RefreshToken> RefreshTokens { get; set; }
	}
}
