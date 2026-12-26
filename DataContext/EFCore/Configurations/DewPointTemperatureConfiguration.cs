using Domain.Entities.HeatCalc;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DataContext.EFCore.Configurations
{
	public class DewPointTemperatureConfiguration : IEntityTypeConfiguration<DewPointTemperature>
	{
		public void Configure(EntityTypeBuilder<DewPointTemperature> builder)
		{
			builder.HasKey(dpt => new { dpt.Temperature, dpt.Humidity });
			builder.Property(dpt => dpt.DewPoint).IsRequired();
		}
	}
}
