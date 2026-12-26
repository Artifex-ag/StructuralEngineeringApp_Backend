using Dapper;
using DataContext.Extensions;
using Domain.Interfaces.Repositories;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories.ReadRepository
{
	public abstract class ReadRepository<T, TContext> : IReadRepository<T> where T : class
																			where TContext : DbContext
	{
		protected readonly TContext _context;
		protected readonly DbSet<T> _dbSet;

		public ReadRepository(TContext context)
		{
			_context = context;
			_dbSet = context.Set<T>();
		}

		public virtual async Task<T?> GetByIdAsync(int id, CancellationToken token = default)
		{
			return await _dbSet.FindAsync([id], token);
		}

		public virtual async Task<IReadOnlyList<T>> GetAllAsync(CancellationToken token = default)
		{
			return await _dbSet.ToListAsync(token);
		}

		public virtual async Task<bool> AnyAsync(string column, object value, CancellationToken token)
		{
			var table = typeof(T).Name;
			var sql = $"SELECT COUNT(1) FROM \"{table}\" WHERE \"{column}\" = @Value";
			var count = await _context.Connection().ExecuteScalarAsync<int>(sql, new { Value = value });

			return count > 0;
		}

	}
}
