using System.ComponentModel.DataAnnotations;

namespace WebApplication.Models.Requests.Auth
{
	public class RefreshTokenRequest
	{
		[Required]
		public string Token { get; set; }
	}
}
