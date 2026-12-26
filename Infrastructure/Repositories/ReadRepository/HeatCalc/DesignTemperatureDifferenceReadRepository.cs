using Dapper;
using DataContext.EFCore;
using DataContext.Extensions;
using Domain.Interfaces.Repositories;
using Domain.Entities.HeatCalc;
using Microsoft.EntityFrameworkCore;
using Domain.Interfaces.Repositories.HeatCalc;

namespace Infrastructure.Repositories.ReadRepository.HeatCalc
{
	public class DesignTemperatureDifferenceReadRepository : HeatCalcReadRepository<DesignTemperatureDifference>, IDesignTemperatureDifferenceReadRepository
	{
		public DesignTemperatureDifferenceReadRepository(HeatCalcDbContext context) : base(context)
		{
		}
	}
}
