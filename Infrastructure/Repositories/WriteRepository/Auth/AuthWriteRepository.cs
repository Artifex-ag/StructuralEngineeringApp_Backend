using DataContext.EFCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace Infrastructure.Repositories.WriteRepository.Auth
{
	public class AuthWriteRepository<T> : WriteRepository<T, AuthDbContext> where T: class
	{
		protected AuthWriteRepository(AuthDbContext context): base(context) { }
	}
}
