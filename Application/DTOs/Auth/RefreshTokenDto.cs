namespace Application.DTOs.Auth
{
	public class RefreshTokenDto
	{
		public string accessToken { get; set; }
		public string refreshToken { get; set; }
	}
}
