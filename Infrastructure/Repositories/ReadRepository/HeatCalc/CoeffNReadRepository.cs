using Dapper;
using DataContext.EFCore;
using DataContext.Extensions;
using Domain.Interfaces.Repositories;
using Domain.Entities.HeatCalc;
using Microsoft.EntityFrameworkCore;
using Domain.Interfaces.Repositories.HeatCalc;

namespace Infrastructure.Repositories.ReadRepository.HeatCalc
{
	public class CoeffNReadRepository : HeatCalcReadRepository<CoeffN>, ICoeffNReadRepository
	{
		public CoeffNReadRepository(HeatCalcDbContext context) : base(context)
		{
		}
	}
}
