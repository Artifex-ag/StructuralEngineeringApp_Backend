using Application.Common.Interfaces;
using System.Text.Json.Serialization;

namespace Infrastructure.Services
{
	public sealed class QualisendVerifier : IEmailVerifier
	{
		private readonly HttpClient _http;

		public QualisendVerifier(HttpClient http) => _http = http;

		public async Task<bool> IsDeliverableAsync(string email, CancellationToken ct = default)
		{
			try
			{
				using var response = await _http.PostAsJsonAsync("verify", new { email }, ct);

				// On our own outage or a rate limit, don't block a real signup.
				if (!response.IsSuccessStatusCode)
					return true;

				var body = await response.Content.ReadFromJsonAsync<VerifyResponse>(ct);
				return body?.Result.Status != "undeliverable";
			}
			catch (HttpRequestException)
			{
				return true; // network failure: fail open too
			}
			catch (TaskCanceledException) when (!ct.IsCancellationRequested)
			{
				return true; // the 10-second client timeout fired: fail open too
			}
		}
	}

	internal sealed record VerifyResponse(
	[property: JsonPropertyName("result")] VerifyResult Result);

	internal sealed record VerifyResult(
		[property: JsonPropertyName("status")] string Status,
		[property: JsonPropertyName("score")] int Score,
		[property: JsonPropertyName("reason")] string? Reason,
		[property: JsonPropertyName("sub_flags")] IReadOnlyDictionary<string, bool> SubFlags);

}
