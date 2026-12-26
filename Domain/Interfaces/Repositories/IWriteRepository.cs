namespace Domain.Interfaces.Repositories
{
	public interface IWriteRepository<T> where T : class
	{
		Task AddAsync(T entity, CancellationToken token = default);
		void Update(T entity);
		void Delete(T entity);
		void Attach(T entity);
	}
}
