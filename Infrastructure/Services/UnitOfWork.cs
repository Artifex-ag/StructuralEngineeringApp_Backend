using System.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using Domain.Interfaces;

namespace Infrastructure.Services
{
	public class UnitOfWork<TContext> : IUnitOfWork<TContext> where TContext : class
	{
		private readonly DbContext _dbContext;
		private IDbContextTransaction? _transaction;

		public UnitOfWork (DbContext dbContext)
		{
			_dbContext = dbContext;
		}

		public async Task<IDbTransaction> BeginTransactionAsync(CancellationToken token = default)
		{
			if (_transaction is null)
			{
				_transaction = await _dbContext.Database.BeginTransactionAsync(token);
			}

			return _transaction.GetDbTransaction();
		}

		public async Task CommitAsync(CancellationToken token = default)
		{
			try
			{
				await _dbContext.SaveChangesAsync(token);
				if (_transaction is not null)
				{
					await _transaction.CommitAsync(token);
					await _transaction.DisposeAsync();
					_transaction = null;
				}
			}
			catch
			{
				await RollbackAsync(token);
				throw;
			}
		}

		public void Dispose()
		{
			_transaction?.Dispose();
			_transaction = null;
		}

		public async Task RollbackAsync(CancellationToken token = default)
		{
			if (_transaction is not null)
			{
				await _transaction.RollbackAsync(token);
				await _transaction.DisposeAsync();
				_transaction = null;
			}
		}

		public async Task<int> SaveAsync(CancellationToken token = default)
		{
			return await _dbContext.SaveChangesAsync(token);
		}
	}
}
