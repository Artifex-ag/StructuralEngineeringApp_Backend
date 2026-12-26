using Dapper;
using DataContext.EFCore;
using DataContext.Extensions;
using Domain.Interfaces.Repositories;
using Domain.Entities.HeatCalc;
using Microsoft.EntityFrameworkCore;
using Domain.Interfaces.Repositories.HeatCalc;

namespace Infrastructure.Repositories.ReadRepository.HeatCalc
{
	public class CoeffAlphaBReadRepository : HeatCalcReadRepository<CoeffAlphaB>, ICoeffAlphaBReadRepository
	{
		public CoeffAlphaBReadRepository(HeatCalcDbContext context) : base(context)
		{
		}
	}
}
