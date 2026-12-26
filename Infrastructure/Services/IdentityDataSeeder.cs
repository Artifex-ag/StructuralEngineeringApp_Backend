using Domain.Entities.Auth;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;

namespace Infrastructure.Services
{
	public static class IdentityDataSeeder
	{
		public static async Task SeedRolesAndAdminAsync(this IServiceProvider serviceProvider)
		{
			using var scope = serviceProvider.CreateScope();
			var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();//<RoleManager<IdentityRole>>();
			var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();

			string[] roles = ["Admin", "User"];
			foreach (var role in roles)
			{
				if (!await roleManager.RoleExistsAsync(role))
				{
					await roleManager.CreateAsync(new IdentityRole(role));
				}
			}

			// Опционально: сразу создаем вашу учетку администратора, если её еще нет
			//var adminEmail = "your-admin@example.com";
			//if (await userManager.FindByEmailAsync(adminEmail) is null)
			//{
			//	var admin = new ApplicationUser
			//	{
			//		UserName = adminEmail,
			//		Email = adminEmail,
			//		FirstName = "Admin",
			//		LastName = "User",
			//		EmailConfirmed = true
			//	};

			//	var result = await userManager.CreateAsync(admin, "StrongAdminPass123!");
			//	if (result.Succeeded)
			//	{
			//		await userManager.AddToRoleAsync(admin, "Admin");
			//	}
			//}
		}
	}
}
