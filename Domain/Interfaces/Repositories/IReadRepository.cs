namespace Domain.Interfaces.Repositories
{
	public interface IReadRepository<T> where T: class
	{
		Task<T?> GetByIdAsync(int id, CancellationToken token = default);
		Task<IReadOnlyList<T>> GetAllAsync(CancellationToken token = default);
		Task<bool> AnyAsync(string column, object value, CancellationToken token);
	}
}
