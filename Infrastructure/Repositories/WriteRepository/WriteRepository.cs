using DataContext.Extensions;
using Domain.Interfaces.Repositories;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories.WriteRepository
{
	public abstract class WriteRepository<T, TContext> : IWriteRepository<T> where T : class
																			where TContext : DbContext
	{
		private readonly DbContext _context;
		private readonly DbSet<T> _dbSet;

		public WriteRepository(TContext context)
		{
			_context = context;
			_dbSet = context.Set<T>();
		}

		public virtual async Task AddAsync(T entity, CancellationToken token = default)
		{
			await _dbSet.AddAsync(entity, token);
		}

		public virtual void Update(T entity)
		{
			_dbSet.Update(entity);
		}

		public virtual void Delete(T entity)
		{
			_dbSet.Remove(entity);
		}

		public virtual void Attach(T entity)
		{
			_dbSet.Attach(entity);
		}
		
	}
}
