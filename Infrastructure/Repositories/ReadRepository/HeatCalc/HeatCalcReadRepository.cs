using Dapper;
using DataContext.EFCore;
using DataContext.Extensions;
using Domain.Interfaces.Repositories;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories.ReadRepository.HeatCalc
{
	public abstract class HeatCalcReadRepository<T> : ReadRepository<T, HeatCalcDbContext> where T : class
	{
		protected HeatCalcReadRepository(HeatCalcDbContext context) : base(context)
		{
		}
	}
}
