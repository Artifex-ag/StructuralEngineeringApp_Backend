using Microsoft.EntityFrameworkCore;
using System.Data;

namespace DataContext.Extensions
{
	public static class DbContextExtensions
	{
		public static IDbConnection Connection(this DbContext context) => context.Database.GetDbConnection();
	}
}
