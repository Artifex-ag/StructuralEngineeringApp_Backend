namespace Application.Common.Interfaces
{
	public interface IMailRouteChecker
	{
		Task<bool> HasMailRouteAsync(string email, CancellationToken ct = default);
	}
}
