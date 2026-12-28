using Domain.Entities.HeatCalc;
using Microsoft.EntityFrameworkCore;
using Application.Common.Interfaces;

namespace DataContext.EFCore
{
	public class HeatCalcDbContext : DbContext, IHeatCalcDbContext
	{
		public HeatCalcDbContext(DbContextOptions<HeatCalcDbContext> options) : base(options)
		{
		}

		// added this line here to expose connection so we can use both ef core and dapper from a centralized context
		//public IDbConnection Connection => Database.GetDbConnection();

		// connect DB configuration files by autosearching in our layer
		protected override void OnModelCreating(ModelBuilder modelBuilder)
		{
			base.OnModelCreating(modelBuilder);
			// connect to appropriate schema in DB that contains appropriate tables
			modelBuilder.HasDefaultSchema("heat_calc");
			// apply configurations for tables that are located in a folder in the Datacontext layer
			modelBuilder.ApplyConfigurationsFromAssembly(typeof(HeatCalcDbContext).Assembly);
		}

		#region Tabels
		public DbSet<BuildingType> BuildingTypes { get; set; }

		public DbSet<City> Cities { get; set; }
		public DbSet<WeatherCondition> WeatherConditions { get; set; }
		public DbSet<CityWeatherData> CityWeatherData { get; set; }

		public DbSet<DesignTemperatureDifference> DesignTemperatureDifferences { get; set; }
		public DbSet<DewPointTemperature> DewPointTemperatures { get; set; }

		public DbSet<CoeffAlphaB> CoeffAlphaBs { get; set; }
		public DbSet<CoeffAlphaN> CoeffAlphaNs { get; set; }
		public DbSet<CoeffN> CoeffNs { get; set; }
		public DbSet<Layer> Layers { get; set; }
		public DbSet<Material> Materials { get; set; }
		public DbSet<MaterialClass> MaterialClasses { get; set; }
		public DbSet<MaterialSubClass> MaterialSubClasses { get; set; }
		public DbSet<MaterialCategory> MaterialCategories { get; set; }
		public DbSet<Region> Regions { get; set; }
		public DbSet<Structure> Structures { get; set; }
		#endregion
	}
}
