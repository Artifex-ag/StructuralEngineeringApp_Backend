using System;
using System.Collections.Generic;
using System.Text;

namespace Application.DTOs.Auth
{
	public class UserDto
	{
		public string FirstName { get; set; }
		public string LastName { get; set; }
		public string AccessToken { get; set; }
		public string RefreshToken { get; set; }
		public string UserName { get; set; }
		public string? Image { get; set; }
	}
}
