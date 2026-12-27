using Application.Common.Interfaces;
using DnsClient;

namespace Infrastructure.Services
{
	/// <summary>
	/// Этот класс используется для проверки существования домена электронной почты. Нужен для валидации email при регистрации пользователя
	/// </summary>
	public sealed class DnsMailRouteChecker : IMailRouteChecker
	{
		private readonly ILookupClient _dns;

		public DnsMailRouteChecker(ILookupClient dns) => _dns = dns;

		public async Task<bool> HasMailRouteAsync(string email, CancellationToken ct = default)
		{
			var domain = email[(email.LastIndexOf('@') + 1)..];
			try
			{
				var response = await _dns.QueryAsync(domain, QueryType.MX, cancellationToken: ct);
				return response.Answers.MxRecords().Any();
			}
			catch (DnsResponseException)
			{
				// No reachable resolver, SERVFAIL, and similar — treat as "check later".
				return false;
			}
		}
	}
}
