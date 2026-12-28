namespace Application.Common.Interfaces
{
	public interface IEmailVerifier
	{
		Task<bool> IsDeliverableAsync(string email, CancellationToken ct = default);
	}
}
