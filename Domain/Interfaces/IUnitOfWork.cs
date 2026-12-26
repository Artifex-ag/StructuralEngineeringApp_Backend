using System.Data;

namespace Domain.Interfaces
{
	public interface IUnitOfWork<TContext> : IDisposable
	{
		Task<IDbTransaction> BeginTransactionAsync(CancellationToken token = default);
		Task<int> SaveAsync(CancellationToken token = default);
		Task CommitAsync(CancellationToken token = default);
		Task RollbackAsync(CancellationToken token = default);
	}
}
